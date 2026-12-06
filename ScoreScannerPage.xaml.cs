using MusicScoreManager.Models;
using MusicScoreManager.Services;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using Path = System.IO.Path;
using Image = SixLabors.ImageSharp.Image;
using PointF = Microsoft.Maui.Graphics.PointF;

namespace MusicScoreManager;

public class ScannerPageItem
{
    public string OriginalImagePath { get; set; } = string.Empty;
    public string CroppedImagePath { get; set; } = string.Empty;
    public string ProcessedImagePath { get; set; } = string.Empty;
    public double CropLeft { get; set; } = 0.0;
    public double CropTop { get; set; } = 0.0;
    public double CropRight { get; set; } = 1.0;
    public double CropBottom { get; set; } = 1.0;
    public int Rotation { get; set; } = 0;
    public int PageIndex { get; set; } = 1;
}

public partial class ScoreScannerPage : ContentPage
{
    private readonly DatabaseService _databaseService;
    private readonly PdfService _pdfService;
    private readonly SettingsService _settingsService;
    private readonly List<ScannerPageItem> _scannedPages = new();

    public ScoreScannerPage(DatabaseService? databaseService = null, PdfService? pdfService = null)
    {
        InitializeComponent();
        _databaseService = databaseService ?? new DatabaseService();
        _pdfService = pdfService ?? new PdfService();
        _settingsService = new SettingsService();

        InitFilterPicker();
        UpdateUI();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        try
        {
            await LoadCategoriesAsync();
        }
        catch { }
    }

    private async Task LoadCategoriesAsync(string? preSelectCategory = null)
    {
        var categories = await _databaseService.GetCategoriesAsync();
        ScoreCategoryPicker.ItemsSource = categories;

        string defaultCategory = _settingsService.DefaultCategory;
        if (!string.IsNullOrEmpty(preSelectCategory) && categories.Contains(preSelectCategory))
        {
            ScoreCategoryPicker.SelectedItem = preSelectCategory;
        }
        else if (categories.Contains(defaultCategory))
        {
            ScoreCategoryPicker.SelectedItem = defaultCategory;
        }
        else if (categories.Any())
        {
            ScoreCategoryPicker.SelectedIndex = 0;
        }
    }

    private async void OnAddNewCategoryInScannerClicked(object? sender, EventArgs e)
    {
        var loc = LocalizationService.Instance;
        string title = loc.GetString("Score_Category_New_Title", "Nouveau dossier");
        string prompt = loc.GetString("Score_Category_New_Prompt", "Entrez le nom du nouveau dossier / catégorie :");
        string ok = loc.GetString("Common_OK", "OK");
        string cancel = loc.GetString("Common_Cancel", "Annuler");

        string? result = await DisplayPromptAsync(title, prompt, ok, cancel);
        if (!string.IsNullOrWhiteSpace(result))
        {
            string clean = result.Trim();
            await _databaseService.CreateCategoryAsync(clean);
            await LoadCategoriesAsync(clean);
        }
    }

    private void InitFilterPicker()
    {
        var loc = LocalizationService.Instance;
        EnhancementFilterPicker.ItemsSource = new List<string>
        {
            loc.GetString("ScoreScanner_Filter_BW", "Partition N&B optimisée (Haut contraste)"),
            loc.GetString("ScoreScanner_Filter_Gray", "Niveaux de gris"),
            loc.GetString("ScoreScanner_Filter_Original", "Couleur originale")
        };
        EnhancementFilterPicker.SelectedIndex = 0; // N&B optimisé par défaut
    }

    private async void OnBackClicked(object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    private async void OnTakePhotoClicked(object? sender, EventArgs e)
    {
        var loc = LocalizationService.Instance;

        try
        {
            if (!MediaPicker.Default.IsCaptureSupported)
            {
                await DisplayAlertAsync(loc.GetString("Common_Info", "Information"),
                    loc.GetString("ScoreScanner_No_Camera", "L'appareil photo n'est pas disponible sur cet appareil. Utilisez le bouton 'Choisir une image'."),
                    loc.GetString("Common_OK", "OK"));
                return;
            }

            var status = await Permissions.CheckStatusAsync<Permissions.Camera>();
            if (status != PermissionStatus.Granted)
            {
                status = await Permissions.RequestAsync<Permissions.Camera>();
            }

            if (status != PermissionStatus.Granted)
            {
                await DisplayAlertAsync(loc.GetString("Common_Warning", "Attention"),
                    loc.GetString("ScoreScanner_Camera_Permission", "L'autorisation d'accéder à l'appareil photo est requise pour numériser une partition."),
                    loc.GetString("Common_OK", "OK"));
                return;
            }

            var photo = await MediaPicker.Default.CapturePhotoAsync();
            if (photo != null)
            {
                await ProcessCapturedFileWithCropAsync(photo);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[ScoreScanner] Erreur capture photo: {ex.Message}");
            await DisplayAlertAsync(loc.GetString("Common_Error", "Erreur"), ex.Message, loc.GetString("Common_OK", "OK"));
        }
    }

    private async void OnPickImageClicked(object? sender, EventArgs e)
    {
        try
        {
            var results = await FilePicker.Default.PickMultipleAsync(new PickOptions
            {
                PickerTitle = LocalizationService.Instance.GetString("ScoreScanner_PickImage", "Sélectionner des photos de partition"),
                FileTypes = FilePickerFileType.Images
            });

            if (results != null)
            {
                var fileList = results.Where(f => f != null).Cast<FileResult>().ToList();
                if (fileList.Count == 1)
                {
                    await ProcessCapturedFileWithCropAsync(fileList[0]);
                }
                else
                {
                    foreach (var file in fileList)
                    {
                        await ProcessAndAddCapturedFileAsync(file);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[ScoreScanner] Erreur sélection photo: {ex.Message}");
        }
    }

    private async Task<string> SaveNormalizedCapturedFileAsync(FileResult file)
    {
        string cacheDir = Path.Combine(FileSystem.CacheDirectory, "Scanner");
        if (!Directory.Exists(cacheDir)) Directory.CreateDirectory(cacheDir);

        string originalTempPath = Path.Combine(cacheDir, $"raw_{Guid.NewGuid():N}.jpg");
        using (var stream = await file.OpenReadAsync())
        using (var fileStream = File.Create(originalTempPath))
        {
            await stream.CopyToAsync(fileStream);
        }

        // Normaliser l'orientation EXIF dans les pixels pour que les poignées de recadrage correspondent 1:1
        await Task.Run(() =>
        {
            try
            {
                using var img = Image.Load(originalTempPath);
                img.Mutate(x => x.AutoOrient());
                img.SaveAsJpeg(originalTempPath);
            }
            catch { }
        });

        return originalTempPath;
    }

    private void ShowScannerLoading(string? message = null)
    {
        if (ScannerLoadingLabel != null)
        {
            ScannerLoadingLabel.Text = string.IsNullOrWhiteSpace(message)
                ? LocalizationService.Instance.GetString("Scanner_Processing", "Traitement en cours...")
                : message;
        }
        if (ScannerLoadingOverlay != null)
        {
            ScannerLoadingOverlay.IsVisible = true;
        }
    }

    private void HideScannerLoading()
    {
        if (ScannerLoadingOverlay != null)
        {
            ScannerLoadingOverlay.IsVisible = false;
        }
    }

    private async Task ProcessCapturedFileWithCropAsync(FileResult file)
    {
        ShowScannerLoading();
        try
        {
            string originalTempPath = await SaveNormalizedCapturedFileAsync(file);
            var newItem = new ScannerPageItem
            {
                OriginalImagePath = originalTempPath,
                CroppedImagePath = originalTempPath,
                ProcessedImagePath = originalTempPath,
                Rotation = 0,
                PageIndex = _scannedPages.Count + 1
            };
            await OpenPageEditorAsync(newItem, isNewCapture: true);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[ScoreScanner] Erreur capture/recadrage: {ex.Message}");
        }
        finally
        {
            HideScannerLoading();
        }
    }

    private async Task ProcessAndAddCapturedFileAsync(FileResult file)
    {
        ShowScannerLoading();
        try
        {
            string originalTempPath = await SaveNormalizedCapturedFileAsync(file);

            int filterIndex = EnhancementFilterPicker.SelectedIndex;
            string processedPath = await ApplyImageEnhancementAsync(originalTempPath, filterIndex);

            var pageItem = new ScannerPageItem
            {
                OriginalImagePath = originalTempPath,
                CroppedImagePath = originalTempPath,
                ProcessedImagePath = processedPath,
                Rotation = 0,
                PageIndex = _scannedPages.Count + 1
            };

            _scannedPages.Add(pageItem);
            UpdateUI();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[ScoreScanner] Erreur traitement page: {ex.Message}");
        }
        finally
        {
            HideScannerLoading();
        }
    }

    private async Task<string> ApplyImageEnhancementAsync(string sourcePath, int filterIndex)
    {
        return await Task.Run(() =>
        {
            // 0 = N&B optimisé partition, 1 = Niveaux de gris, 2 = Original
            if (filterIndex == 2)
            {
                return sourcePath;
            }

            string outPath = Path.Combine(Path.GetDirectoryName(sourcePath)!, $"proc_{Guid.NewGuid():N}.jpg");

            try
            {
                using var image = Image.Load(sourcePath);

                if (filterIndex == 0)
                {
                    // Partition N&B optimisée : blanchiment du fond gris/jaune, renforcement noir des portées
                    image.Mutate(ctx => ctx
                        .Grayscale()
                        .Contrast(1.65f)
                        .Brightness(1.15f));
                }
                else if (filterIndex == 1)
                {
                    // Niveaux de gris haute fidélité
                    image.Mutate(ctx => ctx
                        .Grayscale()
                        .Contrast(1.2f));
                }

                image.SaveAsJpeg(outPath);
                return outPath;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[ScoreScanner] Échec filtre ImageSharp, utilisation brute: {ex.Message}");
                return sourcePath;
            }
        });
    }

    private async void OnEnhancementFilterChanged(object? sender, EventArgs e)
    {
        if (!_scannedPages.Any()) return;

        ShowScannerLoading();
        try
        {
            int filterIndex = EnhancementFilterPicker.SelectedIndex;
            for (int i = 0; i < _scannedPages.Count; i++)
            {
                var page = _scannedPages[i];
                string src = string.IsNullOrEmpty(page.CroppedImagePath) ? page.OriginalImagePath : page.CroppedImagePath;
                page.ProcessedImagePath = await ApplyImageEnhancementAsync(src, filterIndex);
            }

            RenderPagesList();
        }
        finally
        {
            HideScannerLoading();
        }
    }

    private void UpdateUI()
    {
        var loc = LocalizationService.Instance;
        int count = _scannedPages.Count;

        bool hasPages = count > 0;
        GenerateScoreTopButton.IsEnabled = hasPages;
        GenerateScoreBottomButton.IsEnabled = hasPages;
        ClearAllButton.IsVisible = hasPages;
        EmptyPagesBox.IsVisible = !hasPages;

        PagesCountLabel.Text = hasPages
            ? string.Format(loc.GetString("ScoreScanner_Pages_Count", "{0} page(s) numérisée(s)"), count)
            : loc.GetString("ScoreScanner_No_Pages", "Aucune page numérisée");

        RenderPagesList();
    }

    private void RenderPagesList()
    {
        PagesContainer.Children.Clear();

        for (int i = 0; i < _scannedPages.Count; i++)
        {
            int index = i;
            var page = _scannedPages[index];
            page.PageIndex = index + 1;

            var card = BuildPageCardUI(page, index);
            PagesContainer.Children.Add(card);
        }
    }

    private View BuildPageCardUI(ScannerPageItem page, int index)
    {
        var border = new Border
        {
            BackgroundColor = Microsoft.Maui.Graphics.Color.FromArgb("#1E1E2A"),
            Stroke = Microsoft.Maui.Graphics.Color.FromArgb("#333344"),
            StrokeThickness = 1,
            Padding = new Thickness(12, 10),
            StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = 10 }
        };

        var grid = new Grid
        {
            ColumnDefinitions = new ColumnDefinitionCollection
            {
                new ColumnDefinition(new GridLength(70, GridUnitType.Absolute)),
                new ColumnDefinition(GridLength.Star),
                new ColumnDefinition(GridLength.Auto)
            },
            ColumnSpacing = 12,
            VerticalOptions = LayoutOptions.Center
        };

        // Vignette de la page (cliquable pour afficher en plein écran et accéder aux outils)
        var thumbBorder = new Border
        {
            BackgroundColor = Microsoft.Maui.Graphics.Color.FromArgb("#14141C"),
            Stroke = Microsoft.Maui.Graphics.Color.FromArgb("#3D3D55"),
            StrokeThickness = 1,
            Padding = 2,
            HeightRequest = 92,
            WidthRequest = 70,
            VerticalOptions = LayoutOptions.Center,
            StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = 6 }
        };
        var img = new Microsoft.Maui.Controls.Image
        {
            Source = ImageSource.FromFile(page.ProcessedImagePath),
            Aspect = Aspect.AspectFit,
            HeightRequest = 86,
            WidthRequest = 64,
            Rotation = page.Rotation,
            VerticalOptions = LayoutOptions.Center,
            InputTransparent = true
        };
        thumbBorder.Content = img;
        var thumbTap = new TapGestureRecognizer();
        thumbTap.Tapped += async (s, e) => await OpenPageEditorAsync(page, isNewCapture: false);
        thumbBorder.GestureRecognizers.Add(thumbTap);

        grid.Children.Add(thumbBorder);
        Grid.SetColumn(thumbBorder, 0);

        // Informations de la page
        var infoStack = new VerticalStackLayout
        {
            VerticalOptions = LayoutOptions.Center,
            Spacing = 4
        };

        var loc = LocalizationService.Instance;
        var pageLabel = new Label
        {
            Text = string.Format(loc.GetString("Scanner_Page_Number", "Page {0}"), page.PageIndex),
            TextColor = Colors.White,
            FontSize = 15,
            FontAttributes = FontAttributes.Bold
        };
        infoStack.Children.Add(pageLabel);

        var rotLabel = new Label
        {
            Text = string.Format(loc.GetString("Scanner_Page_Rotation", "Rotation: {0}°"), page.Rotation),
            TextColor = Microsoft.Maui.Graphics.Color.FromArgb("#8888AA"),
            FontSize = 11
        };
        infoStack.Children.Add(rotLabel);

        grid.Children.Add(infoStack);
        Grid.SetColumn(infoStack, 1);

        // Barre de boutons d'action
        var actionsStack = new HorizontalStackLayout
        {
            VerticalOptions = LayoutOptions.Center,
            Spacing = 6
        };

        // Bouton rotation horaire 90°
        var rotRightBtn = new Button
        {
            Text = "⟳",
            FontSize = 16,
            FontAttributes = FontAttributes.Bold,
            BackgroundColor = Microsoft.Maui.Graphics.Color.FromArgb("#2A2D3E"),
            TextColor = Microsoft.Maui.Graphics.Color.FromArgb("#007ACC"),
            WidthRequest = 36,
            HeightRequest = 36,
            Padding = new Thickness(0),
            CornerRadius = 6
        };
        rotRightBtn.Clicked += (s, e) =>
        {
            page.Rotation = (page.Rotation + 90) % 360;
            rotLabel.Text = string.Format(loc.GetString("Scanner_Page_Rotation", "Rotation: {0}°"), page.Rotation);
            img.Rotation = page.Rotation;
        };
        actionsStack.Children.Add(rotRightBtn);

        // Monter
        if (index > 0)
        {
            var upBtn = new Button
            {
                Text = "▲",
                FontSize = 12,
                BackgroundColor = Microsoft.Maui.Graphics.Color.FromArgb("#2A2D3E"),
                TextColor = Colors.White,
                WidthRequest = 34,
                HeightRequest = 36,
                Padding = new Thickness(0),
                CornerRadius = 6
            };
            upBtn.Clicked += (s, e) =>
            {
                (_scannedPages[index - 1], _scannedPages[index]) = (_scannedPages[index], _scannedPages[index - 1]);
                UpdateUI();
            };
            actionsStack.Children.Add(upBtn);
        }

        // Descendre
        if (index < _scannedPages.Count - 1)
        {
            var downBtn = new Button
            {
                Text = "▼",
                FontSize = 12,
                BackgroundColor = Microsoft.Maui.Graphics.Color.FromArgb("#2A2D3E"),
                TextColor = Colors.White,
                WidthRequest = 34,
                HeightRequest = 36,
                Padding = new Thickness(0),
                CornerRadius = 6
            };
            downBtn.Clicked += (s, e) =>
            {
                (_scannedPages[index + 1], _scannedPages[index]) = (_scannedPages[index], _scannedPages[index + 1]);
                UpdateUI();
            };
            actionsStack.Children.Add(downBtn);
        }

        // Supprimer
        var delBtn = new Button
        {
            Text = "✕",
            FontSize = 14,
            FontAttributes = FontAttributes.Bold,
            BackgroundColor = Microsoft.Maui.Graphics.Color.FromArgb("#3A2226"),
            TextColor = Microsoft.Maui.Graphics.Color.FromArgb("#FF5252"),
            WidthRequest = 36,
            HeightRequest = 36,
            Padding = new Thickness(0),
            CornerRadius = 6
        };
        delBtn.Clicked += (s, e) =>
        {
            _scannedPages.RemoveAt(index);
            UpdateUI();
        };
        actionsStack.Children.Add(delBtn);

        grid.Children.Add(actionsStack);
        Grid.SetColumn(actionsStack, 2);

        border.Content = grid;
        return border;
    }

    private void OnClearAllPagesClicked(object? sender, EventArgs e)
    {
        _scannedPages.Clear();
        UpdateUI();
    }

    private async void OnGenerateScoreClicked(object? sender, EventArgs e)
    {
        var loc = LocalizationService.Instance;

        if (!_scannedPages.Any())
        {
            await DisplayAlertAsync(loc.GetString("Common_Error", "Erreur"),
                loc.GetString("ScoreScanner_No_Page_Error", "Veuillez numériser au moins une page pour créer la partition."),
                loc.GetString("Common_OK", "OK"));
            return;
        }

        string title = ScoreTitleEntry.Text?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(title))
        {
            title = $"Partition_{DateTime.Now:yyyyMMdd_HHmm}";
        }

        string composer = ScoreComposerEntry.Text?.Trim() ?? string.Empty;

        GenerateScoreTopButton.IsEnabled = false;
        GenerateScoreBottomButton.IsEnabled = false;
        string creatingText = loc.GetString("Scanner_Creating_Pdf", "⏳ Création du PDF...");
        GenerateScoreBottomButton.Text = creatingText;
        ShowScannerLoading(creatingText);

        try
        {
            string selectedCategory = ScoreCategoryPicker.SelectedItem as string ?? _settingsService.DefaultCategory;
            var rootDir = _settingsService.ScoresRootDirectory;
            if (!Directory.Exists(rootDir)) Directory.CreateDirectory(rootDir);

            var destDir = Path.Combine(rootDir, selectedCategory);
            if (!Directory.Exists(destDir)) Directory.CreateDirectory(destDir);

            var invalidChars = Path.GetInvalidFileNameChars();
            var cleanTitle = new string(title.Select(ch => invalidChars.Contains(ch) ? '_' : ch).ToArray()).Replace(" ", "_");

            string localPdfPath = Path.Combine(destDir, $"{cleanTitle}.pdf");
            int counter = 1;
            while (File.Exists(localPdfPath))
            {
                localPdfPath = Path.Combine(destDir, $"{cleanTitle}_{counter}.pdf");
                counter++;
            }

            var imagePaths = _scannedPages.Select(p => p.ProcessedImagePath).ToList();
            var rotations = _scannedPages.Select(p => p.Rotation).ToList();

            // Génération haute fidélité du PDF
            await _pdfService.ConvertImagesToPdfAsync(imagePaths, localPdfPath, rotations);

            // Enregistrement dans la bibliothèque de partitions
            var newScore = new Score
            {
                Title = title,
                Composer = composer,
                Category = selectedCategory,
                FilePath = _settingsService.GetRelativePath(localPdfPath),
                Type = ScoreType.PDF,
                DateAdded = DateTime.Now,
                PageCount = _scannedPages.Count,
                BPM = 120,
                ShowAnnotations = true,
                ShowPageNumber = true
            };

            await _databaseService.SaveScoreAsync(newScore);

            bool openNow = await DisplayAlertAsync(
                loc.GetString("ScoreScanner_Success_Title", "Partition créée !"),
                string.Format(loc.GetString("ScoreScanner_Success_Msg", "La partition '{0}' a été créée avec succès ({1} pages) et ajoutée à votre bibliothèque.\n\nSouhaitez-vous l'ouvrir maintenant ?"), title, _scannedPages.Count),
                loc.GetString("Score_Open", "Ouvrir"),
                loc.GetString("Common_Close", "Fermer"));

            if (openNow)
            {
                await Navigation.PushAsync(new ViewerPage(newScore));
            }
            else
            {
                await Navigation.PopAsync();
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[ScoreScanner] Erreur génération: {ex.Message}");
            await DisplayAlertAsync(loc.GetString("Common_Error", "Erreur"), ex.Message, loc.GetString("Common_OK", "OK"));
        }
        finally
        {
            HideScannerLoading();
            GenerateScoreTopButton.IsEnabled = true;
            GenerateScoreBottomButton.IsEnabled = true;
            GenerateScoreBottomButton.Text = LocalizationService.Instance.GetString("ScoreScanner_Generate_Full", "📑 Créer la partition PDF");
        }
    }

    #region Éditeur plein écran & Recadrage 4 coins / 4 bords

    private enum CropDragTarget
    {
        None,
        TopLeft,
        TopRight,
        BottomLeft,
        BottomRight,
        Left,
        Top,
        Right,
        Bottom,
        Move
    }

    private ScannerPageItem? _editingPage;
    private bool _isNewCaptureMode = false;
    private bool _isCropMode = false;
    private int _editorRotation = 0;
    private int _editorTargetPageNumber = 1;
    private double _cropLeft = 0.0;
    private double _cropTop = 0.0;
    private double _cropRight = 1.0;
    private double _cropBottom = 1.0;
    private int _editorImagePixelWidth = 1;
    private int _editorImagePixelHeight = 1;
    private CropDragTarget _activeDragTarget = CropDragTarget.None;
    private Microsoft.Maui.Graphics.PointF _lastDragPoint;
    private CropOverlayDrawable? _cropDrawable;

    private async Task OpenPageEditorAsync(ScannerPageItem item, bool isNewCapture)
    {
        _editingPage = item;
        _isNewCaptureMode = isNewCapture;
        _isCropMode = isNewCapture;
        _editorRotation = item.Rotation;
        _editorTargetPageNumber = isNewCapture ? (_scannedPages.Count + 1) : item.PageIndex;
        _cropLeft = item.CropLeft;
        _cropTop = item.CropTop;
        _cropRight = item.CropRight;
        _cropBottom = item.CropBottom;

        if (_cropDrawable == null)
        {
            _cropDrawable = new CropOverlayDrawable(this);
            CropOverlayCanvas.Drawable = _cropDrawable;
        }

        EditorToolsMenu.IsVisible = false;
        EditorToolsToggleButton.IsVisible = !isNewCapture;
        CropOverlayCanvas.IsVisible = _isCropMode;

        UpdateEditorHeaderAndHint();
        await RefreshEditorPreviewImageAsync();
        ScannerEditorOverlay.IsVisible = true;
    }

    private void UpdateEditorHeaderAndHint()
    {
        var loc = LocalizationService.Instance;
        if (_isNewCaptureMode)
        {
            EditorTitleLabel.Text = loc.GetString("ScoreScanner_Crop_Title", "Ajuster le cadrage");
            EditorHintLabel.Text = loc.GetString("ScoreScanner_Crop_Hint", "Déplacez les 4 coins ou bords pour recadrer, ou validez directement.");
        }
        else
        {
            EditorTitleLabel.Text = string.Format(
                loc.GetString("ScoreScanner_Preview_Page_Title", "Page {0} / {1}"),
                _editorTargetPageNumber,
                Math.Max(1, _scannedPages.Count));
            EditorHintLabel.Text = _isCropMode
                ? loc.GetString("ScoreScanner_Crop_Hint", "Déplacez les 4 coins ou bords pour recadrer, ou validez directement.")
                : loc.GetString("ScoreScanner_Preview_Hint", "Utilisez le bouton 🛠️ en bas à droite pour recadrer, pivoter, renuméroter ou supprimer.");
        }
    }

    private async Task RefreshEditorPreviewImageAsync()
    {
        if (_editingPage == null) return;

        string basePath = _isCropMode
            ? _editingPage.OriginalImagePath
            : (string.IsNullOrEmpty(_editingPage.ProcessedImagePath) ? _editingPage.OriginalImagePath : _editingPage.ProcessedImagePath);

        string displayPath = basePath;
        if (_editorRotation != 0)
        {
            string cacheDir = Path.Combine(FileSystem.CacheDirectory, "Scanner");
            if (!Directory.Exists(cacheDir)) Directory.CreateDirectory(cacheDir);
            string rotPath = Path.Combine(cacheDir, $"preview_{Guid.NewGuid():N}.jpg");
            await Task.Run(() =>
            {
                try
                {
                    using var img = Image.Load(basePath);
                    img.Mutate(x => x.Rotate(_editorRotation));
                    img.SaveAsJpeg(rotPath);
                    displayPath = rotPath;
                }
                catch { }
            });
        }

        await Task.Run(() =>
        {
            try
            {
                var info = Image.Identify(displayPath);
                if (info != null && info.Width > 0 && info.Height > 0)
                {
                    _editorImagePixelWidth = info.Width;
                    _editorImagePixelHeight = info.Height;
                }
            }
            catch { }
        });

        EditorPreviewImage.Source = ImageSource.FromFile(displayPath);
        CropOverlayCanvas.Invalidate();
    }

    private RectF GetRenderedImageRect(float viewW, float viewH)
    {
        if (viewW <= 0 || viewH <= 0 || _editorImagePixelWidth <= 0 || _editorImagePixelHeight <= 0)
            return new RectF(0, 0, viewW, viewH);

        float imgAspect = (float)_editorImagePixelWidth / _editorImagePixelHeight;
        float viewAspect = viewW / viewH;

        float renderW, renderH, offsetX, offsetY;
        if (imgAspect > viewAspect)
        {
            renderW = viewW;
            renderH = viewW / imgAspect;
            offsetX = 0;
            offsetY = (viewH - renderH) / 2f;
        }
        else
        {
            renderH = viewH;
            renderW = viewH * imgAspect;
            offsetX = (viewW - renderW) / 2f;
            offsetY = 0;
        }
        return new RectF(offsetX, offsetY, renderW, renderH);
    }

    private void OnCropCanvasHandlerChanged(object? sender, EventArgs e)
    {
#if ANDROID
        if (CropOverlayCanvas?.Handler?.PlatformView is Android.Views.View nativeView)
        {
            nativeView.SetOnTouchListener(new CropCanvasTouchListener());
        }
#endif
    }

#if ANDROID
    private sealed class CropCanvasTouchListener : Java.Lang.Object, Android.Views.View.IOnTouchListener
    {
        public bool OnTouch(Android.Views.View? v, Android.Views.MotionEvent? e)
        {
            if (v != null && e != null)
            {
                if (e.ActionMasked == Android.Views.MotionEventActions.Down ||
                    e.ActionMasked == Android.Views.MotionEventActions.Move)
                {
                    v.Parent?.RequestDisallowInterceptTouchEvent(true);
                }
            }
            // Retourner false pour laisser MAUI GraphicsView traiter StartInteraction / DragInteraction / EndInteraction
            return false;
        }
    }
#endif

    private void OnCropStartInteraction(object? sender, TouchEventArgs e)
    {
        if (!_isCropMode || e.Touches == null || e.Touches.Length == 0) return;

        var pt = e.Touches[0];
        _lastDragPoint = pt;

        var imgRect = GetRenderedImageRect((float)CropOverlayCanvas.Width, (float)CropOverlayCanvas.Height);
        float l = imgRect.X + (float)_cropLeft * imgRect.Width;
        float t = imgRect.Y + (float)_cropTop * imgRect.Height;
        float r = imgRect.X + (float)_cropRight * imgRect.Width;
        float b = imgRect.Y + (float)_cropBottom * imgRect.Height;

        const float cornerHit = 44f;
        const float edgeHit = 40f;
        const float edgeSlack = 20f;

        if (Distance(pt, new PointF(l, t)) <= cornerHit) _activeDragTarget = CropDragTarget.TopLeft;
        else if (Distance(pt, new PointF(r, t)) <= cornerHit) _activeDragTarget = CropDragTarget.TopRight;
        else if (Distance(pt, new PointF(l, b)) <= cornerHit) _activeDragTarget = CropDragTarget.BottomLeft;
        else if (Distance(pt, new PointF(r, b)) <= cornerHit) _activeDragTarget = CropDragTarget.BottomRight;
        else if (Math.Abs(pt.X - l) <= edgeHit && pt.Y >= (t - edgeSlack) && pt.Y <= (b + edgeSlack)) _activeDragTarget = CropDragTarget.Left;
        else if (Math.Abs(pt.X - r) <= edgeHit && pt.Y >= (t - edgeSlack) && pt.Y <= (b + edgeSlack)) _activeDragTarget = CropDragTarget.Right;
        else if (Math.Abs(pt.Y - t) <= edgeHit && pt.X >= (l - edgeSlack) && pt.X <= (r + edgeSlack)) _activeDragTarget = CropDragTarget.Top;
        else if (Math.Abs(pt.Y - b) <= edgeHit && pt.X >= (l - edgeSlack) && pt.X <= (r + edgeSlack)) _activeDragTarget = CropDragTarget.Bottom;
        else if (pt.X >= l && pt.X <= r && pt.Y >= t && pt.Y <= b) _activeDragTarget = CropDragTarget.Move;
        else _activeDragTarget = CropDragTarget.None;
    }

    private void OnCropDragInteraction(object? sender, TouchEventArgs e)
    {
        if (!_isCropMode || _activeDragTarget == CropDragTarget.None || e.Touches == null || e.Touches.Length == 0)
            return;

        var pt = e.Touches[0];
        var imgRect = GetRenderedImageRect((float)CropOverlayCanvas.Width, (float)CropOverlayCanvas.Height);
        if (imgRect.Width <= 1 || imgRect.Height <= 1) return;

        double dx = (pt.X - _lastDragPoint.X) / imgRect.Width;
        double dy = (pt.Y - _lastDragPoint.Y) / imgRect.Height;
        _lastDragPoint = pt;

        const double minSize = 0.08;

        switch (_activeDragTarget)
        {
            case CropDragTarget.TopLeft:
                _cropLeft = Math.Clamp(_cropLeft + dx, 0, _cropRight - minSize);
                _cropTop = Math.Clamp(_cropTop + dy, 0, _cropBottom - minSize);
                break;
            case CropDragTarget.TopRight:
                _cropRight = Math.Clamp(_cropRight + dx, _cropLeft + minSize, 1);
                _cropTop = Math.Clamp(_cropTop + dy, 0, _cropBottom - minSize);
                break;
            case CropDragTarget.BottomLeft:
                _cropLeft = Math.Clamp(_cropLeft + dx, 0, _cropRight - minSize);
                _cropBottom = Math.Clamp(_cropBottom + dy, _cropTop + minSize, 1);
                break;
            case CropDragTarget.BottomRight:
                _cropRight = Math.Clamp(_cropRight + dx, _cropLeft + minSize, 1);
                _cropBottom = Math.Clamp(_cropBottom + dy, _cropTop + minSize, 1);
                break;
            case CropDragTarget.Left:
                _cropLeft = Math.Clamp(_cropLeft + dx, 0, _cropRight - minSize);
                break;
            case CropDragTarget.Right:
                _cropRight = Math.Clamp(_cropRight + dx, _cropLeft + minSize, 1);
                break;
            case CropDragTarget.Top:
                _cropTop = Math.Clamp(_cropTop + dy, 0, _cropBottom - minSize);
                break;
            case CropDragTarget.Bottom:
                _cropBottom = Math.Clamp(_cropBottom + dy, _cropTop + minSize, 1);
                break;
            case CropDragTarget.Move:
                double w = _cropRight - _cropLeft;
                double h = _cropBottom - _cropTop;
                double nl = Math.Clamp(_cropLeft + dx, 0, 1 - w);
                double nt = Math.Clamp(_cropTop + dy, 0, 1 - h);
                _cropLeft = nl;
                _cropRight = nl + w;
                _cropTop = nt;
                _cropBottom = nt + h;
                break;
        }

        CropOverlayCanvas.Invalidate();
    }

    private void OnCropEndInteraction(object? sender, TouchEventArgs e)
    {
        _activeDragTarget = CropDragTarget.None;
    }

    private static float Distance(PointF a, PointF b)
    {
        float dx = a.X - b.X;
        float dy = a.Y - b.Y;
        return MathF.Sqrt(dx * dx + dy * dy);
    }

    private void OnEditorToolsToggleClicked(object? sender, EventArgs e)
    {
        EditorToolsMenu.IsVisible = !EditorToolsMenu.IsVisible;
    }

    private async void OnEditorToolCropClicked(object? sender, EventArgs e)
    {
        EditorToolsMenu.IsVisible = false;
        _isCropMode = !_isCropMode;
        CropOverlayCanvas.IsVisible = _isCropMode;
        UpdateEditorHeaderAndHint();
        await RefreshEditorPreviewImageAsync();
    }

    private async void OnEditorToolRotateClicked(object? sender, EventArgs e)
    {
        EditorToolsMenu.IsVisible = false;
        ShowScannerLoading();
        try
        {
            _editorRotation = (_editorRotation + 90) % 360;

            // Faire pivoter la zone de recadrage avec l'image (90° sens horaire)
            double oldL = _cropLeft, oldT = _cropTop, oldR = _cropRight, oldB = _cropBottom;
            _cropLeft = 1.0 - oldB;
            _cropTop = oldL;
            _cropRight = 1.0 - oldT;
            _cropBottom = oldR;

            await RefreshEditorPreviewImageAsync();
        }
        finally
        {
            HideScannerLoading();
        }
    }

    private int _modalPageNumberDraft = 1;

    private void OnEditorToolPageNumberClicked(object? sender, EventArgs e)
    {
        EditorToolsMenu.IsVisible = false;
        if (_editingPage == null) return;

        int maxPage = Math.Max(1, _scannedPages.Count);
        _modalPageNumberDraft = Math.Clamp(_editorTargetPageNumber, 1, maxPage);
        UpdatePageNumberModalUI();
        EditorPageNumberModal.IsVisible = true;
    }

    private void UpdatePageNumberModalUI()
    {
        int maxPage = Math.Max(1, _scannedPages.Count);
        PageNumberModalRangeLabel.Text = string.Format(
            LocalizationService.Instance.GetString("ScoreScanner_Preview_Page_Title", "Page {0} / {1}"),
            _modalPageNumberDraft,
            maxPage);
        PageNumberModalValueLabel.Text = _modalPageNumberDraft.ToString();
        PageNumberMinusBtn.IsEnabled = _modalPageNumberDraft > 1;
        PageNumberPlusBtn.IsEnabled = _modalPageNumberDraft < maxPage;
    }

    private void OnPageNumberMinusClicked(object? sender, EventArgs e)
    {
        if (_modalPageNumberDraft > 1)
        {
            _modalPageNumberDraft--;
            UpdatePageNumberModalUI();
        }
    }

    private void OnPageNumberPlusClicked(object? sender, EventArgs e)
    {
        int maxPage = Math.Max(1, _scannedPages.Count);
        if (_modalPageNumberDraft < maxPage)
        {
            _modalPageNumberDraft++;
            UpdatePageNumberModalUI();
        }
    }

    private void OnPageNumberModalCancelClicked(object? sender, EventArgs e)
    {
        EditorPageNumberModal.IsVisible = false;
    }

    private void OnPageNumberModalConfirmClicked(object? sender, EventArgs e)
    {
        _editorTargetPageNumber = Math.Clamp(_modalPageNumberDraft, 1, Math.Max(1, _scannedPages.Count));
        EditorPageNumberModal.IsVisible = false;
        UpdateEditorHeaderAndHint();
    }

    private async void OnEditorToolDeleteClicked(object? sender, EventArgs e)
    {
        EditorToolsMenu.IsVisible = false;
        if (_editingPage == null) return;

        var loc = LocalizationService.Instance;
        bool confirm = await DisplayAlertAsync(
            loc.GetString("Common_Delete", "Supprimer"),
            loc.GetString("ScoreScanner_Delete_Page_Confirm", "Supprimer cette page numérisée ?"),
            loc.GetString("Common_Yes", "Oui"),
            loc.GetString("Common_No", "Non"));

        if (!confirm) return;

        _scannedPages.Remove(_editingPage);
        _editingPage = null;
        ScannerEditorOverlay.IsVisible = false;
        UpdateUI();
    }

    private void OnEditorCancelClicked(object? sender, EventArgs e)
    {
        if (_isNewCaptureMode && _editingPage != null)
        {
            try { if (File.Exists(_editingPage.OriginalImagePath)) File.Delete(_editingPage.OriginalImagePath); } catch { }
        }
        _editingPage = null;
        EditorToolsMenu.IsVisible = false;
        ScannerEditorOverlay.IsVisible = false;
    }

    private async void OnEditorValidateClicked(object? sender, EventArgs e)
    {
        if (_editingPage == null) return;

        var item = _editingPage;
        _editingPage = null;
        EditorToolsMenu.IsVisible = false;
        EditorPageNumberModal.IsVisible = false;
        ShowScannerLoading();

        try
        {
            bool hasCrop = _cropLeft > 0.005 || _cropTop > 0.005 || _cropRight < 0.995 || _cropBottom < 0.995;

        if (hasCrop || _editorRotation != item.Rotation)
        {
            // Cuire la rotation et le recadrage dans CroppedImagePath si recadré, afin que le PDF final soit exact
            string cacheDir = Path.Combine(FileSystem.CacheDirectory, "Scanner");
            if (!Directory.Exists(cacheDir)) Directory.CreateDirectory(cacheDir);
            string croppedOut = Path.Combine(cacheDir, $"crop_{Guid.NewGuid():N}.jpg");

            await Task.Run(() =>
            {
                try
                {
                    using var img = Image.Load(item.OriginalImagePath);
                    if (_editorRotation != 0)
                    {
                        img.Mutate(x => x.Rotate(_editorRotation));
                    }
                    if (hasCrop)
                    {
                        int x = Math.Clamp((int)Math.Round(_cropLeft * img.Width), 0, img.Width - 1);
                        int y = Math.Clamp((int)Math.Round(_cropTop * img.Height), 0, img.Height - 1);
                        int w = Math.Clamp((int)Math.Round((_cropRight - _cropLeft) * img.Width), 1, img.Width - x);
                        int h = Math.Clamp((int)Math.Round((_cropBottom - _cropTop) * img.Height), 1, img.Height - y);
                        img.Mutate(ctx => ctx.Crop(new SixLabors.ImageSharp.Rectangle(x, y, w, h)));
                    }
                    img.SaveAsJpeg(croppedOut);
                }
                catch
                {
                    croppedOut = item.OriginalImagePath;
                }
            });

            if (hasCrop)
            {
                // Si recadré, le recadrage + rotation est désormais cuit dans OriginalImagePath/CroppedImagePath
                item.OriginalImagePath = croppedOut;
                item.CroppedImagePath = croppedOut;
                item.CropLeft = 0.0;
                item.CropTop = 0.0;
                item.CropRight = 1.0;
                item.CropBottom = 1.0;
                item.Rotation = 0;
            }
            else
            {
                item.CroppedImagePath = item.OriginalImagePath;
                item.Rotation = _editorRotation;
            }
        }
        else if (string.IsNullOrEmpty(item.CroppedImagePath))
        {
            item.CroppedImagePath = item.OriginalImagePath;
        }

        int filterIndex = EnhancementFilterPicker.SelectedIndex;
        item.ProcessedImagePath = await ApplyImageEnhancementAsync(item.CroppedImagePath, filterIndex);

        if (_isNewCaptureMode)
        {
            _scannedPages.Add(item);
        }
        else
        {
            int currentIdx = _scannedPages.IndexOf(item);
            int targetIdx = Math.Clamp(_editorTargetPageNumber - 1, 0, Math.Max(0, _scannedPages.Count - 1));
            if (currentIdx >= 0 && currentIdx != targetIdx)
            {
                _scannedPages.RemoveAt(currentIdx);
                _scannedPages.Insert(targetIdx, item);
            }
        }

            UpdateUI();
        }
        finally
        {
            ScannerEditorOverlay.IsVisible = false;
            HideScannerLoading();
        }
    }

    private sealed class CropOverlayDrawable : IDrawable
    {
        private readonly ScoreScannerPage _page;

        public CropOverlayDrawable(ScoreScannerPage page)
        {
            _page = page;
        }

        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            if (!_page._isCropMode) return;

            var imgRect = _page.GetRenderedImageRect(dirtyRect.Width, dirtyRect.Height);
            float l = imgRect.X + (float)_page._cropLeft * imgRect.Width;
            float t = imgRect.Y + (float)_page._cropTop * imgRect.Height;
            float r = imgRect.X + (float)_page._cropRight * imgRect.Width;
            float b = imgRect.Y + (float)_page._cropBottom * imgRect.Height;
            float w = Math.Max(1, r - l);
            float h = Math.Max(1, b - t);

            // Voile sombre autour de la zone sélectionnée
            canvas.FillColor = Microsoft.Maui.Graphics.Color.FromRgba(0, 0, 0, 145);
            canvas.FillRectangle(0, 0, dirtyRect.Width, t);
            canvas.FillRectangle(0, b, dirtyRect.Width, Math.Max(0, dirtyRect.Height - b));
            canvas.FillRectangle(0, t, l, h);
            canvas.FillRectangle(r, t, Math.Max(0, dirtyRect.Width - r), h);

            // Grille des tiers discrète
            canvas.StrokeColor = Microsoft.Maui.Graphics.Color.FromRgba(255, 255, 255, 70);
            canvas.StrokeSize = 1f;
            canvas.DrawLine(l + w / 3f, t, l + w / 3f, b);
            canvas.DrawLine(l + 2f * w / 3f, t, l + 2f * w / 3f, b);
            canvas.DrawLine(l, t + h / 3f, r, t + h / 3f);
            canvas.DrawLine(l, t + 2f * h / 3f, r, t + 2f * h / 3f);

            // Cadre principal
            canvas.StrokeColor = Microsoft.Maui.Graphics.Color.FromArgb("#00B4D8");
            canvas.StrokeSize = 2f;
            canvas.DrawRectangle(l, t, w, h);

            // 4 traits épais aux 4 coins (équerres) + 4 poignées sur les bords
            float cornerLen = MathF.Min(26f, MathF.Min(w, h) * 0.35f);
            canvas.StrokeColor = Colors.White;
            canvas.StrokeSize = 4.5f;

            // Coin Haut-Gauche
            canvas.DrawLine(l, t, l + cornerLen, t);
            canvas.DrawLine(l, t, l, t + cornerLen);
            // Coin Haut-Droit
            canvas.DrawLine(r - cornerLen, t, r, t);
            canvas.DrawLine(r, t, r, t + cornerLen);
            // Coin Bas-Gauche
            canvas.DrawLine(l, b - cornerLen, l, b);
            canvas.DrawLine(l, b, l + cornerLen, b);
            // Coin Bas-Droit
            canvas.DrawLine(r - cornerLen, b, r, b);
            canvas.DrawLine(r, b - cornerLen, r, b);

            // Poignées centrales des 4 bords
            float edgeBar = MathF.Min(22f, MathF.Min(w, h) * 0.25f);
            canvas.StrokeColor = Microsoft.Maui.Graphics.Color.FromArgb("#00E5FF");
            canvas.StrokeSize = 4f;
            canvas.DrawLine(l + w / 2f - edgeBar / 2f, t, l + w / 2f + edgeBar / 2f, t);
            canvas.DrawLine(l + w / 2f - edgeBar / 2f, b, l + w / 2f + edgeBar / 2f, b);
            canvas.DrawLine(l, t + h / 2f - edgeBar / 2f, l, t + h / 2f + edgeBar / 2f);
            canvas.DrawLine(r, t + h / 2f - edgeBar / 2f, r, t + h / 2f + edgeBar / 2f);
        }
    }

    #endregion
}
