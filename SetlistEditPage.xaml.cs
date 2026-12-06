using MusicScoreManager.Models;
using MusicScoreManager.Services;
using System.Collections.ObjectModel;

namespace MusicScoreManager;

public partial class SetlistEditPage : ContentPage
{
    private readonly DatabaseService _databaseService;
    private readonly SettingsService _settingsService;
    private Setlist _setlist;
    private ObservableCollection<OrderedScore> _orderedScores = new();
    private bool _isLoaded = false;
    private bool _isLocked = false;

    private List<PedalProfileOption> _pedalProfileOptions = new();
    private bool _isOpeningScore = false;
    private readonly PdfService _pdfService = new();

    private class PedalProfileOption
    {
        public string? Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }

    public SetlistEditPage(Setlist setlist, DatabaseService databaseService)
    {
        InitializeComponent();
        _setlist = setlist;
        _databaseService = databaseService;
        _settingsService = new SettingsService();

        BindingContext = _setlist;
        SetupUI();
    }

    private void SetupUI()
    {
        NameEntry.Text = _setlist.Name;
        if (_setlist.ConcertDate.HasValue)
            ConcertDatePicker.Date = _setlist.ConcertDate.Value;
        if (_setlist.ConcertTime.HasValue)
            ConcertTimePicker.Time = _setlist.ConcertTime.Value;

        ContinuousSwitch.IsToggled = _setlist.IsContinuousReading;
        _isLocked = _setlist.IsLocked;
        PopulatePedalProfiles();
        PopulateDisplayModes();
        UpdateLockUI(false); // Initial load, don't show alert
        PopulateStatusChips();
        AdvancedOptionsChevron.Text = AdvancedOptionsLayout.IsVisible ? "▲" : "▼";
    }

    private void OnToggleAdvancedOptionsClicked(object? sender, EventArgs e)
    {
        AdvancedOptionsLayout.IsVisible = !AdvancedOptionsLayout.IsVisible;
        AdvancedOptionsChevron.Text = AdvancedOptionsLayout.IsVisible ? "▲" : "▼";
    }

    private void PopulatePedalProfiles()
    {
        var pedalService = PedalMidiService.Instance;
        pedalService.InitializeProfiles();

        var defaultProfile = pedalService.DefaultProfile;
        string defaultProfileName = defaultProfile?.Name ?? "Standard";

        string defaultLabel = string.Format(
            Services.LocalizationService.Instance.GetString("Setlist_Pedal_Profile_Default", "Par défaut (Paramètres : {0})"),
            defaultProfileName);

        _pedalProfileOptions.Clear();
        _pedalProfileOptions.Add(new PedalProfileOption
        {
            Id = null,
            Title = defaultLabel,
            Description = string.Format(
                Services.LocalizationService.Instance.GetString("Setlist_Pedal_Profile_Note_Default", "💡 Utilise le profil actif par défaut configuré dans les paramètres généraux ({0})."),
                defaultProfileName)
        });

        foreach (var profile in pedalService.Profiles)
        {
            _pedalProfileOptions.Add(new PedalProfileOption
            {
                Id = profile.Id,
                Title = profile.Name,
                Description = Services.LocalizationService.Instance.GetString("Setlist_Pedal_Profile_Note_Custom", "💡 Ce profil spécifique remplacera le profil par défaut lors de la lecture des partitions de cette setlist.")
            });
        }

        PedalProfilePicker.ItemsSource = _pedalProfileOptions.Select(o => o.Title).ToList();

        int selectedIndex = 0;
        if (!string.IsNullOrEmpty(_setlist.PedalProfileId))
        {
            int idx = _pedalProfileOptions.FindIndex(o => o.Id == _setlist.PedalProfileId);
            if (idx >= 0)
            {
                selectedIndex = idx;
            }
        }

        PedalProfilePicker.SelectedIndex = selectedIndex;
        UpdatePedalProfileNote();
    }

    private void OnPedalProfilePickerChanged(object? sender, EventArgs e)
    {
        UpdatePedalProfileNote();
    }

    private void UpdatePedalProfileNote()
    {
        int selectedIndex = PedalProfilePicker.SelectedIndex;
        if (selectedIndex >= 0 && selectedIndex < _pedalProfileOptions.Count)
        {
            PedalProfileNoteLabel.Text = _pedalProfileOptions[selectedIndex].Description;
            PedalProfileNoteLabel.IsVisible = !string.IsNullOrEmpty(PedalProfileNoteLabel.Text);
        }
        else
        {
            PedalProfileNoteLabel.IsVisible = false;
        }
    }

    private void ApplySelectedPedalProfile()
    {
        int selectedIndex = PedalProfilePicker.SelectedIndex;
        if (selectedIndex >= 0 && selectedIndex < _pedalProfileOptions.Count)
        {
            _setlist.PedalProfileId = _pedalProfileOptions[selectedIndex].Id;
        }
    }

    private void PopulateDisplayModes()
    {
        var defaultMode = _settingsService.ScoreDisplayMode;
        string defaultModeName = ScoreDisplayModeHelper.GetDisplayName(defaultMode);
        string defaultLabel = string.Format(
            LocalizationService.Instance.GetString("Setlist_Display_Mode_Default", "Par défaut (Paramètres : {0})"),
            defaultModeName);

        var items = new List<string> { defaultLabel };
        foreach (var mode in ScoreDisplayModeHelper.AllModes)
        {
            items.Add(ScoreDisplayModeHelper.GetDisplayName(mode));
        }
        DisplayModePicker.ItemsSource = items;

        int selectedIndex = 0;
        if (!string.IsNullOrWhiteSpace(_setlist.DisplayMode) &&
            Enum.TryParse<ScoreDisplayMode>(_setlist.DisplayMode, true, out var parsedMode))
        {
            int idx = Array.IndexOf(ScoreDisplayModeHelper.AllModes, parsedMode);
            if (idx >= 0) selectedIndex = idx + 1;
        }
        DisplayModePicker.SelectedIndex = selectedIndex;
    }

    private void ApplySelectedDisplayMode()
    {
        int idx = DisplayModePicker.SelectedIndex;
        if (idx <= 0)
        {
            _setlist.DisplayMode = null;
        }
        else if (idx - 1 < ScoreDisplayModeHelper.AllModes.Length)
        {
            _setlist.DisplayMode = ScoreDisplayModeHelper.AllModes[idx - 1].ToString();
        }
    }

    private void OnLockTapped(object sender, EventArgs e)
    {
        _isLocked = !_isLocked;
        UpdateLockUI(true);
    }

    private async void UpdateLockUI(bool showAlert)
    {
        // Mise à jour de l'icône et du bouton de verrouillage
        LockBorder.BackgroundColor = _isLocked ? Color.FromArgb("#DC3545") : Color.FromArgb("#28A745");
        LockIconLabel.Text = _isLocked 
            ? Services.LocalizationService.Instance.GetString("Setlist_Edit_Locked", "VERROUILLÉ 🔒") 
            : Services.LocalizationService.Instance.GetString("Setlist_Edit_Unlocked", "DÉVERROUILLÉ 🔓");

        // Désactivation des contrôles d'édition
        NameEntry.IsEnabled = !_isLocked;
        ConcertDatePicker.IsEnabled = !_isLocked;
        ConcertTimePicker.IsEnabled = !_isLocked;
        StatusStack.IsEnabled = !_isLocked;
        StatusStack.Opacity = _isLocked ? 0.5 : 1.0;
        ContinuousSwitch.IsEnabled = !_isLocked;
        PedalProfilePicker.IsEnabled = !_isLocked;
        DisplayModePicker.IsEnabled = !_isLocked;
        AddScoreButton.IsVisible = !_isLocked;
        DeleteSetlistButton.IsVisible = !_isLocked;

        // Désactivation du réordonnancement
        ScoresCollectionView.CanReorderItems = !_isLocked;

        // Mise à jour des partitions dans la liste
        foreach (var os in _orderedScores)
        {
            os.IsLocked = _isLocked;
        }

        if (_isLocked && showAlert)
        {
            var loc = LocalizationService.Instance;
            await DisplayAlertAsync(loc.GetString("Alert_Setlist_Locked_Title"), loc.GetString("Alert_Setlist_Locked_Msg"), "OK");
        }
    }

    private void PopulateStatusChips()
    {
        StatusStack.Children.Clear();
        foreach (SetlistStatus status in Enum.GetValues(typeof(SetlistStatus)))
        {
            var chip = CreateStatusChip(status);
            StatusStack.Children.Add(chip);
        }
    }

    private View CreateStatusChip(SetlistStatus status)
    {
        bool isSelected = _setlist.Status == status;
        string colorHex = status switch
        {
            SetlistStatus.Upcoming => "#007ACC",
            SetlistStatus.Active => "#28A745",
            SetlistStatus.Done => "#6C757D",
            _ => "#333333"
        };

        var border = new Border
        {
            BackgroundColor = isSelected ? Color.FromArgb(colorHex) : Color.FromArgb("#1E1E1E"),
            Stroke = Color.FromArgb(colorHex),
            StrokeThickness = 1,
            Padding = new Thickness(10, 4),
            StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = 12 }
        };

        var loc = Services.LocalizationService.Instance;
        string statusLabel = status switch
        {
            SetlistStatus.Upcoming => loc.GetString("Setlist_Status_Upcoming", "À venir"),
            SetlistStatus.Active => loc.GetString("Setlist_Status_Active", "En cours"),
            SetlistStatus.Done => loc.GetString("Setlist_Status_Done", "Terminée"),
            _ => status.ToString()
        };

        border.Content = new Label
        {
            Text = statusLabel,
            TextColor = isSelected ? Colors.White : Color.FromArgb(colorHex),
            FontSize = 11,
            FontAttributes = FontAttributes.Bold,
            VerticalOptions = LayoutOptions.Center,
            HorizontalOptions = LayoutOptions.Center
        };

        var tapGesture = new TapGestureRecognizer();
        tapGesture.Tapped += (s, e) =>
        {
            _setlist.Status = status;
            PopulateStatusChips();
        };
        border.GestureRecognizers.Add(tapGesture);

        return border;
    }

    private async void OnScoreRowTapped(object sender, TappedEventArgs e)
    {
        if (_isOpeningScore) return;

        if (e.Parameter is OrderedScore orderedScore)
        {
            if (orderedScore.Score.IsFileMissing)
            {
                var loc = LocalizationService.Instance;
                await DisplayAlertAsync(loc.GetString("Score_Edit_MissingFile_Title"), loc.GetString("Score_Edit_Missing_Msg"), "OK");
                return;
            }

            _isOpeningScore = true;
            try
            {
                double topY = -1;
                if (ScoreLoadingOverlay != null && ScoreLoadingBorder != null)
                {
                    if (this.Height > 150)
                    {
                        topY = Math.Max(0, (this.Height - 120.0) / 2.0);
                        ScoreLoadingBorder.VerticalOptions = LayoutOptions.Start;
                        ScoreLoadingBorder.Margin = new Thickness(0, topY, 0, 0);
                    }
                    else
                    {
                        ScoreLoadingBorder.VerticalOptions = LayoutOptions.Center;
                        ScoreLoadingBorder.Margin = new Thickness(0);
                    }

                    ScoreLoadingOverlay.Opacity = 1;
                    ScoreLoadingOverlay.IsVisible = true;
                }
                await Task.Delay(16);

                var allScores = _orderedScores.Select(os => os.Score).ToList();
                int index = _orderedScores.IndexOf(orderedScore);
                
                ApplySelectedPedalProfile();

                // 🚀 Optimisation ouverture ultra-rapide : précharger la partition choisie
                if (orderedScore.Score.Type == ScoreType.PDF && PdfService.IsNativePdfSupported && !string.IsNullOrEmpty(orderedScore.Score.FilePath))
                {
                    string fullPath = _settingsService.GetAbsolutePath(orderedScore.Score.FilePath);
                    _ = _pdfService.PreloadFirstPageAsync(fullPath, orderedScore.Score.Rotation, orderedScore.Score.PageCount);
                }

                await Navigation.PushAsync(new ViewerPage(
                    orderedScore.Score, 
                    allScores, 
                    index, 
                    ContinuousSwitch.IsToggled,
                    _setlist,
                    initialLoadingTopY: topY,
                    isSetlistOpening: false), false);
            }
            catch (Exception ex)
            {
                if (ScoreLoadingOverlay != null) ScoreLoadingOverlay.IsVisible = false;
                System.Diagnostics.Debug.WriteLine($"[SetlistEditPage] Erreur ouverture partition: {ex.Message}");
            }
            finally
            {
                _isOpeningScore = false;
            }
        }
    }

    private bool? _lastAppliedOrientationWasLandscape = null;

    protected override void OnSizeAllocated(double width, double height)
    {
        base.OnSizeAllocated(width, height);
        if (width <= 0 || height <= 0) return;

        bool isLandscape = width > height && width >= 500;
        ApplyOrientationLayout(isLandscape, width, height);
    }

    private void ApplyOrientationLayout(bool isLandscape, double totalWidth, double totalHeight)
    {
        if (ContentGrid == null || DetailsScrollView == null || ScoresContainerGrid == null) return;

        if (_lastAppliedOrientationWasLandscape == isLandscape && !isLandscape)
        {
            AdjustPortraitMaxHeight(totalHeight);
            return;
        }

        _lastAppliedOrientationWasLandscape = isLandscape;

        if (isLandscape)
        {
            // Mode Paysage : 2 Colonnes côte à côte
            // Colonne 0 (Gauche) : Formulaire Détails Setlist défilable
            // Colonne 1 (Droite) : Liste des Partitions prenant toute la hauteur de l'écran
            double formWidth = Math.Clamp(totalWidth * 0.42, 320, 440);

            ContentGrid.RowDefinitions.Clear();
            ContentGrid.RowDefinitions.Add(new RowDefinition(GridLength.Star));

            ContentGrid.ColumnDefinitions.Clear();
            ContentGrid.ColumnDefinitions.Add(new ColumnDefinition(new GridLength(formWidth, GridUnitType.Absolute)));
            ContentGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            ContentGrid.ColumnSpacing = 16;
            ContentGrid.RowSpacing = 0;

            Grid.SetRow(DetailsScrollView, 0);
            Grid.SetColumn(DetailsScrollView, 0);

            Grid.SetRow(ScoresContainerGrid, 0);
            Grid.SetColumn(ScoresContainerGrid, 1);

            DetailsScrollView.MaximumHeightRequest = double.PositiveInfinity;
            DetailsScrollView.Margin = new Thickness(0);
            ScoresContainerGrid.Margin = new Thickness(0);
        }
        else
        {
            // Mode Portrait : 2 Lignes empilées verticalement
            // Ligne 0 (Haut) : Formulaire Détails Setlist
            // Ligne 1 (Bas) : Liste des Partitions
            ContentGrid.RowDefinitions.Clear();
            ContentGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            ContentGrid.RowDefinitions.Add(new RowDefinition(GridLength.Star));

            ContentGrid.ColumnDefinitions.Clear();
            ContentGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            ContentGrid.ColumnSpacing = 0;
            ContentGrid.RowSpacing = DeviceInfo.Idiom == DeviceIdiom.Phone ? 8 : 12;

            Grid.SetRow(DetailsScrollView, 0);
            Grid.SetColumn(DetailsScrollView, 0);

            Grid.SetRow(ScoresContainerGrid, 1);
            Grid.SetColumn(ScoresContainerGrid, 0);

            AdjustPortraitMaxHeight(totalHeight);
            ScoresContainerGrid.Margin = new Thickness(0);
        }
    }

    private void AdjustPortraitMaxHeight(double totalHeight)
    {
        if (DetailsScrollView == null) return;
        // En portrait, s'assurer que le formulaire ne bloque jamais la liste des partitions
        if (totalHeight > 300)
        {
            DetailsScrollView.MaximumHeightRequest = totalHeight * 0.45;
        }
        else
        {
            DetailsScrollView.MaximumHeightRequest = double.PositiveInfinity;
        }
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        Shell.SetTabBarIsVisible(this, true);
        ScoreLoadingOverlay.IsVisible = false;
        ScoreLoadingBorder.VerticalOptions = LayoutOptions.Center;
        ScoreLoadingBorder.Margin = new Thickness(0);
        _isOpeningScore = false;

        if (!_isLoaded)
        {
            await LoadScoresAsync();
            _isLoaded = true;
        }
    }

    private async Task LoadScoresAsync()
    {
        var scores = await _databaseService.GetScoresForSetlistAsync(_setlist.Id);
        _orderedScores = new ObservableCollection<OrderedScore>(
            scores.Select((s, index) => new OrderedScore { Score = s, DisplayOrder = index + 1, IsLocked = _isLocked }));
        ScoresCollectionView.ItemsSource = _orderedScores;
        
        // Vérification ultra-rapide des partitions
        PrepareSetlistStatus(scores);
    }

    private void PrepareSetlistStatus(List<Score> scores)
    {
        try
        {
            MainThread.BeginInvokeOnMainThread(() => {
                CacheStatusIcon.Text = "⚡";
                CacheStatusText.Text = Services.LocalizationService.Instance.GetString("Common_Ready", "Prêt");
            });
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Setlist status error: {ex.Message}");
        }
    }

    private void UpdateOrderNumbers()
    {
        for (int i = 0; i < _orderedScores.Count; i++)
        {
            _orderedScores[i].DisplayOrder = i + 1;
        }
        PrepareSetlistStatus(_orderedScores.Select(os => os.Score).ToList());
    }

    private void OnReorderCompleted(object sender, EventArgs e)
    {
        UpdateOrderNumbers();
    }

    private async void OnAddScoreClicked(object sender, EventArgs e)
    {
        var selectionPage = new ScoreSelectionPage(_databaseService);
        await Navigation.PushModalAsync(selectionPage);
        
        var selectedScores = await selectionPage.SelectionTask.Task;
        bool added = false;
        foreach (var score in selectedScores)
        {
            _orderedScores.Add(new OrderedScore { Score = score, DisplayOrder = _orderedScores.Count + 1, IsLocked = _isLocked });
            added = true;
        }

        if (added)
        {
            PrepareSetlistStatus(_orderedScores.Select(os => os.Score).ToList());
        }
    }

    private void OnDuplicateScoreClicked(object sender, EventArgs e)
    {
        if (sender is Button button && button.CommandParameter is OrderedScore orderedScore)
        {
            int index = _orderedScores.IndexOf(orderedScore);
            var duplicate = new OrderedScore
            {
                Score = orderedScore.Score,
                DisplayOrder = index + 2,
                IsLocked = _isLocked
            };
            _orderedScores.Insert(index + 1, duplicate);
            UpdateOrderNumbers();
            PrepareSetlistStatus(_orderedScores.Select(os => os.Score).ToList());
        }
    }

    private void OnRemoveScoreClicked(object sender, EventArgs e)
    {
        if (sender is Button button && button.CommandParameter is OrderedScore orderedScore)
        {
            _orderedScores.Remove(orderedScore);
            UpdateOrderNumbers();
            PrepareSetlistStatus(_orderedScores.Select(os => os.Score).ToList());
        }
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NameEntry.Text))
        {
            var loc = LocalizationService.Instance;
            await DisplayAlertAsync(loc.GetString("Common_Error"), loc.GetString("Alert_Title_Required"), "OK");
            return;
        }

        _setlist.Name = NameEntry.Text.Trim();
        _setlist.ConcertDate = ConcertDatePicker.Date;
        _setlist.ConcertTime = ConcertTimePicker.Time;
        _setlist.IsContinuousReading = ContinuousSwitch.IsToggled;
        _setlist.IsLocked = _isLocked;
        ApplySelectedPedalProfile();
        ApplySelectedDisplayMode();

        await _databaseService.SaveSetlistAsync(_setlist);
        await _databaseService.UpdateSetlistScoresAsync(_setlist.Id, _orderedScores.Select(os => os.Score.Id).ToList());

        await Navigation.PopAsync();
    }

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    private async void OnDeleteSetlistClicked(object sender, EventArgs e)
    {
        var loc = LocalizationService.Instance;
        bool answer = await DisplayAlertAsync(loc.GetString("Alert_Delete_Title"), string.Format(loc.GetString("Alert_Delete_Setlist_Msg"), _setlist.Name), loc.GetString("Common_Yes"), loc.GetString("Common_No"));
        if (answer)
        {
            await _databaseService.DeleteSetlistAsync(_setlist);
            await Navigation.PopAsync();
        }
    }
}

public class OrderedScore : System.ComponentModel.INotifyPropertyChanged
{
    private int _displayOrder;
    private bool _isLocked;
    public Score Score { get; set; } = null!;
    public int DisplayOrder 
    { 
        get => _displayOrder; 
        set { _displayOrder = value; OnPropertyChanged(); } 
    }
    public bool IsLocked
    {
        get => _isLocked;
        set { _isLocked = value; OnPropertyChanged(); OnPropertyChanged(nameof(IsNotLocked)); }
    }
    public bool IsNotLocked => !IsLocked;

    public event System.ComponentModel.PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([System.Runtime.CompilerServices.CallerMemberName] string? propertyName = null)
        => PropertyChanged?.Invoke(this, new System.ComponentModel.PropertyChangedEventArgs(propertyName));
}
