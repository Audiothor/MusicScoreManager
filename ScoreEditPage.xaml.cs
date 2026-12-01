using MusicScoreManager.Models;
using MusicScoreManager.Services;

namespace MusicScoreManager;

public partial class ScoreEditPage : ContentPage
{
    private readonly Score _score;
    private readonly DatabaseService _databaseService;
    private readonly SettingsService _settingsService;
    private List<int> _selectedTagIds = new List<int>();
    private List<Tag> _allTags = new List<Tag>();
    private readonly List<MusicalKey> _musicalKeyValues = new();
    private int _currentRating = 0;
    private ScoreAudioFile? _playingPreviewAudio;
    private bool _isPreviewEventSubscribed = false;

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        StopAudioPreview();
        if (_isPreviewEventSubscribed)
        {
            AudioRecorderService.Instance.PreviewPlaybackEnded -= OnScoreEditPreviewEnded;
            _isPreviewEventSubscribed = false;
        }
    }

    private void OnScoreEditPreviewEnded(object? sender, EventArgs e)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            _playingPreviewAudio = null;
            RefreshAudioFilesUI();
        });
    }

    private void StopAudioPreview()
    {
        _playingPreviewAudio = null;
        AudioRecorderService.Instance.StopPreview();
    }

    public ScoreEditPage(Score score, DatabaseService databaseService)
    {
        InitializeComponent();
        _score = score;
        _databaseService = databaseService;
        _settingsService = new SettingsService();

        // 1. Titre, Compositeur & Chemin
        TitleEntry.Text = _score.Title;
        ComposerEntry.Text = _score.Composer;
        PathEntry.Text = _score.FilePath;
        UpdateFilePathLabel(_score.FilePath);

        PathEntry.TextChanged += (s, e) =>
        {
            UpdateFilePathLabel(e.NewTextValue);
            UpdateExternalIndicators();
        };
        
        // 2. Tempo
        int bpm = _score.BPM > 0 ? _score.BPM : 120;
        BpmEntry.Text = bpm.ToString();
        BpmStepper.Value = Math.Clamp(bpm, 40, 250);

        BpmStepper.ValueChanged += (s, e) => BpmEntry.Text = ((int)e.NewValue).ToString();
        BpmEntry.TextChanged += (s, e) => { 
            if (int.TryParse(e.NewTextValue, out int val)) {
                if (val >= 40 && val <= 250) BpmStepper.Value = val; 
            }
        };

        // 3. Tonalité (Picker Enum avec notations Do-Ré-Mi et A-B-C)
        PopulateMusicalKeyPicker();

        // 4. Évaluation (Étoiles)
        _currentRating = Math.Clamp(_score.Rating, 0, 5);
        UpdateRatingStarsUI();

        // 5. Métronome
        MetronomeSwitch.IsToggled = _score.ShowMetronome;
        MetronomeSoundSwitch.IsToggled = _score.HasMetronomeSound;
        int volPercent = (int)Math.Round(_score.MetronomeVolume * 100);
        MetronomeVolumeSlider.Value = Math.Clamp(volPercent, 0, 100);
        MetronomeVolumeLabel.Text = $"{(int)MetronomeVolumeSlider.Value}%";
        MetronomeVolumeLayout.Opacity = _score.HasMetronomeSound ? 1.0 : 0.4;
        MetronomeVolumeSlider.IsEnabled = _score.HasMetronomeSound;

        MetronomeSoundSwitch.Toggled += (s, e) =>
        {
            MetronomeVolumeLayout.Opacity = e.Value ? 1.0 : 0.4;
            MetronomeVolumeSlider.IsEnabled = e.Value;
        };

        MetronomeVolumeSlider.ValueChanged += (s, e) =>
        {
            MetronomeVolumeLabel.Text = $"{(int)e.NewValue}%";
        };

        // 6. Audio
        AudioPlayerSwitch.IsToggled = _score.ShowAudioPlayer;
        PreCountEntry.Text = _score.PreCountMeasures.ToString();
        PreCountStepper.Value = Math.Clamp(_score.PreCountMeasures, 0, 8);
        PreCountStepper.ValueChanged += (s, e) => PreCountEntry.Text = ((int)e.NewValue).ToString();
        PreCountEntry.TextChanged += (s, e) => { if (int.TryParse(e.NewTextValue, out int val)) PreCountStepper.Value = val; };

        // 7. Annotations
        AnnotationsSwitch.IsToggled = _score.ShowAnnotations;
        ShowPageNumberSwitch.IsToggled = _score.ShowPageNumber;
        ShowToolsButtonSwitch.IsToggled = _score.ShowToolsButton;

        // 8. Tags
        if (_score.AppliedTags != null)
        {
            _selectedTagIds = _score.AppliedTags.Select(t => t.Id).ToList();
        }

        UpdateExternalIndicators();
        LoadFileMetadata();
        MissingFileWarningBorder.IsVisible = _score.IsFileMissing;
        ModifyAssemblyBorder.IsVisible = (_score.Type == ScoreType.PDF && !_score.IsFileMissing);
        LoadDataAsync();
    }

    private void PopulateMusicalKeyPicker()
    {
        KeyPicker.Items.Clear();
        _musicalKeyValues.Clear();

        foreach (MusicalKey key in Enum.GetValues(typeof(MusicalKey)))
        {
            _musicalKeyValues.Add(key);
            KeyPicker.Items.Add(key.ToDisplayName());
        }

        int selectedIndex = _musicalKeyValues.IndexOf(_score.Key);
        KeyPicker.SelectedIndex = selectedIndex >= 0 ? selectedIndex : 0;
    }

    private void OnStarClicked(object? sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is string param && int.TryParse(param, out int rating))
        {
            _currentRating = rating;
            UpdateRatingStarsUI();
        }
    }

    private void OnClearRatingClicked(object? sender, EventArgs e)
    {
        _currentRating = 0;
        UpdateRatingStarsUI();
    }

    private void UpdateRatingStarsUI()
    {
        var buttons = new[] { Star1Btn, Star2Btn, Star3Btn, Star4Btn, Star5Btn };
        for (int i = 0; i < buttons.Length; i++)
        {
            if (i < _currentRating)
            {
                buttons[i].TextColor = Color.FromArgb("#FFD700"); // Or brillant
            }
            else
            {
                buttons[i].TextColor = Color.FromArgb("#444444"); // Éteint
            }
        }

        if (_currentRating == 0)
        {
            RatingTextLabel.Text = LocalizationService.Instance.GetString("Score_Edit_Rating_None", "Non notée");
            RatingTextLabel.TextColor = Color.FromArgb("#888888");
        }
        else
        {
            RatingTextLabel.Text = $"{_currentRating} / 5";
            RatingTextLabel.TextColor = Color.FromArgb("#FFD700");
        }
    }

    private void OnToggleMetronomeAccordionTapped(object? sender, EventArgs e)
    {
        bool isCurrentlyVisible = MetronomeAccordionBody.IsVisible;
        MetronomeAccordionBody.IsVisible = !isCurrentlyVisible;
        MetronomeAccordionArrow.Text = !isCurrentlyVisible ? "▼" : "▶";
    }

    private void OnToggleAudioAccordionTapped(object? sender, EventArgs e)
    {
        bool isCurrentlyVisible = AudioAccordionBody.IsVisible;
        AudioAccordionBody.IsVisible = !isCurrentlyVisible;
        AudioAccordionArrow.Text = !isCurrentlyVisible ? "▼" : "▶";
    }

    private void OnToggleAnnotationsAccordionTapped(object? sender, EventArgs e)
    {
        bool isCurrentlyVisible = AnnotationsAccordionBody.IsVisible;
        AnnotationsAccordionBody.IsVisible = !isCurrentlyVisible;
        AnnotationsAccordionArrow.Text = !isCurrentlyVisible ? "▼" : "▶";
    }

    private void LoadFileMetadata()
    {
        try
        {
            string fullPath = _settingsService.GetAbsolutePath(_score.FilePath);
            
            if (File.Exists(fullPath))
            {
                var fileInfo = new FileInfo(fullPath);
                
                long bytes = fileInfo.Length;
                string formattedSize = FormatBytes(bytes);
                FileSizeLabel.Text = formattedSize;
                
                DateTime lastWriteTime = fileInfo.LastWriteTime;
                FileModifiedDateLabel.Text = lastWriteTime.ToString("dd/MM/yyyy HH:mm");
            }
            else
            {
                FileSizeLabel.Text = LocalizationService.Instance.GetString("Score_Edit_File_Missing", "Fichier introuvable");
                FileModifiedDateLabel.Text = "N/A";
            }

            DateTime addedDate = _score.DateAdded != default ? _score.DateAdded : DateTime.Now;
            FileCreatedDateLabel.Text = addedDate.ToString("dd/MM/yyyy HH:mm");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[ScoreEditPage] Erreur lecture métadonnées fichier: {ex.Message}");
            FileSizeLabel.Text = "N/A";
            FileModifiedDateLabel.Text = "N/A";
        }
    }

    private static string FormatBytes(long bytes)
    {
        var loc = LocalizationService.Instance;
        if (bytes >= 1024 * 1024)
            return $"{bytes / (1024.0 * 1024.0):F2} {loc.GetString("Unit_MB", "Mo")}";
        if (bytes >= 1024)
            return $"{bytes / 1024.0:F1} {loc.GetString("Unit_KB", "Ko")}";
        return $"{bytes} {loc.GetString("Unit_Bytes", "octets")}";
    }

    private void UpdateExternalIndicators()
    {
        bool isExternal = Path.IsPathRooted(PathEntry.Text);
        ExternalScoreIcon.IsVisible = isExternal;
        ExternalScoreLabel.IsVisible = isExternal;
        ImportScoreButton.IsVisible = isExternal;
    }

    private void UpdateFilePathLabel(string? filePath)
    {
        string baseLabel = LocalizationService.Instance.GetString("Score_Edit_FilePath", "Chemin du fichier");
        if (string.IsNullOrWhiteSpace(filePath))
        {
            FilePathTitleLabel.Text = baseLabel;
            return;
        }

        try
        {
            string fullPath = _settingsService.GetAbsolutePath(filePath);
            string? dir = Path.GetDirectoryName(fullPath);
            if (string.IsNullOrWhiteSpace(dir))
            {
                dir = Path.GetDirectoryName(filePath);
            }
            
            FilePathTitleLabel.Text = !string.IsNullOrWhiteSpace(dir) ? $"{baseLabel} ({dir})" : baseLabel;
        }
        catch
        {
            FilePathTitleLabel.Text = baseLabel;
        }
    }

    private async void LoadDataAsync()
    {
        _allTags = await _databaseService.GetTagsAsync();
        RefreshSelectedTagsUI();
        RefreshAllTagsPickerUI();
        RefreshAudioFilesUI();

        // Chargement des catégories
        try
        {
            var categories = await _databaseService.GetCategoriesAsync();
            CategoryPicker.Items.Clear();
            foreach (var cat in categories)
            {
                CategoryPicker.Items.Add(cat);
            }
            string currentCat = string.IsNullOrWhiteSpace(_score.Category) ? _settingsService.DefaultCategory : _score.Category;
            if (!CategoryPicker.Items.Contains(currentCat))
            {
                CategoryPicker.Items.Add(currentCat);
            }
            CategoryPicker.SelectedItem = currentCat;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[ScoreEditPage] Error loading categories: {ex.Message}");
        }

        // Chargement du statut des annotations
        try
        {
            var annotations = await _databaseService.GetAnnotationsForScoreAsync(_score.Id);
            int count = annotations?.Count ?? 0;
            var loc = LocalizationService.Instance;
            if (count > 0)
            {
                string yesWord = loc.GetString("Common_Yes", "Oui");
                AnnotationsLabel.Text = $"{yesWord} ({count})";
                AnnotationsLabel.TextColor = Color.FromArgb("#4CAF50");
            }
            else
            {
                AnnotationsLabel.Text = loc.GetString("Common_None", "Aucune");
                AnnotationsLabel.TextColor = Color.FromArgb("#888888");
            }
        }
        catch
        {
            AnnotationsLabel.Text = LocalizationService.Instance.GetString("Common_None", "Aucune");
            AnnotationsLabel.TextColor = Color.FromArgb("#888888");
        }
    }

    private void RefreshSelectedTagsUI()
    {
        var plusButton = SelectedTagsFlexLayout.Children.LastOrDefault();
        SelectedTagsFlexLayout.Children.Clear();

        var selectedTags = _allTags.Where(t => _selectedTagIds.Contains(t.Id)).ToList();

        foreach (var tag in selectedTags)
        {
            var border = CreateTagBubble(tag, true);
            SelectedTagsFlexLayout.Children.Add(border);
        }

        if (plusButton != null)
            SelectedTagsFlexLayout.Children.Add(plusButton);
    }

    private void RefreshAllTagsPickerUI(string filter = "")
    {
        AllTagsFlexLayout.Children.Clear();
        var filteredTags = string.IsNullOrWhiteSpace(filter) 
            ? _allTags 
            : _allTags.Where(t => t.Name.Contains(filter, StringComparison.OrdinalIgnoreCase)).ToList();

        foreach (var tag in filteredTags)
        {
            bool isSelected = _selectedTagIds.Contains(tag.Id);
            var border = CreateTagBubble(tag, isSelected);
            
            var tapGesture = new TapGestureRecognizer();
            tapGesture.Tapped += (s, e) =>
            {
                if (_selectedTagIds.Contains(tag.Id))
                    _selectedTagIds.Remove(tag.Id);
                else
                    _selectedTagIds.Add(tag.Id);
                
                RefreshSelectedTagsUI();
                RefreshAllTagsPickerUI(TagSearchBar.Text);
            };
            border.GestureRecognizers.Add(tapGesture);
            
            AllTagsFlexLayout.Children.Add(border);
        }
    }

    private Border CreateTagBubble(Tag tag, bool isSelected)
    {
        return new Border
        {
            BackgroundColor = isSelected ? Color.FromArgb(tag.ColorHex) : Color.FromArgb("#333333"),
            StrokeThickness = 0,
            Padding = new Thickness(15, 8, 10, 8),
            Margin = new Thickness(0, 0, 10, 10),
            StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = 15 },
            Content = new Label
            {
                Text = tag.Name + "  ",
                TextColor = isSelected ? Colors.White : Color.FromArgb("#AAAAAA"),
                FontAttributes = FontAttributes.Bold,
                VerticalOptions = LayoutOptions.Center,
                LineBreakMode = LineBreakMode.NoWrap
            }
        };
    }

    private void OnAddTagClicked(object sender, EventArgs e)
    {
        TagPickerOverlay.IsVisible = true;
    }

    private void OnClosePickerClicked(object sender, EventArgs e)
    {
        TagPickerOverlay.IsVisible = false;
    }

    private void OnTagSearchTextChanged(object sender, TextChangedEventArgs e)
    {
        RefreshAllTagsPickerUI(e.NewTextValue);
    }

    private readonly List<string> _deletedRecordingPaths = new();

    private void RefreshAudioFilesUI()
    {
        AudioFilesList.Children.Clear();
        int count = _score.AudioFiles.Count;
        string audioTitle = LocalizationService.Instance.GetString("Score_Edit_Audio_Section", "Fichiers Audio");
        AudioAccordionTitleLabel.Text = count > 0 ? $"{audioTitle} ({count})" : audioTitle;

        var loc = LocalizationService.Instance;
        for (int idx = 0; idx < _score.AudioFiles.Count; idx++)
        {
            int currentIndex = idx;
            var af = _score.AudioFiles[currentIndex];

            var grid = new Grid
            {
                ColumnDefinitions = new ColumnDefinitionCollection
                {
                    new ColumnDefinition { Width = GridLength.Auto },
                    new ColumnDefinition { Width = GridLength.Star },
                    new ColumnDefinition { Width = GridLength.Auto }
                },
                ColumnSpacing = 8
            };

            var checkbox = new CheckBox { IsChecked = af.IsSelected, Color = Color.FromArgb("#007ACC"), VerticalOptions = LayoutOptions.Center };
            checkbox.CheckedChanged += (s, e) =>
            {
                if (e.Value)
                {
                    foreach (var other in _score.AudioFiles.Where(x => x != af)) other.IsSelected = false;
                    af.IsSelected = true;
                    RefreshAudioFilesUI();
                }
                else af.IsSelected = false;
            };

            var nameStack = new HorizontalStackLayout { Spacing = 5, VerticalOptions = LayoutOptions.Center };
            nameStack.Children.Add(new Label
            {
                Text = af.IsRecording ? "🎙️" : "🎵",
                FontSize = 14,
                VerticalOptions = LayoutOptions.Center
            });
            if (Path.IsPathRooted(af.FilePath))
            {
                nameStack.Children.Add(new Label { Text = "🔗", TextColor = Color.FromArgb("#007ACC"), VerticalOptions = LayoutOptions.Center });
            }
            nameStack.Children.Add(new Label { Text = af.FileName, TextColor = Colors.White, VerticalOptions = LayoutOptions.Center, LineBreakMode = LineBreakMode.TailTruncation });

            var actionsStack = new HorizontalStackLayout { Spacing = 4, VerticalOptions = LayoutOptions.Center };

            if (count > 1)
            {
                var upBtn = new Button
                {
                    Text = "▲",
                    FontSize = 11,
                    WidthRequest = 30,
                    HeightRequest = 30,
                    Padding = 0,
                    CornerRadius = 6,
                    BackgroundColor = currentIndex > 0 ? Color.FromArgb("#2C2C3E") : Color.FromArgb("#1E1E26"),
                    TextColor = currentIndex > 0 ? Colors.White : Color.FromArgb("#555566"),
                    IsEnabled = currentIndex > 0
                };
                upBtn.Clicked += (s, e) =>
                {
                    if (currentIndex <= 0) return;
                    (_score.AudioFiles[currentIndex - 1], _score.AudioFiles[currentIndex]) = (_score.AudioFiles[currentIndex], _score.AudioFiles[currentIndex - 1]);
                    RefreshAudioFilesUI();
                };
                actionsStack.Children.Add(upBtn);

                var downBtn = new Button
                {
                    Text = "▼",
                    FontSize = 11,
                    WidthRequest = 30,
                    HeightRequest = 30,
                    Padding = 0,
                    CornerRadius = 6,
                    BackgroundColor = currentIndex < count - 1 ? Color.FromArgb("#2C2C3E") : Color.FromArgb("#1E1E26"),
                    TextColor = currentIndex < count - 1 ? Colors.White : Color.FromArgb("#555566"),
                    IsEnabled = currentIndex < count - 1
                };
                downBtn.Clicked += (s, e) =>
                {
                    if (currentIndex >= _score.AudioFiles.Count - 1) return;
                    (_score.AudioFiles[currentIndex + 1], _score.AudioFiles[currentIndex]) = (_score.AudioFiles[currentIndex], _score.AudioFiles[currentIndex + 1]);
                    RefreshAudioFilesUI();
                };
                actionsStack.Children.Add(downBtn);
            }

            // Bouton Lecture / Arrêt (entre les flèches de tri et le crayon de renommage)
            bool isPlayingThis = ReferenceEquals(_playingPreviewAudio, af) && AudioRecorderService.Instance.IsPlayingPreview;
            var playBtn = new Button
            {
                Text = isPlayingThis ? "⏹" : "▶",
                FontSize = 12,
                WidthRequest = 30,
                HeightRequest = 30,
                Padding = 0,
                CornerRadius = 6,
                BackgroundColor = isPlayingThis ? Color.FromArgb("#E67E22") : Color.FromArgb("#007ACC"),
                TextColor = Colors.White
            };
            playBtn.Clicked += async (s, e) =>
            {
                if (!_isPreviewEventSubscribed)
                {
                    AudioRecorderService.Instance.PreviewPlaybackEnded += OnScoreEditPreviewEnded;
                    _isPreviewEventSubscribed = true;
                }

                if (ReferenceEquals(_playingPreviewAudio, af) && AudioRecorderService.Instance.IsPlayingPreview)
                {
                    StopAudioPreview();
                    RefreshAudioFilesUI();
                }
                else
                {
                    string absPath = _settingsService.GetAbsolutePath(af.FilePath, isAudio: true);
                    bool ok = AudioRecorderService.Instance.PlayPreview(absPath, af.Id);
                    if (ok)
                    {
                        _playingPreviewAudio = af;
                    }
                    else
                    {
                        _playingPreviewAudio = null;
                        await this.DisplayAlertAsync(
                            loc.GetString("Common_Error", "Erreur"),
                            loc.GetString("Recorder_Play_Error", "Fichier audio introuvable ou illisible."),
                            loc.GetString("Common_OK", "OK"));
                    }
                    RefreshAudioFilesUI();
                }
            };
            actionsStack.Children.Add(playBtn);

            var renameBtn = new Button
            {
                Text = "✏️",
                FontSize = 12,
                WidthRequest = 30,
                HeightRequest = 30,
                Padding = 0,
                CornerRadius = 6,
                BackgroundColor = Color.FromArgb("#2C2C3E"),
                TextColor = Colors.White
            };
            renameBtn.Clicked += async (s, e) =>
            {
                string? newName = await this.DisplayPromptAsync(
                    loc.GetString("Score_Edit_Audio_Rename_Title", "Renommer le fichier audio"),
                    loc.GetString("Score_Edit_Audio_Rename_Prompt", "Nouveau nom :"),
                    loc.GetString("Common_OK", "OK"),
                    loc.GetString("Common_Cancel", "Annuler"),
                    initialValue: af.FileName);
                if (!string.IsNullOrWhiteSpace(newName))
                {
                    af.FileName = newName.Trim();
                    RefreshAudioFilesUI();
                }
            };
            actionsStack.Children.Add(renameBtn);

            if (Path.IsPathRooted(af.FilePath))
            {
                var importBtn = new Button
                {
                    Text = loc.GetString("Score_Edit_Import_Action", "Rapatrier"),
                    FontSize = 10,
                    HeightRequest = 30,
                    Padding = new Thickness(5, 0),
                    BackgroundColor = Color.FromArgb("#007ACC"),
                    TextColor = Colors.White
                };
                importBtn.Clicked += async (s, e) => await OnImportAudioToLibraryClicked(af);
                actionsStack.Children.Add(importBtn);
            }

            var deleteBtn = new Button { Text = "✕", BackgroundColor = Colors.Transparent, TextColor = Colors.Red, WidthRequest = 34, HeightRequest = 34, Padding = 0, VerticalOptions = LayoutOptions.Center };
            deleteBtn.Clicked += (s, e) =>
            {
                if (ReferenceEquals(_playingPreviewAudio, af))
                {
                    StopAudioPreview();
                }
                if (af.IsRecording && !string.IsNullOrWhiteSpace(af.FilePath))
                {
                    string absPath = _settingsService.GetAbsolutePath(af.FilePath, isAudio: true);
                    _deletedRecordingPaths.Add(absPath);
                }
                _score.AudioFiles.Remove(af);
                RefreshAudioFilesUI();
            };
            actionsStack.Children.Add(deleteBtn);

            grid.Children.Add(checkbox);
            Grid.SetColumn(checkbox, 0);
            grid.Children.Add(nameStack);
            Grid.SetColumn(nameStack, 1);
            grid.Children.Add(actionsStack);
            Grid.SetColumn(actionsStack, 2);

            AudioFilesList.Children.Add(grid);
        }
    }

    private async void OnAddAudioClicked(object sender, EventArgs e)
    {
        try
        {
            var customFileType = new FilePickerFileType(
                new Dictionary<DevicePlatform, IEnumerable<string>>
                {
                    { DevicePlatform.iOS, new[] { "public.audio" } },
                    { DevicePlatform.Android, new[] { "audio/*" } },
                    { DevicePlatform.WinUI, new[] { ".mp3", ".wav", ".aif", ".aiff" } },
                });

            var result = await FilePicker.Default.PickAsync(new PickOptions
            {
                PickerTitle = LocalizationService.Instance.GetString("Score_Edit_Audio_Picker_Title", "Sélectionnez un fichier audio"),
                FileTypes = customFileType
            });

            if (result != null)
            {
                var rootDir = _settingsService.AudioRootDirectory;
                if (!Directory.Exists(rootDir)) Directory.CreateDirectory(rootDir);

                string finalStoredPath;
                string rawFullPath = result.FullPath ?? "";
                string fileName = !string.IsNullOrWhiteSpace(result.FileName) ? result.FileName : Path.GetFileName(rawFullPath);
                if (string.IsNullOrWhiteSpace(fileName)) fileName = "audio.mp3";

                bool isAlreadyInRoot = !string.IsNullOrEmpty(rootDir) 
                    && !string.IsNullOrEmpty(rawFullPath) 
                    && rawFullPath.StartsWith(rootDir, StringComparison.OrdinalIgnoreCase);

                if (!isAlreadyInRoot && !string.IsNullOrEmpty(rawFullPath) && File.Exists(rawFullPath))
                {
                    try 
                    {
                        var fileInfoSource = new FileInfo(rawFullPath);
                        long sourceLength = fileInfoSource.Length;
                        string targetFileName = fileName;

                        string directPath = Path.Combine(rootDir, targetFileName);
                        if (File.Exists(directPath) && new FileInfo(directPath).Length == sourceLength)
                        {
                            isAlreadyInRoot = true;
                            result = new FileResult(directPath);
                        }
                        
                        if (!isAlreadyInRoot)
                        {
                            string? foundPath = FindFileRecursively(rootDir, targetFileName, sourceLength);
                            if (foundPath != null)
                            {
                                isAlreadyInRoot = true;
                                result = new FileResult(foundPath);
                            }
                        }
                    }
                    catch { /* Ignore */ }
                }

                if (isAlreadyInRoot && !string.IsNullOrEmpty(result.FullPath))
                {
                    finalStoredPath = _settingsService.GetRelativePath(result.FullPath, isAudio: true);
                }
                else
                {
                    bool canLink = !string.IsNullOrWhiteSpace(result.FullPath) 
                        && !result.FullPath.StartsWith("content:", StringComparison.OrdinalIgnoreCase) 
                        && File.Exists(result.FullPath)
                        && (string.IsNullOrEmpty(FileSystem.CacheDirectory) || !result.FullPath.StartsWith(FileSystem.CacheDirectory, StringComparison.OrdinalIgnoreCase));

                    var loc = LocalizationService.Instance;
                    string copyOption = loc.GetString("Score_Edit_Audio_Copy_Library", "Copier vers la bibliothèque Audio");
                    string linkOption = loc.GetString("Score_Edit_Audio_Link_External", "Lier le fichier original (Externe)");
                    string cancelOption = loc.GetString("Common_Cancel", "Annuler");

                    string? action = null;
                    if (canLink)
                    {
                        action = await this.DisplayActionSheetAsync(
                            loc.GetString("Score_Edit_Audio_External_Title", "Fichier audio externe"), 
                            cancelOption, 
                            null, 
                            copyOption, 
                            linkOption);
                    }
                    else
                    {
                        // Fichier cloud (Google Drive, etc.) : copie directe obligatoire dans la bibliothèque
                        action = copyOption;
                    }

                    if (action == copyOption)
                    {
                        var sanitizedFileName = fileName.Replace(" ", "_");
                        var localFilePath = Path.Combine(rootDir, sanitizedFileName);
                        
                        if (File.Exists(localFilePath))
                        {
                            var fileNameOnly = Path.GetFileNameWithoutExtension(sanitizedFileName);
                            var extension = Path.GetExtension(sanitizedFileName);
                            localFilePath = Path.Combine(rootDir, $"{fileNameOnly}_{DateTime.Now:yyyyMMddHHmmss}{extension}");
                        }

                        using var stream = await result.OpenReadAsync();
                        using var fileStream = File.Create(localFilePath);
                        await stream.CopyToAsync(fileStream);
                        
                        finalStoredPath = _settingsService.GetRelativePath(localFilePath, isAudio: true);
                    }
                    else if (action == linkOption && canLink)
                    {
                        finalStoredPath = result.FullPath!;
                    }
                    else
                    {
                        return;
                    }
                }

                _score.AudioFiles.Add(new ScoreAudioFile
                {
                    ScoreId = _score.Id,
                    FileName = fileName,
                    FilePath = finalStoredPath,
                    IsSelected = _score.AudioFiles.Count == 0
                });

                RefreshAudioFilesUI();
            }
        }
        catch (Exception ex)
        {
            var loc = LocalizationService.Instance;
            await this.DisplayAlertAsync(
                loc.GetString("Common_Error", "Erreur"), 
                string.Format(loc.GetString("Score_Edit_Import_Error_Msg", "Impossible d'importer le fichier : {0}"), ex.Message), 
                "OK");
        }
    }

    private async void OnImportScoreToLibraryClicked(object sender, EventArgs e)
    {
        string currentPath = PathEntry.Text;
        if (!Path.IsPathRooted(currentPath)) return;

        string? newPath = await CopyFileToLibrary(currentPath, false);
        if (newPath != null)
        {
            PathEntry.Text = newPath;
            UpdateExternalIndicators();
            var loc = LocalizationService.Instance;
            await this.DisplayAlertAsync(loc.GetString("Common_Success"), loc.GetString("Score_Edit_Import_Score_Success"), "OK");
        }
    }

    private async Task OnImportAudioToLibraryClicked(ScoreAudioFile af)
    {
        if (!Path.IsPathRooted(af.FilePath)) return;

        string? newPath = await CopyFileToLibrary(af.FilePath, true);
        if (newPath != null)
        {
            af.FilePath = newPath;
            RefreshAudioFilesUI();
            var loc = LocalizationService.Instance;
            await this.DisplayAlertAsync(loc.GetString("Common_Success"), loc.GetString("Score_Edit_Import_Audio_Success"), "OK");
        }
    }

    private async void OnNewCategoryClicked(object? sender, EventArgs e)
    {
        var loc = LocalizationService.Instance;
        string title = loc.GetString("Score_Category_New_Title", "Nouveau dossier");
        string prompt = loc.GetString("Score_Category_New_Prompt", "Entrez le nom du nouveau dossier / catégorie :");
        string ok = loc.GetString("Common_OK", "OK");
        string cancel = loc.GetString("Common_Cancel", "Annuler");

        string? result = await DisplayPromptAsync(title, prompt, ok, cancel, placeholder: loc.GetString("Score_Edit_Category_New_Placeholder", "Ex: Liturgie, Jazz..."));
        if (!string.IsNullOrWhiteSpace(result))
        {
            string clean = result.Trim();
            if (!CategoryPicker.Items.Contains(clean))
            {
                CategoryPicker.Items.Add(clean);
            }
            CategoryPicker.SelectedItem = clean;
            await _databaseService.CreateCategoryAsync(clean);
        }
    }

    private async Task<string?> CopyFileToLibrary(string sourcePath, bool isAudio)
    {
        try
        {
            if (!File.Exists(sourcePath))
            {
                var loc = LocalizationService.Instance;
                await this.DisplayAlertAsync(loc.GetString("Common_Error"), loc.GetString("Alert_File_Not_Found"), "OK");
                return null;
            }

            string cat = CategoryPicker.SelectedItem as string ?? _score.Category;
            if (string.IsNullOrWhiteSpace(cat)) cat = _settingsService.DefaultCategory;

            var rootDir = isAudio ? _settingsService.AudioRootDirectory : Path.Combine(_settingsService.ScoresRootDirectory, cat);
            if (!Directory.Exists(rootDir)) Directory.CreateDirectory(rootDir);

            var fileName = Path.GetFileName(sourcePath).Replace(" ", "_");
            var destPath = Path.Combine(rootDir, fileName);

            if (File.Exists(destPath))
            {
                var fileNameOnly = Path.GetFileNameWithoutExtension(fileName);
                var extension = Path.GetExtension(fileName);
                destPath = Path.Combine(rootDir, $"{fileNameOnly}_{DateTime.Now:yyyyMMddHHmmss}{extension}");
            }

            File.Copy(sourcePath, destPath);
            return _settingsService.GetRelativePath(destPath, isAudio);
        }
        catch (Exception ex)
        {
            var loc = LocalizationService.Instance;
            await this.DisplayAlertAsync(
                loc.GetString("Common_Error", "Erreur"), 
                string.Format(loc.GetString("Score_Edit_Copy_Error_Msg", "Échec de la copie : {0}"), ex.Message), 
                "OK");
            return null;
        }
    }

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        var loc = LocalizationService.Instance;
        if (string.IsNullOrWhiteSpace(TitleEntry.Text))
        {
            await DisplayAlertAsync(
                loc.GetString("Common_Error", "Erreur"), 
                loc.GetString("Alert_Title_Required", "Le titre ne peut pas être vide."), 
                loc.GetString("Common_OK", "OK"));
            return;
        }

        _score.Title = TitleEntry.Text.Trim();
        _score.Composer = ComposerEntry.Text?.Trim() ?? string.Empty;
        _score.FilePath = PathEntry.Text?.Trim() ?? string.Empty;
        
        // Catégorie / Dossier physique
        string selectedCat = CategoryPicker.SelectedItem as string ?? _score.Category;
        if (string.IsNullOrWhiteSpace(selectedCat)) selectedCat = _settingsService.DefaultCategory;
        if (!string.Equals(_score.Category, selectedCat, StringComparison.OrdinalIgnoreCase))
        {
            await _databaseService.MoveScoreToCategoryAsync(_score, selectedCat);
        }
        else
        {
            _score.Category = selectedCat;
        }
        
        // Tempo
        if (int.TryParse(BpmEntry.Text, out int bpm))
        {
            if (bpm < 40 || bpm > 250)
            {
                await this.DisplayAlertAsync(
                    loc.GetString("Common_Warning", "Attention"), 
                    loc.GetString("Alert_Invalid_Bpm", "Le tempo doit être compris entre 40 et 250 BPM."), 
                    loc.GetString("Common_OK", "OK"));
                return;
            }
            _score.BPM = bpm;
        }

        // Tonalité
        if (KeyPicker.SelectedIndex >= 0 && KeyPicker.SelectedIndex < _musicalKeyValues.Count)
        {
            _score.Key = _musicalKeyValues[KeyPicker.SelectedIndex];
        }

        // Évaluation
        _score.Rating = _currentRating;
        
        // Métronome
        _score.ShowMetronome = MetronomeSwitch.IsToggled;
        _score.HasMetronomeSound = MetronomeSoundSwitch.IsToggled;
        _score.MetronomeVolume = MetronomeVolumeSlider.Value / 100.0;
        
        // Audio
        _score.ShowAudioPlayer = AudioPlayerSwitch.IsToggled;
        if (int.TryParse(PreCountEntry.Text, out int preCount)) _score.PreCountMeasures = preCount;

        // Annotations
        _score.ShowAnnotations = AnnotationsSwitch.IsToggled;
        _score.ShowPageNumber = ShowPageNumberSwitch.IsToggled;
        _score.ShowToolsButton = ShowToolsButtonSwitch.IsToggled;

        // Sauvegarde de la partition
        await _databaseService.SaveScoreAsync(_score);
        
        // Mise à jour des tags
        await _databaseService.UpdateScoreTagsAsync(_score.Id, _selectedTagIds);

        // Sauvegarde des fichiers audio associés
        var existingAudio = await _databaseService.GetScoreAsync(_score.Id);
        if (existingAudio != null)
        {
            foreach (var af in existingAudio.AudioFiles)
            {
                await _databaseService.DeleteAudioFileAsync(af);
            }
        }

        for (int i = 0; i < _score.AudioFiles.Count; i++)
        {
            var af = _score.AudioFiles[i];
            af.Id = 0; // Réinitialiser l'Id pour garantir une insertion correcte suite à la suppression précédente
            af.ScoreId = _score.Id;
            af.SortOrder = i;
            await _databaseService.SaveAudioFileAsync(af);
        }

        // Nettoyage physique des prises micro supprimées (uniquement les fichiers internes d'enregistrement)
        foreach (var path in _deletedRecordingPaths)
        {
            try { if (File.Exists(path)) File.Delete(path); } catch { }
        }
        _deletedRecordingPaths.Clear();

        await Navigation.PopAsync();
    }

    private async void OnModifyAssemblyClicked(object? sender, EventArgs e)
    {
        try
        {
            var pdfService = Handler?.MauiContext?.Services?.GetService<PdfService>() ?? new PdfService();
            await Navigation.PushAsync(new PdfAssemblerPage(_databaseService, pdfService, _score));
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[ScoreEdit] Erreur ouverture PdfAssemblerPage : {ex.Message}");
        }
    }

    private string? FindFileRecursively(string dir, string fileName, long size)
    {
        try
        {
            foreach (var file in Directory.EnumerateFiles(dir))
            {
                if (Path.GetFileName(file).Equals(fileName, StringComparison.OrdinalIgnoreCase))
                {
                    try
                    {
                        if (new FileInfo(file).Length == size) return file;
                    }
                    catch { }
                }
            }

            foreach (var subDir in Directory.EnumerateDirectories(dir))
            {
                var found = FindFileRecursively(subDir, fileName, size);
                if (found != null) return found;
            }
        }
        catch { }
        return null;
    }
}
