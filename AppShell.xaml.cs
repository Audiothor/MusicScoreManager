namespace MusicScoreManager;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        UpdateTabTitles();
        UpdateQuitTabVisibility();
        Services.LocalizationService.Instance.LanguageChanged += OnLanguageChanged;
    }

    public void UpdateQuitTabVisibility()
    {
        bool showQuit = Preferences.Default.Get("ShowQuitMenu", true);
        if (TabQuit != null)
        {
            TabQuit.IsVisible = showQuit;
            if (!showQuit && MainTabBar.Items.Contains(TabQuit))
            {
                MainTabBar.Items.Remove(TabQuit);
            }
            else if (showQuit && !MainTabBar.Items.Contains(TabQuit))
            {
                MainTabBar.Items.Add(TabQuit);
            }
        }
    }

    private void OnLanguageChanged(object? sender, EventArgs e)
    {
        MainThread.BeginInvokeOnMainThread(UpdateTabTitles);
    }

    private void UpdateTabTitles()
    {
        var loc = Services.LocalizationService.Instance;
        if (TabScores != null) TabScores.Title = loc.GetString("Nav_Scores", "Partitions");
        if (TabSetlists != null) TabSetlists.Title = loc.GetString("Nav_Setlists", "Setlists");
        if (TabTools != null) TabTools.Title = loc.GetString("Nav_Tools", "Outils");
        if (TabSettings != null) TabSettings.Title = loc.GetString("Nav_Settings", "Paramètres");
        if (TabQuit != null) TabQuit.Title = loc.GetString("Nav_Quit", "Quitter");
    }

    protected override void OnNavigating(ShellNavigatingEventArgs args)
    {
        base.OnNavigating(args);

        string target = args.Target?.Location?.OriginalString ?? string.Empty;
        if (target.Contains("QuitPage", StringComparison.OrdinalIgnoreCase))
        {
            args.Cancel();
            _ = HandleQuitAsync();
            return;
        }

        // Si l'utilisateur clique sur Outils ou Paramètres alors qu'un sous-menu est ouvert, revenir à la racine
        if ((target.Contains("ToolsPage", StringComparison.OrdinalIgnoreCase) && CurrentItem?.CurrentItem == TabTools) ||
            (target.Contains("SettingsPage", StringComparison.OrdinalIgnoreCase) && CurrentItem?.CurrentItem == TabSettings))
        {
            _ = ResetCurrentToolsOrSettingsToRootAsync();
        }
    }

    protected override void OnNavigated(ShellNavigatedEventArgs args)
    {
        base.OnNavigated(args);

        // En revenant sur l'onglet Outils ou Paramètres depuis un autre onglet, fermer tout sous-menu resté ouvert
        if (args.Source == ShellNavigationSource.ShellSectionChanged ||
            args.Source == ShellNavigationSource.ShellItemChanged)
        {
            if (CurrentItem?.CurrentItem == TabTools || CurrentItem?.CurrentItem == TabSettings)
            {
                _ = ResetCurrentToolsOrSettingsToRootAsync();
            }
        }
    }

    private async Task ResetCurrentToolsOrSettingsToRootAsync()
    {
        try
        {
            var currentTab = CurrentItem?.CurrentItem;
            if (currentTab != TabTools && currentTab != TabSettings) return;

            var nav = currentTab?.Navigation;
            if (nav != null && nav.NavigationStack.Count > 1)
            {
                await MainThread.InvokeOnMainThreadAsync(async () =>
                {
                    if (nav.NavigationStack.Count > 1)
                    {
                        await nav.PopToRootAsync(animated: false);
                    }
                });
            }
        }
        catch { }
    }

    private async Task HandleQuitAsync()
    {
        bool confirm = Preferences.Default.Get("ConfirmBeforeQuit", false);
        if (confirm)
        {
            var loc = Services.LocalizationService.Instance;
            bool proceed = await DisplayAlertAsync(
                loc.GetString("Settings_Confirm_Quit_Title", "Quitter l'application"),
                loc.GetString("Settings_Confirm_Quit_Prompt", "Voulez-vous vraiment quitter l'application ?"),
                loc.GetString("Common_Yes", "Oui"),
                loc.GetString("Common_No", "Non"));

            if (!proceed) return;
        }

#if ANDROID
        Android.OS.Process.KillProcess(Android.OS.Process.MyPid());
#else
        Application.Current?.Quit();
#endif
    }
}
