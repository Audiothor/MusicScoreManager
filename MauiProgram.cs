using Microsoft.Extensions.Logging;
using CommunityToolkit.Maui;
using MusicScoreManager.Services;

#pragma warning disable CA1416

namespace MusicScoreManager;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.UseMauiCommunityToolkit()
			.UseMauiCommunityToolkitMediaElement(false)
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

		builder.Services.AddSingleton<SettingsService>();
		builder.Services.AddSingleton<DatabaseService>();
		builder.Services.AddSingleton<PdfService>();
		builder.Services.AddSingleton<ImportService>();
		builder.Services.AddSingleton<ExportImportService>();
		builder.Services.AddSingleton<IWifiDirectTransferService, WifiDirectTransferService>();
		builder.Services.AddSingleton<ScoresPage>();
		builder.Services.AddSingleton<SetlistsPage>();
		builder.Services.AddSingleton<TagsPage>();
		builder.Services.AddSingleton<ToolsPage>();
		builder.Services.AddSingleton<SettingsPage>();
		builder.Services.AddTransient<WifiTransferPage>();
		builder.Services.AddTransient<QuitPage>();
		builder.Services.AddTransient<AboutPage>();
		builder.Services.AddTransient<SettingsScoresPage>();
		builder.Services.AddTransient<SettingsSetlistsPage>();
		builder.Services.AddTransient<SetlistEditPage>();
		builder.Services.AddTransient<ScoreSelectionPage>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		// Configuration WebView pour Android (autoriser l'accès aux fichiers locaux pour PDF.js, accélération matérielle et zoom)
		Microsoft.Maui.Handlers.WebViewHandler.Mapper.AppendToMapping("AllowFileAccess", (handler, view) =>
		{
#if ANDROID
			handler.PlatformView.SetBackgroundColor(Android.Graphics.Color.Black);
			handler.PlatformView.Settings.AllowFileAccess = true;
			handler.PlatformView.Settings.AllowFileAccessFromFileURLs = true;
			handler.PlatformView.Settings.AllowUniversalAccessFromFileURLs = true;
			handler.PlatformView.Settings.BuiltInZoomControls = false;
			handler.PlatformView.Settings.DisplayZoomControls = false;
			handler.PlatformView.Settings.SetSupportZoom(false);
			handler.PlatformView.Settings.DomStorageEnabled = true;
			handler.PlatformView.Settings.DatabaseEnabled = true;
			handler.PlatformView.Settings.CacheMode = Android.Webkit.CacheModes.Default;
			handler.PlatformView.SetLayerType(Android.Views.LayerType.Hardware, null);
#endif
		});

		// Configuration SearchBar pour Android (forcer la loupe et l'icône de fermeture en blanc sur fond sombre)
		Microsoft.Maui.Handlers.SearchBarHandler.Mapper.AppendToMapping("CustomSearchIconColor", (handler, view) =>
		{
#if ANDROID
			var searchView = handler.PlatformView;
			if (searchView != null)
			{
				void TintImageViews(Android.Views.View? v)
				{
					if (v == null) return;
					if (v is Android.Widget.ImageView img)
					{
						img.SetColorFilter(Android.Graphics.Color.White, Android.Graphics.PorterDuff.Mode.SrcIn);
					}
					else if (v is Android.Views.ViewGroup group)
					{
						for (int i = 0; i < group.ChildCount; i++)
						{
							TintImageViews(group.GetChildAt(i));
						}
					}
				}
				
				// Apply tint initially
				TintImageViews(searchView);

				// Re-apply tint when layout is fully populated, just in case
				searchView.LayoutChange += (sender, args) =>
				{
					TintImageViews(searchView);
				};
			}
#endif
		});

		// Configuration CollectionView pour Android (fluidité maximale du défilement avec 400+ partitions)
#if ANDROID
		Microsoft.Maui.Controls.Handlers.Items.CollectionViewHandler.Mapper.AppendToMapping("OptimizedRecyclerView", (handler, view) =>
		{
			if (handler.PlatformView is AndroidX.RecyclerView.Widget.RecyclerView rv)
			{
				rv.SetItemViewCacheSize(25);
			}
		});
#endif

		return builder.Build();
	}
}
