using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Processing;
using Path = System.IO.Path;
#if ANDROID
using Android.Graphics;
using Android.Graphics.Pdf;
using Android.OS;
#endif
#if WINDOWS
using Windows.Data.Pdf;
using Windows.Storage;
using Windows.Storage.Streams;
#endif
#if IOS || MACCATALYST
using Foundation;
using UIKit;
using PdfKit;
using CoreGraphics;
#endif

namespace MusicScoreManager.Services
{
    public class PdfPageItem : INotifyPropertyChanged
    {
        private int _pageNumber;
        private int _rotation = 0;
        private ImageSource? _thumbnailSource;

        public string? ImagePath { get; set; }
        public string? SourcePdfPath { get; set; }
        public int SourcePageIndex { get; set; }
        public string DisplayName { get; set; } = string.Empty;
        public bool IsImage => !string.IsNullOrEmpty(ImagePath);

        public int PageNumber
        {
            get => _pageNumber;
            set
            {
                if (_pageNumber != value)
                {
                    _pageNumber = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(PageDisplay));
                }
            }
        }

        public string PageDisplay => $"Page {PageNumber}";

        public int Rotation
        {
            get => _rotation;
            set
            {
                if (_rotation != value)
                {
                    _rotation = (value % 360 + 360) % 360;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(RotationDisplay));
                }
            }
        }

        public string RotationDisplay => Rotation == 0 ? "0°" : $"{Rotation}°";

        public ImageSource? ThumbnailSource
        {
            get => _thumbnailSource;
            set
            {
                if (_thumbnailSource != value)
                {
                    _thumbnailSource = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public static class NaturalStringComparer
    {
        public static int Compare(string? x, string? y)
        {
            if (ReferenceEquals(x, y)) return 0;
            if (x == null) return -1;
            if (y == null) return 1;

            int ix = 0, iy = 0;
            int lx = x.Length, ly = y.Length;

            while (ix < lx && iy < ly)
            {
                char cx = x[ix];
                char cy = y[iy];

                if (char.IsDigit(cx) && char.IsDigit(cy))
                {
                    // Ignorer les zéros en tête pour comparer la valeur numérique
                    int sx = ix;
                    while (ix < lx && x[ix] == '0') ix++;
                    int numStartX = ix;
                    while (ix < lx && char.IsDigit(x[ix])) ix++;
                    int lenX = ix - numStartX;

                    int sy = iy;
                    while (iy < ly && y[iy] == '0') iy++;
                    int numStartY = iy;
                    while (iy < ly && char.IsDigit(y[iy])) iy++;
                    int lenY = iy - numStartY;

                    if (lenX != lenY) return lenX.CompareTo(lenY);

                    for (int k = 0; k < lenX; k++)
                    {
                        int cmp = x[numStartX + k].CompareTo(y[numStartY + k]);
                        if (cmp != 0) return cmp;
                    }

                    // Si mêmes valeurs numériques, départager par longueur brute (zéros en tête)
                    int rawLenX = ix - sx;
                    int rawLenY = iy - sy;
                    if (rawLenX != rawLenY) return rawLenX.CompareTo(rawLenY);
                }
                else
                {
                    int cmp = char.ToUpperInvariant(cx).CompareTo(char.ToUpperInvariant(cy));
                    if (cmp != 0) return cmp;
                    ix++;
                    iy++;
                }
            }

            return (lx - ix).CompareTo(ly - iy);
        }
    }

    public class RenderedPdfPage
    {
        public byte[] ImageBytes { get; set; } = Array.Empty<byte>();
#if ANDROID
        public Android.Graphics.Bitmap? NativeBitmap { get; set; }
#endif
        public int Width { get; set; }
        public int Height { get; set; }
        public int PageNumber { get; set; }
        public int TotalPages { get; set; } = 1;
        public bool IsTwoPages { get; set; }
        public int LeftPage { get; set; }
        public int RightPage { get; set; }
        public bool HasRightPage { get; set; }
    }

    public class PdfService
    {
        private static readonly Dictionary<string, RenderedPdfPage> _pageMemoryCache = new();
        private static readonly Dictionary<string, int> _pageCountCache = new(StringComparer.OrdinalIgnoreCase);
        private static readonly Dictionary<string, Task<RenderedPdfPage?>> _inFlightTasks = new();
        private static readonly object _cacheLock = new();
        private const int MaxMemoryCacheEntries = 14;

        public static bool IsNativePdfSupported =>
#if ANDROID || WINDOWS || IOS || MACCATALYST
            true;
#else
            false;
#endif

        public static void ClearMemoryCache()
        {
            lock (_cacheLock)
            {
                _pageMemoryCache.Clear();
                _pageCountCache.Clear();
                _inFlightTasks.Clear();
            }
        }

        public static void InvalidateCacheForFile(string? pdfPath)
        {
            if (string.IsNullOrWhiteSpace(pdfPath)) return;
            lock (_cacheLock)
            {
                _pageCountCache.Remove(pdfPath);

                var keysToRemove = _pageMemoryCache.Keys
                    .Where(k => k.StartsWith(pdfPath, StringComparison.OrdinalIgnoreCase))
                    .ToList();
                foreach (var key in keysToRemove)
                {
                    _pageMemoryCache.Remove(key);
                }

                var inFlightToRemove = _inFlightTasks.Keys
                    .Where(k => k.StartsWith(pdfPath, StringComparison.OrdinalIgnoreCase))
                    .ToList();
                foreach (var key in inFlightToRemove)
                {
                    _inFlightTasks.Remove(key);
                }
            }
        }

        public int GetCachedPageCount(string pdfPath)
        {
            if (string.IsNullOrWhiteSpace(pdfPath)) return 0;
            lock (_cacheLock)
            {
                if (_pageCountCache.TryGetValue(pdfPath, out int count))
                {
                    return count;
                }
            }
            return 0;
        }

        public async Task<int> GetPdfPageCountAsync(string pdfPath)
        {
            if (string.IsNullOrWhiteSpace(pdfPath) || !File.Exists(pdfPath)) return 1;

            lock (_cacheLock)
            {
                if (_pageCountCache.TryGetValue(pdfPath, out int cachedCount) && cachedCount > 0)
                {
                    return cachedCount;
                }
            }

            return await Task.Run(async () =>
            {
#if ANDROID
                ParcelFileDescriptor? fd = null;
                PdfRenderer? renderer = null;
                try
                {
                    var file = new Java.IO.File(pdfPath);
                    fd = ParcelFileDescriptor.Open(file, ParcelFileMode.ReadOnly);
                    if (fd != null)
                    {
                        renderer = new PdfRenderer(fd);
                        int count = Math.Max(1, renderer.PageCount);
                        lock (_cacheLock) { _pageCountCache[pdfPath] = count; }
                        return count;
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[PdfService] Android GetPdfPageCountAsync error: {ex.Message}");
                }
                finally
                {
                    try { renderer?.Close(); } catch { }
                    try { renderer?.Dispose(); } catch { }
                    try { fd?.Close(); } catch { }
                    try { fd?.Dispose(); } catch { }
                }
#endif
#if WINDOWS
                try
                {
                    var storageFile = await StorageFile.GetFileFromPathAsync(pdfPath);
                    var pdfDoc = await PdfDocument.LoadFromFileAsync(storageFile);
                    int count = Math.Max(1, (int)pdfDoc.PageCount);
                    lock (_cacheLock) { _pageCountCache[pdfPath] = count; }
                    return count;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[PdfService] Windows GetPdfPageCountAsync error: {ex.Message}");
                }
#endif
#if IOS || MACCATALYST
                try
                {
                    using var url = Foundation.NSUrl.FromFilename(pdfPath);
                    using var pdfDoc = new PdfKit.PdfDocument(url);
                    if (pdfDoc != null)
                    {
                        int count = Math.Max(1, (int)pdfDoc.PageCount);
                        lock (_cacheLock) { _pageCountCache[pdfPath] = count; }
                        return count;
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[PdfService] iOS GetPdfPageCountAsync error: {ex.Message}");
                }
#endif
#if !WINDOWS
                await Task.CompletedTask;
#endif
                return 1;
            });
        }

        public static bool IsScreenLandscape()
        {
#if ANDROID
            try
            {
                var activity = Microsoft.Maui.ApplicationModel.Platform.CurrentActivity;
                var config = activity?.Resources?.Configuration;
                if (config != null && config.Orientation != Android.Content.Res.Orientation.Undefined)
                {
                    return config.Orientation == Android.Content.Res.Orientation.Landscape;
                }
                var decor = activity?.Window?.DecorView;
                if (decor != null && decor.Width > 0 && decor.Height > 0)
                {
                    return decor.Width > decor.Height;
                }
            }
            catch { }
#endif
            try
            {
                var display = DeviceDisplay.MainDisplayInfo;
                if (display.Orientation == DisplayOrientation.Landscape) return true;
                if (display.Orientation == DisplayOrientation.Portrait) return false;
                if (display.Width > 0 && display.Height > 0)
                {
                    return display.Width > display.Height;
                }
            }
            catch { }
            return false;
        }

        /// <summary>
        /// Précharge en mémoire la première page (ou double page si orientation paysage) du document PDF
        /// pour une ouverture instantanée dès l'affichage du Viewer.
        /// </summary>
        public async Task PreloadFirstPageAsync(string pdfPath, int rotation = 0, int knownPageCount = -1)
        {
            if (string.IsNullOrWhiteSpace(pdfPath) || !File.Exists(pdfPath)) return;

            try
            {
                if (knownPageCount > 1)
                {
                    lock (_cacheLock)
                    {
                        _pageCountCache[pdfPath] = knownPageCount;
                    }
                }

                bool twoPagesPref = Preferences.Default.Get("TwoPagesLandscape", true);
                bool isLandscape = IsScreenLandscape();

                if (twoPagesPref && isLandscape && knownPageCount != 1)
                {
                    await RenderPdfTwoPagesAsync(pdfPath, 1, 2, rotation, rotation);
                }
                else
                {
                    await RenderPdfPageAsync(pdfPath, 1, rotation);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[PdfService] PreloadFirstPageAsync error: {ex.Message}");
            }
        }

        public async Task<RenderedPdfPage?> RenderPdfPageAsync(string pdfPath, int pageNumber, int rotation = 0, float scale = 1.6f)
        {
            if (string.IsNullOrWhiteSpace(pdfPath) || !File.Exists(pdfPath)) return null;

            string cacheKey = $"{pdfPath}_p{pageNumber}_r{rotation}_s{scale}";
            Task<RenderedPdfPage?>? existingTask = null;

            lock (_cacheLock)
            {
                if (_pageMemoryCache.TryGetValue(cacheKey, out var cached))
                {
#if ANDROID
                    if (cached.NativeBitmap != null && !cached.NativeBitmap.IsRecycled)
                    {
                        return cached;
                    }
                    _pageMemoryCache.Remove(cacheKey);
#else
                    return cached;
#endif
                }

                if (_inFlightTasks.TryGetValue(cacheKey, out existingTask))
                {
                    // Rendu déjà en cours : on réutilise la tâche pour éviter le double décodage
                }
            }

            if (existingTask != null)
            {
                return await existingTask;
            }

            var renderTask = Task.Run(async () =>
            {
#if ANDROID
                ParcelFileDescriptor? fd = null;
                PdfRenderer? renderer = null;
                PdfRenderer.Page? page = null;
                try
                {
                    var file = new Java.IO.File(pdfPath);
                    fd = ParcelFileDescriptor.Open(file, ParcelFileMode.ReadOnly);
                    if (fd == null) return null;

                    renderer = new PdfRenderer(fd);
                    int totalPages = Math.Max(1, renderer.PageCount);
                    lock (_cacheLock) { _pageCountCache[pdfPath] = totalPages; }
                    int pageIndex = Math.Clamp(pageNumber - 1, 0, totalPages - 1);
                    page = renderer.OpenPage(pageIndex);

                    int baseDim = Math.Max(page.Width, page.Height);
                    float effectiveScale = scale;
                    if (baseDim * effectiveScale > 2048)
                    {
                        effectiveScale = 2048f / baseDim;
                    }

                    int renderW = Math.Max(1, (int)(page.Width * effectiveScale));
                    int renderH = Math.Max(1, (int)(page.Height * effectiveScale));

                    var rawBmp = Bitmap.CreateBitmap(renderW, renderH, Bitmap.Config.Argb8888!);
                    rawBmp.EraseColor(Android.Graphics.Color.White);
                    page.Render(rawBmp, null, null, PdfRenderMode.ForDisplay);

                    try { page.Close(); } catch { }
                    try { page.Dispose(); } catch { }
                    page = null;

                    Bitmap finalBmp = rawBmp;
                    int normRot = (rotation % 360 + 360) % 360;
                    if (normRot != 0)
                    {
                        using var mat = new Android.Graphics.Matrix();
                        mat.PostRotate(normRot);
                        finalBmp = Bitmap.CreateBitmap(rawBmp, 0, 0, rawBmp.Width, rawBmp.Height, mat, true);
                        rawBmp.Recycle();
                    }

                    int fw = finalBmp.Width;
                    int fh = finalBmp.Height;

                    return new RenderedPdfPage
                    {
                        ImageBytes = Array.Empty<byte>(),
                        NativeBitmap = finalBmp,
                        Width = fw,
                        Height = fh,
                        PageNumber = pageIndex + 1,
                        TotalPages = totalPages,
                        IsTwoPages = false
                    };
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[PdfService] Android RenderPdfPageAsync error: {ex.Message}");
                }
                finally
                {
                    try { page?.Close(); } catch { }
                    try { page?.Dispose(); } catch { }
                    try { renderer?.Close(); } catch { }
                    try { renderer?.Dispose(); } catch { }
                    try { fd?.Close(); } catch { }
                    try { fd?.Dispose(); } catch { }
                }
#endif
#if WINDOWS
                try
                {
                    var storageFile = await StorageFile.GetFileFromPathAsync(pdfPath);
                    var pdfDoc = await PdfDocument.LoadFromFileAsync(storageFile);
                    int totalPages = Math.Max(1, (int)pdfDoc.PageCount);
                    lock (_cacheLock) { _pageCountCache[pdfPath] = totalPages; }
                    int pageIndex = Math.Clamp(pageNumber - 1, 0, totalPages - 1);

                    using var page = pdfDoc.GetPage((uint)pageIndex);
                    using var memStream = new InMemoryRandomAccessStream();
                    double baseDim = Math.Max(page.Size.Width, page.Size.Height);
                    float effectiveScale = scale;
                    if (baseDim * effectiveScale > 2048)
                    {
                        effectiveScale = 2048f / (float)baseDim;
                    }

                    var options = new PdfPageRenderOptions
                    {
                        DestinationWidth = (uint)Math.Max(1, (int)(page.Size.Width * effectiveScale)),
                        DestinationHeight = (uint)Math.Max(1, (int)(page.Size.Height * effectiveScale))
                    };
                    await page.RenderToStreamAsync(memStream, options);

                    using var readStream = memStream.AsStreamForRead();
                    using var ms = new MemoryStream();
                    await readStream.CopyToAsync(ms);
                    byte[] bytes = ms.ToArray();
                    int fw = (int)options.DestinationWidth;
                    int fh = (int)options.DestinationHeight;

                    int normRot = (rotation % 360 + 360) % 360;
                    if (normRot != 0)
                    {
                        using var img = SixLabors.ImageSharp.Image.Load(bytes);
                        img.Mutate(ctx => ctx.Rotate(normRot));
                        using var rotMs = new MemoryStream();
                        img.SaveAsJpeg(rotMs, new JpegEncoder { Quality = 78 });
                        bytes = rotMs.ToArray();
                        fw = img.Width;
                        fh = img.Height;
                    }

                    return new RenderedPdfPage
                    {
                        ImageBytes = bytes,
                        Width = fw,
                        Height = fh,
                        PageNumber = pageIndex + 1,
                        TotalPages = totalPages,
                        IsTwoPages = false
                    };
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[PdfService] Windows RenderPdfPageAsync error: {ex.Message}");
                }
#endif
#if IOS || MACCATALYST
                try
                {
                    using var url = Foundation.NSUrl.FromFilename(pdfPath);
                    using var pdfDoc = new PdfKit.PdfDocument(url);
                    if (pdfDoc != null)
                    {
                        int totalPages = Math.Max(1, (int)pdfDoc.PageCount);
                        lock (_cacheLock) { _pageCountCache[pdfPath] = totalPages; }
                        int pageIndex = Math.Clamp(pageNumber - 1, 0, totalPages - 1);
                        using var page = pdfDoc.GetPage(pageIndex);
                        if (page != null)
                        {
                            var rect = page.GetBoundsForBox(PdfKit.PdfDisplayBox.Media);
                            double baseDim = Math.Max(rect.Width, rect.Height);
                            float effectiveScale = scale;
                            if (baseDim * effectiveScale > 2048)
                            {
                                effectiveScale = 2048f / (float)baseDim;
                            }

                            var size = new CoreGraphics.CGSize(rect.Width * effectiveScale, rect.Height * effectiveScale);
                            using var img = page.GetThumbnail(size, PdfKit.PdfDisplayBox.Media);
                            if (img != null)
                            {
                                using var jpegData = img.AsJPEG(0.78f);
                                if (jpegData != null)
                                {
                                    return new RenderedPdfPage
                                    {
                                        ImageBytes = jpegData.ToArray(),
                                        Width = (int)size.Width,
                                        Height = (int)size.Height,
                                        PageNumber = pageIndex + 1,
                                        TotalPages = totalPages,
                                        IsTwoPages = false
                                    };
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[PdfService] iOS RenderPdfPageAsync error: {ex.Message}");
                }
#endif
#if !WINDOWS
                await Task.CompletedTask;
#endif
                return null;
            });

            lock (_cacheLock)
            {
                _inFlightTasks[cacheKey] = renderTask;
            }

            RenderedPdfPage? rendered = null;
            try
            {
                rendered = await renderTask;
            }
            finally
            {
                lock (_cacheLock)
                {
                    _inFlightTasks.Remove(cacheKey);
                }
            }

            if (rendered != null)
            {
                lock (_cacheLock)
                {
                    if (_pageMemoryCache.Count >= MaxMemoryCacheEntries)
                    {
                        var firstKey = _pageMemoryCache.Keys.FirstOrDefault();
                        if (firstKey != null)
                        {
                            _pageMemoryCache.Remove(firstKey);
                        }
                    }
                    _pageMemoryCache[cacheKey] = rendered;
                }
            }

            return rendered;
        }

        public async Task<RenderedPdfPage?> RenderPdfTwoPagesAsync(string pdfPath, int leftPage, int rightPage, int leftRot = 0, int rightRot = 0, float scale = 1.35f)
        {
            if (string.IsNullOrWhiteSpace(pdfPath) || !File.Exists(pdfPath)) return null;

            string cacheKey = $"{pdfPath}_spread_l{leftPage}_r{rightPage}_lr{leftRot}_rr{rightRot}_s{scale}";
            Task<RenderedPdfPage?>? existingTask = null;

            lock (_cacheLock)
            {
                if (_pageMemoryCache.TryGetValue(cacheKey, out var cached))
                {
#if ANDROID
                    if (cached.NativeBitmap != null && !cached.NativeBitmap.IsRecycled)
                    {
                        return cached;
                    }
                    _pageMemoryCache.Remove(cacheKey);
#else
                    return cached;
#endif
                }

                if (_inFlightTasks.TryGetValue(cacheKey, out existingTask))
                {
                    // Rendu déjà en cours : on réutilise la tâche
                }
            }

            if (existingTask != null)
            {
                return await existingTask;
            }

            var renderTask = Task.Run<RenderedPdfPage?>(async () =>
            {
#if ANDROID
                ParcelFileDescriptor? fd = null;
                PdfRenderer? renderer = null;
                try
                {
                    var file = new Java.IO.File(pdfPath);
                    fd = ParcelFileDescriptor.Open(file, ParcelFileMode.ReadOnly);
                    if (fd == null) return null;

                    renderer = new PdfRenderer(fd);
                    int totalPages = Math.Max(1, renderer.PageCount);
                    lock (_cacheLock) { _pageCountCache[pdfPath] = totalPages; }

                    if (totalPages <= 1)
                    {
                        PdfRenderer.Page? singlePage = null;
                        try
                        {
                            singlePage = renderer.OpenPage(0);
                            int singleBaseDim = Math.Max(singlePage.Width, singlePage.Height);
                            float singleScale = 1.6f;
                            if (singleBaseDim * singleScale > 2048)
                            {
                                singleScale = 2048f / singleBaseDim;
                            }

                            int sW = Math.Max(1, (int)(singlePage.Width * singleScale));
                            int sH = Math.Max(1, (int)(singlePage.Height * singleScale));

                            var sRawBmp = Bitmap.CreateBitmap(sW, sH, Bitmap.Config.Argb8888!);
                            sRawBmp.EraseColor(Android.Graphics.Color.White);
                            singlePage.Render(sRawBmp, null, null, PdfRenderMode.ForDisplay);

                            Bitmap sFinalBmp = sRawBmp;
                            int sNormRot = (leftRot % 360 + 360) % 360;
                            if (sNormRot != 0)
                            {
                                using var mat = new Android.Graphics.Matrix();
                                mat.PostRotate(sNormRot);
                                sFinalBmp = Bitmap.CreateBitmap(sRawBmp, 0, 0, sRawBmp.Width, sRawBmp.Height, mat, true);
                                sRawBmp.Recycle();
                            }

                            return new RenderedPdfPage
                            {
                                ImageBytes = Array.Empty<byte>(),
                                NativeBitmap = sFinalBmp,
                                Width = sFinalBmp.Width,
                                Height = sFinalBmp.Height,
                                PageNumber = 1,
                                TotalPages = 1,
                                IsTwoPages = false,
                                LeftPage = 1,
                                RightPage = 1,
                                HasRightPage = false
                            };
                        }
                        finally
                        {
                            try { singlePage?.Close(); } catch { }
                            try { singlePage?.Dispose(); } catch { }
                        }
                    }

                    int leftIdx = Math.Clamp(leftPage - 1, 0, totalPages - 1);
                    int rightIdx = rightPage - 1;
                    bool hasRight = (rightIdx >= 0 && rightIdx < totalPages);

                    Bitmap lBmp;
                    int lNormRot = (leftRot % 360 + 360) % 360;
                    PdfRenderer.Page? lPage = null;
                    try
                    {
                        lPage = renderer.OpenPage(leftIdx);
                        int baseDim = Math.Max(lPage.Width, lPage.Height);
                        float effectiveScale = scale;
                        if (baseDim * effectiveScale > 1536)
                        {
                            effectiveScale = 1536f / baseDim;
                        }

                        int lW = Math.Max(1, (int)(lPage.Width * effectiveScale));
                        int lH = Math.Max(1, (int)(lPage.Height * effectiveScale));

                        var lRawBmp = Bitmap.CreateBitmap(lW, lH, Bitmap.Config.Argb8888!);
                        lRawBmp.EraseColor(Android.Graphics.Color.White);
                        lPage.Render(lRawBmp, null, null, PdfRenderMode.ForDisplay);

                        if (lNormRot != 0)
                        {
                            using var mat = new Android.Graphics.Matrix();
                            mat.PostRotate(lNormRot);
                            lBmp = Bitmap.CreateBitmap(lRawBmp, 0, 0, lRawBmp.Width, lRawBmp.Height, mat, true);
                            lRawBmp.Recycle();
                        }
                        else
                        {
                            lBmp = lRawBmp;
                        }
                    }
                    finally
                    {
                        try { lPage?.Close(); } catch { }
                        try { lPage?.Dispose(); } catch { }
                    }

                    Bitmap? rBmp = null;
                    if (hasRight)
                    {
                        int rNormRot = (rightRot % 360 + 360) % 360;
                        PdfRenderer.Page? rPage = null;
                        try
                        {
                            rPage = renderer.OpenPage(rightIdx);
                            int baseDimR = Math.Max(rPage.Width, rPage.Height);
                            float effectiveScaleR = scale;
                            if (baseDimR * effectiveScaleR > 1536)
                            {
                                effectiveScaleR = 1536f / baseDimR;
                            }

                            int rW = Math.Max(1, (int)(rPage.Width * effectiveScaleR));
                            int rH = Math.Max(1, (int)(rPage.Height * effectiveScaleR));

                            var rRawBmp = Bitmap.CreateBitmap(rW, rH, Bitmap.Config.Argb8888!);
                            rRawBmp.EraseColor(Android.Graphics.Color.White);
                            rPage.Render(rRawBmp, null, null, PdfRenderMode.ForDisplay);

                            if (rNormRot != 0)
                            {
                                using var mat = new Android.Graphics.Matrix();
                                mat.PostRotate(rNormRot);
                                rBmp = Bitmap.CreateBitmap(rRawBmp, 0, 0, rRawBmp.Width, rRawBmp.Height, mat, true);
                                rRawBmp.Recycle();
                            }
                            else
                            {
                                rBmp = rRawBmp;
                            }
                        }
                        finally
                        {
                            try { rPage?.Close(); } catch { }
                            try { rPage?.Dispose(); } catch { }
                        }
                    }

                    int pageSlotW = rBmp != null ? Math.Max(lBmp.Width, rBmp.Width) : lBmp.Width;
                    int maxH = rBmp != null ? Math.Max(lBmp.Height, rBmp.Height) : lBmp.Height;
                    int totalW = pageSlotW * 2;

                    var combined = Bitmap.CreateBitmap(totalW, maxH, Bitmap.Config.Argb8888!);
                    combined.EraseColor(Android.Graphics.Color.White);

                    using (var cv = new Android.Graphics.Canvas(combined))
                    {
                        int leftOffset = (pageSlotW - lBmp.Width) / 2;
                        int leftTopOffset = (maxH - lBmp.Height) / 2;
                        cv.DrawBitmap(lBmp, leftOffset, leftTopOffset, null);

                        if (rBmp != null)
                        {
                            int rightOffset = pageSlotW + (pageSlotW - rBmp.Width) / 2;
                            int rightTopOffset = (maxH - rBmp.Height) / 2;
                            cv.DrawBitmap(rBmp, rightOffset, rightTopOffset, null);
                        }

                        using var paint = new Android.Graphics.Paint { Color = Android.Graphics.Color.Rgb(60, 60, 60), StrokeWidth = 3 };
                        cv.DrawLine(pageSlotW, 0, pageSlotW, maxH, paint);
                    }

                    lBmp.Recycle();
                    if (rBmp != null) rBmp.Recycle();

                    return new RenderedPdfPage
                    {
                        ImageBytes = Array.Empty<byte>(),
                        NativeBitmap = combined,
                        Width = totalW,
                        Height = maxH,
                        PageNumber = leftIdx + 1,
                        TotalPages = totalPages,
                        IsTwoPages = true,
                        LeftPage = leftIdx + 1,
                        RightPage = rightIdx + 1,
                        HasRightPage = hasRight
                    };
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[PdfService] Android RenderPdfTwoPagesAsync error: {ex.Message}");
                }
                finally
                {
                    try { renderer?.Close(); } catch { }
                    try { renderer?.Dispose(); } catch { }
                    try { fd?.Close(); } catch { }
                    try { fd?.Dispose(); } catch { }
                }
#endif
#if WINDOWS
                try
                {
                    var leftSingle = await RenderPdfPageAsync(pdfPath, leftPage, leftRot, scale);
                    if (leftSingle == null) return null;

                    int totalPages = Math.Max(1, leftSingle.TotalPages);
                    if (totalPages <= 1)
                    {
                        return leftSingle;
                    }

                    int rightIdx = rightPage - 1;
                    bool hasRight = (rightIdx >= 0 && rightIdx < totalPages);

                    RenderedPdfPage? rightSingle = null;
                    if (hasRight)
                    {
                        rightSingle = await RenderPdfPageAsync(pdfPath, rightPage, rightRot, scale);
                    }

                    using var leftImg = SixLabors.ImageSharp.Image.Load<SixLabors.ImageSharp.PixelFormats.Rgba32>(leftSingle.ImageBytes);
                    SixLabors.ImageSharp.Image<SixLabors.ImageSharp.PixelFormats.Rgba32>? rightImg = null;
                    if (rightSingle != null)
                    {
                        rightImg = SixLabors.ImageSharp.Image.Load<SixLabors.ImageSharp.PixelFormats.Rgba32>(rightSingle.ImageBytes);
                    }

                    int pageSlotW = rightImg != null ? Math.Max(leftImg.Width, rightImg.Width) : leftImg.Width;
                    int maxH = rightImg != null ? Math.Max(leftImg.Height, rightImg.Height) : leftImg.Height;
                    int totalW = pageSlotW * 2;

                    if (leftImg.Width != pageSlotW || leftImg.Height != maxH)
                    {
                        leftImg.Mutate(ctx => ctx.Resize(pageSlotW, maxH));
                    }
                    if (rightImg != null && (rightImg.Width != pageSlotW || rightImg.Height != maxH))
                    {
                        rightImg.Mutate(ctx => ctx.Resize(pageSlotW, maxH));
                    }

                    using var combined = new SixLabors.ImageSharp.Image<SixLabors.ImageSharp.PixelFormats.Rgba32>(totalW, maxH);
                    combined.Mutate(ctx =>
                    {
                        ctx.BackgroundColor(SixLabors.ImageSharp.Color.White);
                        ctx.DrawImage(leftImg, new SixLabors.ImageSharp.Point(0, 0), 1.0f);
                        if (rightImg != null)
                        {
                            ctx.DrawImage(rightImg, new SixLabors.ImageSharp.Point(pageSlotW, 0), 1.0f);
                        }
                    });
                    rightImg?.Dispose();

                    using var ms = new MemoryStream();
                    combined.SaveAsJpeg(ms, new JpegEncoder { Quality = 78 });

                    return new RenderedPdfPage
                    {
                        ImageBytes = ms.ToArray(),
                        Width = totalW,
                        Height = maxH,
                        PageNumber = leftPage,
                        TotalPages = totalPages,
                        IsTwoPages = true,
                        LeftPage = leftPage,
                        RightPage = rightPage,
                        HasRightPage = hasRight
                    };
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[PdfService] Windows RenderPdfTwoPagesAsync error: {ex.Message}");
                }
#endif
#if !WINDOWS
                await Task.CompletedTask;
#endif
                return (RenderedPdfPage?)null;
            });

            lock (_cacheLock)
            {
                _inFlightTasks[cacheKey] = renderTask;
            }

            RenderedPdfPage? rendered = null;
            try
            {
                rendered = await renderTask;
            }
            finally
            {
                lock (_cacheLock)
                {
                    _inFlightTasks.Remove(cacheKey);
                }
            }

            if (rendered != null)
            {
                lock (_cacheLock)
                {
                    if (_pageMemoryCache.Count >= MaxMemoryCacheEntries)
                    {
                        var firstKey = _pageMemoryCache.Keys.FirstOrDefault();
                        if (firstKey != null)
                        {
                            _pageMemoryCache.Remove(firstKey);
                        }
                    }
                    _pageMemoryCache[cacheKey] = rendered;
                }
            }

            return rendered;
        }

        /// <summary>
        /// Convertit une liste de fichiers image en un unique fichier PDF multi-pages haute fidélité.
        /// Chaque image occupe 100% de la page avec ses proportions réelles.
        /// </summary>
        public async Task<string> ConvertImagesToPdfAsync(IEnumerable<string> imagePaths, string outputPdfPath, List<int>? rotations = null)
        {
            return await Task.Run(() =>
            {
                var imageList = imagePaths.ToList();
                var pageItems = new List<PdfPageItem>();

                for (int i = 0; i < imageList.Count; i++)
                {
                    int rot = (rotations != null && i < rotations.Count) ? rotations[i] : 0;
                    pageItems.Add(new PdfPageItem
                    {
                        ImagePath = imageList[i],
                        Rotation = rot,
                        PageNumber = i + 1
                    });
                }

                return BuildPdfFromItemsInternal(pageItems, outputPdfPath);
            });
        }

        /// <summary>
        /// Assemble une liste d'éléments images en un nouveau fichier PDF.
        /// </summary>
        public async Task<string> BuildPdfFromItemsAsync(IEnumerable<PdfPageItem> items, string outputPdfPath)
        {
            return await Task.Run(() =>
            {
                return BuildPdfFromItemsInternal(items, outputPdfPath);
            });
        }

        /// <summary>
        /// Extrait les pages d'un document PDF existant sous forme d'images haute netteté pour réassemblage.
        /// </summary>
        public async Task<List<PdfPageItem>> ExtractPdfPagesAsync(string pdfPath, string cacheDir)
        {
            return await Task.Run(() =>
            {
                var list = new List<PdfPageItem>();
                if (string.IsNullOrWhiteSpace(pdfPath) || !File.Exists(pdfPath)) return list;

                if (!Directory.Exists(cacheDir))
                {
                    Directory.CreateDirectory(cacheDir);
                }

#if ANDROID
                ParcelFileDescriptor? fileDescriptor = null;
                PdfRenderer? renderer = null;
                try
                {
                    var file = new Java.IO.File(pdfPath);
                    fileDescriptor = ParcelFileDescriptor.Open(file, ParcelFileMode.ReadOnly);
                    if (fileDescriptor != null)
                    {
                        renderer = new PdfRenderer(fileDescriptor);
                        int pageCount = renderer.PageCount;

                        for (int i = 0; i < pageCount; i++)
                        {
                            PdfRenderer.Page? page = null;
                            try
                            {
                                page = renderer.OpenPage(i);
                                float scale = 2.0f; // 144 DPI pour un rendu haute netteté
                                int renderWidth = Math.Max(1, (int)(page.Width * scale));
                                int renderHeight = Math.Max(1, (int)(page.Height * scale));

                                using var bitmap = Bitmap.CreateBitmap(renderWidth, renderHeight, Bitmap.Config.Argb8888!);
                                bitmap.EraseColor(Android.Graphics.Color.White);

                                page.Render(bitmap, null, null, PdfRenderMode.ForDisplay);

                                string pageImagePath = Path.Combine(cacheDir, $"pdf_extracted_{Guid.NewGuid()}_{i + 1}.jpg");
                                using (var stream = File.Create(pageImagePath))
                                {
                                    bitmap.Compress(Bitmap.CompressFormat.Jpeg!, 90, stream);
                                }
                                try { bitmap.Recycle(); } catch { }

                                list.Add(new PdfPageItem
                                {
                                    ImagePath = pageImagePath,
                                    DisplayName = $"Page {i + 1}",
                                    ThumbnailSource = ImageSource.FromFile(pageImagePath),
                                    PageNumber = i + 1,
                                    Rotation = 0
                                });
                            }
                            catch (Exception pageEx)
                            {
                                System.Diagnostics.Debug.WriteLine($"[PdfService] Android ExtractPdfPagesAsync page {i + 1} error: {pageEx.Message}");
                            }
                            finally
                            {
                                try { page?.Close(); } catch { }
                                try { page?.Dispose(); } catch { }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[PdfService] Android ExtractPdfPagesAsync error: {ex.Message}");
                }
                finally
                {
                    try { renderer?.Close(); } catch { }
                    try { renderer?.Dispose(); } catch { }
                    try { fileDescriptor?.Close(); } catch { }
                    try { fileDescriptor?.Dispose(); } catch { }
                }
#endif
#if WINDOWS
                try
                {
                    var storageFile = StorageFile.GetFileFromPathAsync(pdfPath).AsTask().GetAwaiter().GetResult();
                    var pdfDoc = PdfDocument.LoadFromFileAsync(storageFile).AsTask().GetAwaiter().GetResult();
                    uint pageCount = pdfDoc.PageCount;

                    for (uint i = 0; i < pageCount; i++)
                    {
                        try
                        {
                            using var page = pdfDoc.GetPage(i);
                            string pageImagePath = Path.Combine(cacheDir, $"pdf_extracted_{Guid.NewGuid()}_{i + 1}.jpg");

                            using var memStream = new InMemoryRandomAccessStream();
                            var renderOptions = new PdfPageRenderOptions
                            {
                                DestinationWidth = (uint)Math.Max(1, (int)(page.Size.Width * 2)),
                                DestinationHeight = (uint)Math.Max(1, (int)(page.Size.Height * 2))
                            };

                            page.RenderToStreamAsync(memStream, renderOptions).AsTask().GetAwaiter().GetResult();

                            using var readStream = memStream.AsStreamForRead();
                            using var fileStream = File.Create(pageImagePath);
                            readStream.CopyTo(fileStream);

                            list.Add(new PdfPageItem
                            {
                                ImagePath = pageImagePath,
                                DisplayName = $"Page {i + 1}",
                                ThumbnailSource = ImageSource.FromFile(pageImagePath),
                                PageNumber = (int)(i + 1),
                                Rotation = 0
                            });
                        }
                        catch (Exception pageEx)
                        {
                            System.Diagnostics.Debug.WriteLine($"[PdfService] Windows ExtractPdfPagesAsync page {i + 1} error: {pageEx.Message}");
                        }
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[PdfService] Windows ExtractPdfPagesAsync error: {ex.Message}");
                }
#endif
#if IOS || MACCATALYST
                try
                {
                    using var url = Foundation.NSUrl.FromFilename(pdfPath);
                    using var pdfDoc = new PdfKit.PdfDocument(url);
                    if (pdfDoc != null)
                    {
                        nint pageCount = pdfDoc.PageCount;
                        for (nint i = 0; i < pageCount; i++)
                        {
                            using var page = pdfDoc.GetPage(i);
                            if (page != null)
                            {
                                var rect = page.GetBoundsForBox(PdfKit.PdfDisplayBox.Media);
                                var size = new CoreGraphics.CGSize(rect.Width * 2, rect.Height * 2);
                                using var img = page.GetThumbnail(size, PdfKit.PdfDisplayBox.Media);
                                if (img != null)
                                {
                                    string pageImagePath = Path.Combine(cacheDir, $"pdf_extracted_{Guid.NewGuid()}_{i + 1}.jpg");
                                    using var jpegData = img.AsJPEG(0.9f);
                                    if (jpegData != null)
                                    {
                                        using var saveUrl = Foundation.NSUrl.FromFilename(pageImagePath);
                                        jpegData.Save(saveUrl, true);
                                        list.Add(new PdfPageItem
                                        {
                                            ImagePath = pageImagePath,
                                            DisplayName = $"Page {i + 1}",
                                            ThumbnailSource = ImageSource.FromFile(pageImagePath),
                                            PageNumber = (int)(i + 1),
                                            Rotation = 0
                                        });
                                    }
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[PdfService] iOS ExtractPdfPagesAsync error: {ex.Message}");
                }
#endif
                return list;
            });
        }

        /// <summary>
        /// Génère une image de page blanche (format standard A4) pour insertion dans une partition.
        /// </summary>
        public async Task<PdfPageItem> CreateBlankPageItemAsync(string cacheDir, int pageNumber, int width = 1240, int height = 1754)
        {
            return await Task.Run(() =>
            {
                if (!Directory.Exists(cacheDir))
                {
                    Directory.CreateDirectory(cacheDir);
                }

                string pageImagePath = Path.Combine(cacheDir, $"pdf_blank_{Guid.NewGuid()}_{pageNumber}.jpg");
                using (var blank = new SixLabors.ImageSharp.Image<SixLabors.ImageSharp.PixelFormats.Rgb24>(width, height))
                {
                    blank.Mutate(ctx => ctx.BackgroundColor(SixLabors.ImageSharp.Color.White));
                    blank.SaveAsJpeg(pageImagePath, new JpegEncoder { Quality = 90 });
                }

                return new PdfPageItem
                {
                    ImagePath = pageImagePath,
                    DisplayName = $"Page Blanche {pageNumber}",
                    ThumbnailSource = ImageSource.FromFile(pageImagePath),
                    PageNumber = pageNumber,
                    Rotation = 0
                };
            });
        }

        private string BuildPdfFromItemsInternal(IEnumerable<PdfPageItem> items, string outputPdfPath)
        {
            var itemList = items.Where(it => !string.IsNullOrEmpty(it.ImagePath) && File.Exists(it.ImagePath)).ToList();
            if (!itemList.Any())
            {
                throw new InvalidOperationException("Aucune image valide à convertir en PDF.");
            }

            var dir = Path.GetDirectoryName(outputPdfPath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            // Préparer les données JPEG encodées pour chaque page
            var encodedPages = new List<(byte[] JpegBytes, int Width, int Height)>();

            foreach (var item in itemList)
            {
                byte[] jpegBytes;
                int width;
                int height;

                try
                {
                    using var sourceImage = SixLabors.ImageSharp.Image.Load<SixLabors.ImageSharp.PixelFormats.Rgba32>(item.ImagePath!);

                    // Correction automatique de l'orientation Exif de l'appareil photo
                    sourceImage.Mutate(x => x.AutoOrient());

                    // Appliquer la rotation demandée par l'utilisateur
                    int normalizedRotation = (item.Rotation % 360 + 360) % 360;
                    if (normalizedRotation == 90)
                    {
                        sourceImage.Mutate(x => x.Rotate(RotateMode.Rotate90));
                    }
                    else if (normalizedRotation == 180)
                    {
                        sourceImage.Mutate(x => x.Rotate(RotateMode.Rotate180));
                    }
                    else if (normalizedRotation == 270)
                    {
                        sourceImage.Mutate(x => x.Rotate(RotateMode.Rotate270));
                    }

                    // Limiter la taille maximale à 2480px (équivalent 300 DPI A4) pour économiser la mémoire et accélérer le traitement
                    int maxDimension = 2480;
                    if (sourceImage.Width > maxDimension || sourceImage.Height > maxDimension)
                    {
                        sourceImage.Mutate(x => x.Resize(new ResizeOptions
                        {
                            Size = new SixLabors.ImageSharp.Size(maxDimension, maxDimension),
                            Mode = SixLabors.ImageSharp.Processing.ResizeMode.Max
                        }));
                    }

                    // Aplatir sur un fond blanc pur en RGB24 (3 canaux garantis : évite le bug des 3 miniatures sur images 1-canal N&B/niveaux de gris)
                    using var rgbImage = new Image<SixLabors.ImageSharp.PixelFormats.Rgb24>(sourceImage.Width, sourceImage.Height);
                    rgbImage.Mutate(ctx =>
                    {
                        ctx.BackgroundColor(SixLabors.ImageSharp.Color.White);
                        ctx.DrawImage(sourceImage, new SixLabors.ImageSharp.Point(0, 0), 1f);
                    });

                    using var ms = new MemoryStream();
                    rgbImage.SaveAsJpeg(ms, new JpegEncoder
                    {
                        Quality = 90,
                        ColorType = JpegColorType.Rgb
                    });

                    jpegBytes = ms.ToArray();
                    width = rgbImage.Width;
                    height = rgbImage.Height;
                }
                catch (Exception)
                {
#if ANDROID
                    // Fallback natif Android (supporte HEIC, WebP, etc.)
                    using var bmp = BitmapFactory.DecodeFile(item.ImagePath!);
                    if (bmp == null) throw;

                    int rot = (item.Rotation % 360 + 360) % 360;
                    Bitmap finalBmp = bmp;
                    if (rot != 0)
                    {
                        var matrix = new Matrix();
                        matrix.PostRotate(rot);
                        finalBmp = Bitmap.CreateBitmap(bmp, 0, 0, bmp.Width, bmp.Height, matrix, true);
                    }

                    using var ms = new MemoryStream();
                    finalBmp.Compress(Bitmap.CompressFormat.Jpeg!, 90, ms);
                    jpegBytes = ms.ToArray();
                    width = finalBmp.Width;
                    height = finalBmp.Height;

                    if (finalBmp != bmp) finalBmp.Dispose();
#else
                    throw;
#endif
                }

                encodedPages.Add((jpegBytes, width, height));
            }

            // Écriture du document PDF standard conforme ISO 32000-1 (PDF 1.4)
            using var fileStream = File.Create(outputPdfPath);
            using var writer = new BinaryWriter(fileStream, Encoding.ASCII);

            var offsets = new List<long>();
            offsets.Add(0); // Index 0 non utilisé dans xref

            void WriteString(string str)
            {
                var bytes = Encoding.ASCII.GetBytes(str);
                writer.Write(bytes);
            }

            // 1. En-tête PDF
            WriteString("%PDF-1.4\n%\xe2\xe3\xcf\xd3\n");

            int pageCount = encodedPages.Count;

            // Structure des IDs d'objets :
            // Obj 1 : Catalog
            // Obj 2 : Pages collection
            // Pour chaque page i (0-based) :
            //   Obj (3 + i*3)     : Page
            //   Obj (3 + i*3 + 1) : Contents (stream de dessin)
            //   Obj (3 + i*3 + 2) : Image XObject (/Filter /DCTDecode)

            int catalogId = 1;
            int pagesRootId = 2;

            // Obj 1 : Catalog
            offsets.Add(fileStream.Position);
            WriteString($"{catalogId} 0 obj\n<< /Type /Catalog /Pages {pagesRootId} 0 R >>\nendobj\n");

            // Obj 2 : Pages
            var pageKidsRefs = new StringBuilder();
            for (int i = 0; i < pageCount; i++)
            {
                int pageObjId = 3 + i * 3;
                pageKidsRefs.Append($"{pageObjId} 0 R ");
            }

            offsets.Add(fileStream.Position);
            WriteString($"{pagesRootId} 0 obj\n<< /Type /Pages /Kids [ {pageKidsRefs.ToString().Trim()} ] /Count {pageCount} >>\nendobj\n");

            // Pour chaque page
            for (int i = 0; i < pageCount; i++)
            {
                var (jpegBytes, width, height) = encodedPages[i];

                int pageObjId = 3 + i * 3;
                int contentsObjId = pageObjId + 1;
                int imageObjId = pageObjId + 2;

                // Flux de commande pour afficher l'image plein cadre sur la page
                string contentStream = $"q\n{width} 0 0 {height} 0 0 cm\n/Im1 Do\nQ\n";
                byte[] contentBytes = Encoding.ASCII.GetBytes(contentStream);

                // Page Object
                offsets.Add(fileStream.Position);
                WriteString($"{pageObjId} 0 obj\n");
                WriteString($"<< /Type /Page\n");
                WriteString($"   /Parent {pagesRootId} 0 R\n");
                WriteString($"   /MediaBox [ 0 0 {width} {height} ]\n");
                WriteString($"   /Contents {contentsObjId} 0 R\n");
                WriteString($"   /Resources <<\n");
                WriteString($"     /ProcSet [ /PDF /ImageC ]\n");
                WriteString($"     /XObject << /Im1 {imageObjId} 0 R >>\n");
                WriteString($"   >>\n");
                WriteString($">>\nendobj\n");

                // Contents Object
                offsets.Add(fileStream.Position);
                WriteString($"{contentsObjId} 0 obj\n");
                WriteString($"<< /Length {contentBytes.Length} >>\n");
                WriteString("stream\n");
                writer.Write(contentBytes);
                WriteString("\nendstream\nendobj\n");

                // Image XObject
                offsets.Add(fileStream.Position);
                WriteString($"{imageObjId} 0 obj\n");
                WriteString($"<< /Type /XObject\n");
                WriteString($"   /Subtype /Image\n");
                WriteString($"   /Width {width}\n");
                WriteString($"   /Height {height}\n");
                WriteString($"   /ColorSpace /DeviceRGB\n");
                WriteString($"   /BitsPerComponent 8\n");
                WriteString($"   /Filter /DCTDecode\n");
                WriteString($"   /Length {jpegBytes.Length}\n");
                WriteString($">>\n");
                WriteString("stream\n");
                writer.Write(jpegBytes);
                WriteString("\nendstream\nendobj\n");
            }

            // Table XRef
            long xrefOffset = fileStream.Position;
            int totalObjects = 2 + pageCount * 3;

            WriteString($"xref\n0 {totalObjects + 1}\n");
            WriteString("0000000000 65535 f \n");

            for (int i = 1; i <= totalObjects; i++)
            {
                long objOffset = offsets[i];
                WriteString($"{objOffset:D10} 00000 n \n");
            }

            // Trailer
            WriteString("trailer\n");
            WriteString($"<< /Size {totalObjects + 1}\n");
            WriteString($"   /Root {catalogId} 0 R\n");
            WriteString($">>\n");
            WriteString("startxref\n");
            WriteString($"{xrefOffset}\n");
            WriteString("%%EOF\n");

            fileStream.Flush();
            return outputPdfPath;
        }
    }
}
