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

    private bool _isResettingTabToRoot = false;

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
        // IMPORTANT : Ne JAMAIS appeler PopToRootAsync() dans OnNavigating !
        // Sur Android, le FragmentManager de Shell est en cours de transaction et cela provoque un crash natif.
    }

    protected override void OnNavigated(ShellNavigatedEventArgs args)
    {
        base.OnNavigated(args);

        // En revenant sur l'onglet Outils ou Paramètres depuis un autre onglet, fermer tout sous-menu resté ouvert
        // uniquement APRÈS la fin complète de la transaction FragmentManager Android (jamais synchronement dans OnNavigated).
        if (args.Source == ShellNavigationSource.ShellSectionChanged ||
            args.Source == ShellNavigationSource.ShellItemChanged)
        {
            var currentTab = CurrentItem?.CurrentItem;
            if ((currentTab == TabTools || currentTab == TabSettings) &&
                currentTab?.Navigation?.NavigationStack?.Count > 1)
            {
                ScheduleTabResetToRoot(currentTab);
            }
        }
    }

    private void ScheduleTabResetToRoot(ShellSection targetTab)
    {
        if (_isResettingTabToRoot) return;
        _isResettingTabToRoot = true;

        Dispatcher.Dispatch(async () =>
        {
            try
            {
                // Laisser Android terminer complètement sa transaction FragmentManager de changement d'onglet
                await Task.Delay(80);

                // Vérifier que l'utilisateur est toujours sur cet onglet et qu'un sous-menu est encore ouvert
                if (CurrentItem?.CurrentItem != targetTab) return;

                var nav = targetTab.Navigation;
                if (nav != null && nav.NavigationStack != null && nav.NavigationStack.Count > 1)
                {
                    await nav.PopToRootAsync(animated: false);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[AppShell] Erreur reset tab vers racine : {ex.Message}");
            }
            finally
            {
                _isResettingTabToRoot = false;
            }
        });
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
