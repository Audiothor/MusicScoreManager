using System.Globalization;
using System.Text;
using SQLite;
using MusicScoreManager.Models;

namespace MusicScoreManager.Services
{
    public class DatabaseService
    {
        private static SQLiteAsyncConnection? _database;
        private static Task? _initTask;
        private static readonly object _initLock = new();
        private readonly string _databasePath;
        private readonly SettingsService _settingsService;

        public DatabaseService()
        {
            _settingsService = new SettingsService();
            _databasePath = Path.Combine(FileSystem.AppDataDirectory, "scores.db3");
        }

        public string DatabasePath => _databasePath;

        public long GetDatabaseSizeInBytes()
        {
            try
            {
                long total = 0;
                if (File.Exists(_databasePath))
                {
                    total += new FileInfo(_databasePath).Length;
                }
                // Inclure également les fichiers WAL et SHM de SQLite s'ils existent
                string walPath = _databasePath + "-wal";
                if (File.Exists(walPath))
                {
                    total += new FileInfo(walPath).Length;
                }
                string shmPath = _databasePath + "-shm";
                if (File.Exists(shmPath))
                {
                    total += new FileInfo(shmPath).Length;
                }
                return total;
            }
            catch
            {
                return 0;
            }
        }

        private Task Init()
        {
            lock (_initLock)
            {
                if (_initTask != null) return _initTask;

                _initTask = Task.Run(async () =>
                {
                    var db = new SQLiteAsyncConnection(_databasePath, SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.FullMutex);
                    
                    try
                    {
                        await db.ExecuteAsync("PRAGMA journal_mode = WAL;");
                        await db.ExecuteAsync("PRAGMA synchronous = NORMAL;");
                    }
                    catch { }

                    await db.CreateTableAsync<Score>();
                    try
                    {
                        await db.ExecuteAsync("ALTER TABLE Score ADD COLUMN ShowAnnotations INTEGER NOT NULL DEFAULT 1;");
                    }
                    catch { }
                    try
                    {
                        await db.ExecuteAsync("ALTER TABLE Score ADD COLUMN ShowPageNumber INTEGER NOT NULL DEFAULT 1;");
                    }
                    catch { }
                    try
                    {
                        await db.ExecuteAsync("ALTER TABLE Score ADD COLUMN ShowToolsButton INTEGER NOT NULL DEFAULT 0;");
                    }
                    catch { }
                    try
                    {
                        await db.ExecuteAsync("ALTER TABLE Score ADD COLUMN ShowScoreTitle INTEGER NOT NULL DEFAULT 0;");
                    }
                    catch { }
                    try
                    {
                        await db.ExecuteAsync("ALTER TABLE Score ADD COLUMN Category TEXT NOT NULL DEFAULT 'Default';");
                    }
                    catch { }
                    await db.CreateTableAsync<Setlist>();
                    try
                    {
                        await db.ExecuteAsync("ALTER TABLE Setlists ADD COLUMN PedalProfileId TEXT;");
                    }
                    catch { }
                    await db.CreateTableAsync<SetlistScore>();
                    await db.CreateTableAsync<Tag>();
                    await db.CreateTableAsync<ScoreTag>();
                    await db.CreateTableAsync<ScoreAudioFile>();
                    try
                    {
                        await db.ExecuteAsync("ALTER TABLE ScoreAudioFile ADD COLUMN IsRecording INTEGER DEFAULT 0;");
                    }
                    catch { }
                    try
                    {
                        await db.ExecuteAsync("ALTER TABLE ScoreAudioFile ADD COLUMN SortOrder INTEGER DEFAULT 0;");
                    }
                    catch { }
                    await db.CreateTableAsync<Annotation>();
                    try
                    {
                        await db.ExecuteAsync("ALTER TABLE Annotation ADD COLUMN BorderColor TEXT DEFAULT 'Transparent';");
                    }
                    catch { }
                    await db.CreateTableAsync<FavoriteSticker>();
                    await db.CreateTableAsync<ScorePageRotation>();
                    await db.CreateTableAsync<ScoreBookmark>();
                    
                    _database = db;

                    // Migration automatique : convertir toute ancienne mention 'Général', 'General' ou vide vers 'Default'
                    try
                    {
                        await db.ExecuteAsync("UPDATE Score SET Category = 'Default' WHERE Category = 'Général' OR Category = 'General' OR Category = 'Allgemein' OR Category = 'Generale' OR Category = 'Algemeen' OR Category = 'Ogólne' OR Category = 'Geral' OR Category IS NULL OR Category = '';");
                    }
                    catch { }

                    // Consolidation transparente des fichiers physiques dans leurs répertoires de catégories
                    _ = Task.Run(async () =>
                    {
                        try
                        {
                            await ConsolidatePhysicalCategoriesAsync();
                        }
                        catch (Exception ex)
                        {
                            System.Diagnostics.Debug.WriteLine($"[DatabaseService] Background consolidation error: {ex.Message}");
                        }
                    });
                });
                return _initTask;
            }
        }
 
        public async Task<List<Score>> GetScoresAsync()
        {
            await Init();
            var scores = await _database!.Table<Score>().ToListAsync();
            await LoadDetailsForScoresAsync(scores);
            return scores;
        }

        public async Task<(int totalCount, long totalBytes)> GetScoreStatsAsync(SettingsService settingsService)
        {
            await Init();
            var allScores = await _database!.Table<Score>().ToListAsync();
            long totalBytes = 0;
            int count = 0;
            foreach (var score in allScores)
            {
                count++;
                try
                {
                    string fullPath = settingsService.GetAbsolutePath(score.FilePath, false);
                    if (!string.IsNullOrEmpty(fullPath) && File.Exists(fullPath))
                    {
                        var fi = new FileInfo(fullPath);
                        totalBytes += fi.Length;
                    }
                }
                catch { }
            }
            return (count, totalBytes);
        }
 
        private async Task LoadDetailsForScoresAsync(List<Score> scores)
        {
            if (scores == null || scores.Count == 0 || _database == null) return;
            
            // Chargement direct des tables de jointure légères pour un mapping mémoire rapide et garanti sans bug de requête SQL IN
            var allScoreTags = await _database.Table<ScoreTag>().ToListAsync();
            var allTags = await _database.Table<Tag>().ToListAsync();
            var allAudioFiles = await _database.Table<ScoreAudioFile>().ToListAsync();

            var tagsLookup = allTags.ToDictionary(t => t.Id);
            var scoreTagsGrouped = allScoreTags.GroupBy(st => st.ScoreId).ToDictionary(g => g.Key, g => g.ToList());
            var audioFilesGrouped = allAudioFiles
                .GroupBy(af => af.ScoreId)
                .ToDictionary(g => g.Key, g => g.OrderBy(af => af.SortOrder).ThenBy(af => af.Id).ToList());

            // Optimisation critique (Android FUSE / centaines de partitions) :
            // Une seule énumération des dossiers locaux au lieu de centaines d'appels File.Exists() synchrones !
            HashSet<string>? existingScoreFiles = null;
            HashSet<string>? existingAudioFiles = null;
            string scoresRoot = _settingsService.ScoresRootDirectory;
            string audioRoot = _settingsService.AudioRootDirectory;

            try
            {
                if (!string.IsNullOrEmpty(scoresRoot) && Directory.Exists(scoresRoot))
                {
                    existingScoreFiles = new HashSet<string>(
                        Directory.EnumerateFiles(scoresRoot, "*", SearchOption.AllDirectories),
                        StringComparer.OrdinalIgnoreCase);
                }
            }
            catch { existingScoreFiles = null; }

            try
            {
                if (!string.IsNullOrEmpty(audioRoot) && Directory.Exists(audioRoot))
                {
                    existingAudioFiles = new HashSet<string>(
                        Directory.EnumerateFiles(audioRoot, "*", SearchOption.AllDirectories),
                        StringComparer.OrdinalIgnoreCase);
                }
            }
            catch { existingAudioFiles = null; }

            foreach (var score in scores)
            {
                if (scoreTagsGrouped.TryGetValue(score.Id, out var sTags))
                {
                    score.AppliedTags = sTags.Select(st => tagsLookup.TryGetValue(st.TagId, out var t) ? t : null)
                                            .Where(t => t != null).Cast<Tag>().ToList();
                }
                else score.AppliedTags = new();

                score.AudioFiles = audioFilesGrouped.TryGetValue(score.Id, out var afs) ? afs : new();
                
                foreach (var af in score.AudioFiles)
                {
                    if (string.IsNullOrWhiteSpace(af.FilePath))
                    {
                        af.IsFileMissing = true;
                        af.IsExternal = false;
                    }
                    else
                    {
                        bool isExt = Path.IsPathRooted(af.FilePath);
                        af.IsExternal = isExt;
                        var afPath = _settingsService.GetAbsolutePath(af.FilePath, isAudio: true);
                        af.IsFileMissing = (!isExt && existingAudioFiles != null)
                            ? !existingAudioFiles.Contains(afPath)
                            : !File.Exists(afPath);
                    }
                }

                if (string.IsNullOrWhiteSpace(score.FilePath))
                {
                    score.IsFileMissing = true;
                    score.IsExternal = false;
                }
                else
                {
                    bool isExt = Path.IsPathRooted(score.FilePath);
                    score.IsExternal = isExt;
                    var sPath = _settingsService.GetAbsolutePath(score.FilePath);
                    score.IsFileMissing = (!isExt && existingScoreFiles != null)
                        ? !existingScoreFiles.Contains(sPath)
                        : !File.Exists(sPath);
                }
            }
        }

        public async Task<Score?> GetScoreAsync(int id)
        {
            await Init();
            var score = await _database!.Table<Score>().Where(i => i.Id == id).FirstOrDefaultAsync();
            if (score != null)
                await LoadDetailsForScoresAsync(new List<Score> { score });
            return score;
        }

        public async Task<int> SaveScoreAsync(Score score)
        {
            await Init();
            
            // Si l'Id n'est pas 0, on met à jour. Sinon on l'insère (AutoIncrement).
            if (score.Id != 0)
                return await _database!.UpdateAsync(score);
            else
                return await _database!.InsertAsync(score);
        }

        public async Task<int> DeleteScoreAsync(Score score)
        {
            await Init();
            await _database!.Table<ScoreTag>().Where(st => st.ScoreId == score.Id).DeleteAsync();
            await _database!.Table<ScorePageRotation>().Where(pr => pr.ScoreId == score.Id).DeleteAsync();
            await _database!.Table<Annotation>().Where(a => a.ScoreId == score.Id).DeleteAsync();
            await _database!.Table<ScoreBookmark>().Where(b => b.ScoreId == score.Id).DeleteAsync();
            return await _database!.DeleteAsync(score);
        }

        public async Task UpdateScoreTagsAsync(int scoreId, List<int> tagIds)
        {
            await Init();
            // Supprimer les anciens liens
            await _database!.Table<ScoreTag>().Where(st => st.ScoreId == scoreId).DeleteAsync();

            // Ajouter les nouveaux liens
            var newMappings = tagIds.Select(id => new ScoreTag { ScoreId = scoreId, TagId = id });
            await _database!.InsertAllAsync(newMappings);
        }

        private static string NormalizeForSearch(string? text)
        {
            if (string.IsNullOrWhiteSpace(text)) return string.Empty;
            string formD = text.Trim().Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder(formD.Length);
            foreach (char c in formD)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                {
                    sb.Append(char.ToLowerInvariant(c));
                }
            }
            return sb.ToString().Normalize(NormalizationForm.FormC);
        }

        public async Task<List<Score>> SearchScoresAsync(string query, List<int>? tagIds)
        {
            await Init();
            
            // Charger les partitions puis filtrer en mémoire : SQLite INSTR/Contains est sensible à la casse et aux accents
            var scores = await _database!.Table<Score>().ToListAsync();
            
            if (!string.IsNullOrWhiteSpace(query))
            {
                var terms = NormalizeForSearch(query)
                    .Split(' ', StringSplitOptions.RemoveEmptyEntries);

                if (terms.Length > 0)
                {
                    scores = scores.Where(s =>
                    {
                        string haystack = NormalizeForSearch($"{s.Title} {s.Composer} {s.Category}");
                        foreach (var term in terms)
                        {
                            if (!haystack.Contains(term, StringComparison.Ordinal))
                                return false;
                        }
                        return true;
                    }).ToList();
                }
            }

            await LoadDetailsForScoresAsync(scores);

            if (tagIds != null && tagIds.Any())
            {
                // Un score doit contenir TOUS les tags sélectionnés
                scores = scores.Where(s => tagIds.All(id => s.AppliedTags.Any(t => t.Id == id))).ToList();
            }

            return scores;
        }

        public async Task<List<Score>> SearchScoresAsync(string query, int? tagId = null)
        {
            return await SearchScoresAsync(query, tagId.HasValue ? new List<int> { tagId.Value } : null);
        }

        // --- Audio Files ---
        public async Task<int> SaveAudioFileAsync(ScoreAudioFile audioFile)
        {
            await Init();
            if (audioFile.Id != 0)
                return await _database!.UpdateAsync(audioFile);
            else
                return await _database!.InsertAsync(audioFile);
        }

        public async Task<int> DeleteAudioFileAsync(ScoreAudioFile audioFile)
        {
            await Init();
            return await _database!.DeleteAsync(audioFile);
        }

        public async Task<List<ScoreAudioFile>> GetAudioFilesForScoreAsync(int scoreId)
        {
            await Init();
            var list = await _database!.Table<ScoreAudioFile>().Where(af => af.ScoreId == scoreId).ToListAsync();
            return list.OrderBy(af => af.SortOrder).ThenBy(af => af.Id).ToList();
        }

        public async Task SetSelectedAudioFileAsync(int scoreId, int audioFileId)
        {
            await Init();
            var audioFiles = await _database!.Table<ScoreAudioFile>().Where(af => af.ScoreId == scoreId).ToListAsync();
            foreach (var af in audioFiles)
            {
                af.IsSelected = (af.Id == audioFileId);
                await _database.UpdateAsync(af);
            }
        }

        public async Task<List<Score>> GetScoresByTagAsync(int tagId)
        {
            return await SearchScoresAsync(string.Empty, tagId);
        }

        // --- Setlists ---
        public async Task<List<Setlist>> GetSetlistsAsync()
        {
            await Init();
            return await _database!.Table<Setlist>().ToListAsync();
        }

        public async Task<int> SaveSetlistAsync(Setlist setlist)
        {
            await Init();
            if (setlist.Id != 0)
                return await _database!.UpdateAsync(setlist);
            else
                return await _database!.InsertAsync(setlist);
        }

        public async Task<int> DeleteSetlistAsync(Setlist setlist)
        {
            await Init();
            // Delete associated SetlistScore entries
            await _database!.Table<SetlistScore>().Where(ss => ss.SetlistId == setlist.Id).DeleteAsync();
            return await _database!.DeleteAsync(setlist);
        }

        public async Task<Setlist?> DuplicateSetlistAsync(int setlistId, string newName)
        {
            await Init();
            var original = await _database!.Table<Setlist>().FirstOrDefaultAsync(s => s.Id == setlistId);
            if (original == null) return null;

            var newSetlist = new Setlist
            {
                Name = newName,
                DateCreated = DateTime.Now,
                ConcertDate = original.ConcertDate,
                ConcertTime = original.ConcertTime,
                Status = original.Status,
                IsLocked = original.IsLocked,
                IsContinuousReading = original.IsContinuousReading,
                PedalProfileId = original.PedalProfileId
            };
            await _database!.InsertAsync(newSetlist);

            var associations = await _database!.Table<SetlistScore>()
                                              .Where(ss => ss.SetlistId == setlistId)
                                              .OrderBy(ss => ss.Order)
                                              .ToListAsync();

            var newAssociations = associations.Select(a => new SetlistScore
            {
                SetlistId = newSetlist.Id,
                ScoreId = a.ScoreId,
                Order = a.Order
            }).ToList();

            if (newAssociations.Any())
            {
                await _database!.InsertAllAsync(newAssociations);
            }

            return newSetlist;
        }

        public async Task<List<Score>> GetScoresForSetlistAsync(int setlistId)
        {
            await Init();
            var associations = await _database!.Table<SetlistScore>()
                                             .Where(ss => ss.SetlistId == setlistId)
                                             .OrderBy(ss => ss.Order)
                                             .ToListAsync();
            
            if (associations == null || associations.Count == 0)
                return new List<Score>();

            var scoreIds = associations.Select(a => a.ScoreId).Distinct().ToList();
            
            // Optimisation majeure : charger UNIQUEMENT les partitions de la setlist ciblée (évite de charger toute la bibliothèque)
            var targetScores = await _database.Table<Score>()
                                             .Where(s => scoreIds.Contains(s.Id))
                                             .ToListAsync();
            await LoadDetailsForScoresAsync(targetScores);
            
            var scoreDict = targetScores.ToDictionary(s => s.Id);
            
            // Conserver l'ordre exact et les éventuelles répétitions définies dans la setlist
            var result = new List<Score>();
            foreach (var assoc in associations)
            {
                if (scoreDict.TryGetValue(assoc.ScoreId, out var score))
                {
                    result.Add(score);
                }
            }
            return result;
        }

        public async Task<Score?> GetFirstScoreForSetlistAsync(int setlistId)
        {
            await Init();
            var firstAssoc = await _database!.Table<SetlistScore>()
                                            .Where(ss => ss.SetlistId == setlistId)
                                            .OrderBy(ss => ss.Order)
                                            .FirstOrDefaultAsync();
            if (firstAssoc == null) return null;
            return await GetScoreAsync(firstAssoc.ScoreId);
        }

        public async Task UpdateSetlistScoresAsync(int setlistId, List<int> scoreIds)
        {
            await Init();
            
            // Supprimer les anciennes associations
            await _database!.Table<SetlistScore>().Where(ss => ss.SetlistId == setlistId).DeleteAsync();
            
            // Ajouter les nouvelles avec le bon ordre
            var newAssociations = new List<SetlistScore>();
            for (int i = 0; i < scoreIds.Count; i++)
            {
                newAssociations.Add(new SetlistScore 
                { 
                    SetlistId = setlistId, 
                    ScoreId = scoreIds[i], 
                    Order = i + 1 
                });
            }
            
            await _database!.InsertAllAsync(newAssociations);
        }

        public async Task AddScoreToSetlistAsync(int setlistId, int scoreId, int order)
        {
            await Init();
            await _database!.InsertAsync(new SetlistScore
            {
                SetlistId = setlistId,
                ScoreId = scoreId,
                Order = order
            });
        }

        public async Task AddScoreToSetlistAtBeginningAsync(int setlistId, int scoreId)
        {
            await Init();
            var existingAssociations = await _database!.Table<SetlistScore>()
                                                      .Where(ss => ss.SetlistId == setlistId)
                                                      .OrderBy(ss => ss.Order)
                                                      .ToListAsync();

            var scoreIds = existingAssociations.Select(ss => ss.ScoreId).ToList();

            // On insère en première position (index 0), en autorisant les doublons
            scoreIds.Insert(0, scoreId);

            await UpdateSetlistScoresAsync(setlistId, scoreIds);
        }

        public async Task<List<string>> GetSetlistNamesForScoreAsync(int scoreId)
        {
            await Init();
            var setlistScores = await _database!.Table<SetlistScore>().Where(ss => ss.ScoreId == scoreId).ToListAsync();
            if (!setlistScores.Any()) return new List<string>();
            var setlistIds = setlistScores.Select(ss => ss.SetlistId).Distinct().ToList();
            var setlists = await _database.Table<Setlist>().Where(s => setlistIds.Contains(s.Id)).ToListAsync();
            return setlists.Select(s => s.Name).ToList();
        }

        // --- Tags ---
        public async Task<List<Tag>> GetTagsAsync()
        {
            await Init();
            return await _database!.Table<Tag>().ToListAsync();
        }

        public async Task<List<Tag>> GetTagsForScoreAsync(int scoreId)
        {
            await Init();
            var scoreTags = await _database!.Table<ScoreTag>().Where(st => st.ScoreId == scoreId).ToListAsync();
            var tagIds = scoreTags.Select(st => st.TagId).ToList();
            if (!tagIds.Any()) return new List<Tag>();
            return await _database!.Table<Tag>().Where(t => tagIds.Contains(t.Id)).ToListAsync();
        }

        public async Task<Tag> GetOrCreateTagAsync(string name, string colorHex)
        {
            await Init();
            var existing = await _database!.Table<Tag>().Where(t => t.Name == name).FirstOrDefaultAsync();
            if (existing != null) return existing;

            var newTag = new Tag { Name = name, ColorHex = colorHex };
            await _database.InsertAsync(newTag);
            return newTag;
        }

        public async Task AddTagToScoreAsync(int scoreId, int tagId)
        {
            await Init();
            var existing = await _database!.Table<ScoreTag>().Where(st => st.ScoreId == scoreId && st.TagId == tagId).FirstOrDefaultAsync();
            if (existing == null)
            {
                await _database.InsertAsync(new ScoreTag { ScoreId = scoreId, TagId = tagId });
            }
        }

        public async Task RemoveTagFromScoreAsync(int scoreId, int tagId)
        {
            await Init();
            await _database!.Table<ScoreTag>().Where(st => st.ScoreId == scoreId && st.TagId == tagId).DeleteAsync();
        }

        public async Task<int> SaveTagAsync(Tag tag)
        {
            await Init();
            if (tag.Id != 0)
                return await _database!.UpdateAsync(tag);
            else
                return await _database!.InsertAsync(tag);
        }

        public async Task<int> DeleteTagAsync(Tag tag)
        {
            await Init();
            await _database!.Table<ScoreTag>().Where(st => st.TagId == tag.Id).DeleteAsync();
            return await _database!.DeleteAsync(tag);
        }

        // --- Backups ---
        public string GetBackupsFolder()
        {
            string folder = Path.Combine(FileSystem.AppDataDirectory, "backups");
            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);
            return folder;
        }

        public async Task<string> BackupDatabaseAsync()
        {
            await Init();
            if (!File.Exists(_databasePath))
                return string.Empty;

            string folder = GetBackupsFolder();
            var now = DateTime.Now;
            string timestamp = now.ToString("yyyyMMdd_HHmmss");
            string backupFileName = $"scores_backup_{timestamp}.db3";
            string backupPath = Path.Combine(folder, backupFileName);

            File.Copy(_databasePath, backupPath, true);

            try
            {
                File.SetCreationTime(backupPath, now);
                File.SetLastWriteTime(backupPath, now);
            }
            catch { }
            
            return backupPath;
        }

        public List<BackupFile> GetBackups()
        {
            string folder = GetBackupsFolder();
            var files = Directory.GetFiles(folder, "scores_backup_*.db3");
            
            var list = new List<BackupFile>();
            foreach (var f in files)
            {
                string fileName = Path.GetFileName(f);
                DateTime backupDate = DateTime.MinValue;

                // Extraction précise de l'horodatage depuis le nom : scores_backup_yyyyMMdd_HHmmss.db3
                string nameWithoutExt = Path.GetFileNameWithoutExtension(fileName);
                string prefix = "scores_backup_";
                if (nameWithoutExt.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                {
                    string timePart = nameWithoutExt.Substring(prefix.Length);
                    if (DateTime.TryParseExact(timePart, "yyyyMMdd_HHmmss", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out var parsedDate))
                    {
                        backupDate = parsedDate;
                    }
                }

                if (backupDate == DateTime.MinValue)
                {
                    try
                    {
                        backupDate = File.GetLastWriteTime(f);
                    }
                    catch
                    {
                        backupDate = DateTime.Now;
                    }
                }

                long size = 0;
                try
                {
                    size = new FileInfo(f).Length;
                }
                catch { }

                list.Add(new BackupFile 
                { 
                    FileName = fileName, 
                    FullPath = f, 
                    Date = backupDate,
                    SizeInBytes = size
                });
            }

            return list.OrderByDescending(b => b.Date).ToList();
        }

        public void PurgeBackups(int maxKeep)
        {
            var backups = GetBackups();
            if (backups.Count > maxKeep)
            {
                var toDelete = backups.Skip(maxKeep).ToList();
                foreach (var b in toDelete)
                {
                    if (File.Exists(b.FullPath))
                        File.Delete(b.FullPath);
                }
            }
        }

        public async Task CheckpointAsync()
        {
            await Init();
            if (_database != null)
            {
                try
                {
                    await _database.ExecuteAsync("PRAGMA wal_checkpoint(TRUNCATE);");
                }
                catch { }
            }
        }

        public async Task CloseConnectionAsync()
        {
            lock (_initLock)
            {
                _initTask = null;
            }

            if (_database != null)
            {
                try
                {
                    await _database.ExecuteAsync("PRAGMA wal_checkpoint(TRUNCATE);");
                }
                catch { }

                try
                {
                    await _database.CloseAsync();
                }
                catch { }

                _database = null;
            }
        }

        public async Task<int> VerifyDatabaseAsync()
        {
            await Init();
            if (_database == null)
                throw new InvalidOperationException("Connexion à la base de données impossible.");

            var scores = await _database.Table<Score>().ToListAsync();
            return scores.Count;
        }

        public async Task RestoreBackupAsync(string backupPath)
        {
            if (!File.Exists(backupPath))
                throw new FileNotFoundException("Fichier de sauvegarde introuvable.");

            await CloseConnectionAsync();

            File.Copy(backupPath, _databasePath, true);

            // Vérifier et réinitialiser la base
            await VerifyDatabaseAsync();
        }

        #region Favorite Stickers

        public async Task<List<FavoriteSticker>> GetFavoriteStickersAsync()
        {
            await Init();
            return await _database!.Table<FavoriteSticker>()
                                   .OrderBy(f => f.SortOrder)
                                   .ThenBy(f => f.Id)
                                   .ToListAsync();
        }

        public async Task<int> SaveFavoriteStickerAsync(FavoriteSticker sticker)
        {
            await Init();
            if (sticker.Id != 0)
                return await _database!.UpdateAsync(sticker);
            else
                return await _database!.InsertAsync(sticker);
        }

        public async Task SaveFavoriteStickersOrderAsync(IEnumerable<FavoriteSticker> stickers)
        {
            await Init();
            await _database!.UpdateAllAsync(stickers);
        }

        public async Task<int> DeleteFavoriteStickerAsync(FavoriteSticker sticker)
        {
            await Init();
            return await _database!.DeleteAsync(sticker);
        }

        #endregion

        #region Page Rotations

        public async Task<List<ScorePageRotation>> GetPageRotationsForScoreAsync(int scoreId)
        {
            await Init();
            return await _database!.Table<ScorePageRotation>()
                                   .Where(pr => pr.ScoreId == scoreId)
                                   .ToListAsync();
        }

        public async Task SavePageRotationAsync(int scoreId, int pageNumber, int rotation)
        {
            await Init();
            var existing = await _database!.Table<ScorePageRotation>()
                                            .Where(pr => pr.ScoreId == scoreId && pr.PageNumber == pageNumber)
                                            .FirstOrDefaultAsync();
            if (existing != null)
            {
                existing.Rotation = rotation;
                await _database.UpdateAsync(existing);
            }
            else
            {
                await _database.InsertAsync(new ScorePageRotation
                {
                    ScoreId = scoreId,
                    PageNumber = pageNumber,
                    Rotation = rotation
                });
            }
        }

        public async Task DeletePageRotationsForScoreAsync(int scoreId)
        {
            await Init();
            await _database!.Table<ScorePageRotation>().Where(pr => pr.ScoreId == scoreId).DeleteAsync();
        }

        #endregion

        #region Annotations

        public async Task<List<Annotation>> GetAnnotationsForScoreAsync(int scoreId)
        {
            await Init();
            return await _database!.Table<Annotation>()
                                  .Where(a => a.ScoreId == scoreId)
                                  .ToListAsync();
        }

        public async Task<int> SaveAnnotationAsync(Annotation annotation)
        {
            await Init();
            if (annotation.Id != 0)
            {
                return await _database!.UpdateAsync(annotation);
            }
            else
            {
                return await _database!.InsertAsync(annotation);
            }
        }

        public async Task<int> DeleteAnnotationAsync(Annotation annotation)
        {
            await Init();
            return await _database!.DeleteAsync(annotation);
        }

        public async Task<int> DeleteAllAnnotationsForScoreAsync(int scoreId)
        {
            await Init();
            return await _database!.Table<Annotation>().Where(a => a.ScoreId == scoreId).DeleteAsync();
        }

        #endregion

        #region Bookmarks / Marqueurs

        public async Task<List<ScoreBookmark>> GetBookmarksForScoreAsync(int scoreId)
        {
            await Init();
            return await _database!.Table<ScoreBookmark>()
                                  .Where(b => b.ScoreId == scoreId)
                                  .OrderBy(b => b.PageNumber)
                                  .ThenBy(b => b.Name)
                                  .ToListAsync();
        }

        public async Task<int> SaveBookmarkAsync(ScoreBookmark bookmark)
        {
            await Init();
            if (bookmark.Id != 0)
            {
                return await _database!.UpdateAsync(bookmark);
            }
            else
            {
                return await _database!.InsertAsync(bookmark);
            }
        }

        public async Task<int> DeleteBookmarkAsync(ScoreBookmark bookmark)
        {
            await Init();
            return await _database!.DeleteAsync(bookmark);
        }

        public async Task<int> DeleteAllBookmarksForScoreAsync(int scoreId)
        {
            await Init();
            return await _database!.Table<ScoreBookmark>().Where(b => b.ScoreId == scoreId).DeleteAsync();
        }

        #region Categories (Catégories / Répertoires)

        public async Task<List<string>> GetCategoriesAsync()
        {
            await Init();
            string defaultCategory = _settingsService.DefaultCategory;
            var categories = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            try
            {
                var dbCategories = await _database!.QueryAsync<Score>("SELECT DISTINCT Category FROM Score WHERE Category IS NOT NULL AND TRIM(Category) != ''");
                foreach (var s in dbCategories)
                {
                    if (!string.IsNullOrWhiteSpace(s.Category))
                    {
                        categories.Add(s.Category.Trim());
                    }
                }
            }
            catch { }

            try
            {
                string scoresRoot = _settingsService.ScoresRootDirectory;
                if (Directory.Exists(scoresRoot))
                {
                    var dirs = Directory.GetDirectories(scoresRoot);
                    foreach (var d in dirs)
                    {
                        var dirName = Path.GetFileName(d);
                        if (!string.IsNullOrWhiteSpace(dirName) && !dirName.StartsWith("."))
                        {
                            categories.Add(dirName.Trim());
                        }
                    }
                }
            }
            catch { }

            if (categories.Count == 0)
            {
                categories.Add(defaultCategory);
            }

            // Ordonner avec la catégorie par défaut en première position
            var list = categories.OrderBy(c => c.Equals(defaultCategory, StringComparison.OrdinalIgnoreCase) ? 0 : 1)
                                 .ThenBy(c => c, StringComparer.CurrentCultureIgnoreCase)
                                 .ToList();
            return list;
        }

        public async Task<bool> CreateCategoryAsync(string categoryName)
        {
            await Init();
            string clean = SanitizeCategoryName(categoryName);
            if (string.IsNullOrWhiteSpace(clean)) return false;

            try
            {
                string path = Path.Combine(_settingsService.ScoresRootDirectory, clean);
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> RenameCategoryAsync(string oldName, string newName)
        {
            await Init();
            if (string.IsNullOrWhiteSpace(oldName) || string.IsNullOrWhiteSpace(newName)) return false;
            string cleanOld = oldName.Trim();
            string cleanNew = SanitizeCategoryName(newName);
            if (string.Equals(cleanOld, cleanNew, StringComparison.OrdinalIgnoreCase)) return true;

            string defaultCategory = _settingsService.DefaultCategory;
            if (string.Equals(cleanOld, defaultCategory, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(cleanOld, "Default", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(cleanOld, "Général", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(cleanOld, "General", StringComparison.OrdinalIgnoreCase))
            {
                _settingsService.DefaultCategory = cleanNew;
            }

            try
            {
                string scoresRoot = _settingsService.ScoresRootDirectory;
                string oldDir = Path.Combine(scoresRoot, cleanOld);
                string newDir = Path.Combine(scoresRoot, cleanNew);

                if (!Directory.Exists(newDir))
                {
                    if (Directory.Exists(oldDir))
                    {
                        Directory.Move(oldDir, newDir);
                    }
                    else
                    {
                        Directory.CreateDirectory(newDir);
                    }
                }
                else if (Directory.Exists(oldDir))
                {
                    // Déplacer les fichiers de oldDir vers newDir
                    foreach (var file in Directory.GetFiles(oldDir))
                    {
                        string dest = Path.Combine(newDir, Path.GetFileName(file));
                        if (!File.Exists(dest)) File.Move(file, dest);
                    }
                    try { Directory.Delete(oldDir, true); } catch { }
                }

                // Mettre à jour en base de données
                var allScores = await _database!.Table<Score>().ToListAsync();
                foreach (var score in allScores)
                {
                    if (string.Equals(score.Category, cleanOld, StringComparison.OrdinalIgnoreCase))
                    {
                        score.Category = cleanNew;

                        // Mettre à jour FilePath et déplacer si nécessaire
                        if (!string.IsNullOrWhiteSpace(score.FilePath) && !Path.IsPathRooted(score.FilePath))
                        {
                            string norm = score.FilePath.Replace('\\', '/');
                            string oldFullPath = _settingsService.GetAbsolutePath(score.FilePath);

                            if (norm.StartsWith(cleanOld + "/", StringComparison.OrdinalIgnoreCase))
                            {
                                score.FilePath = cleanNew + norm.Substring(cleanOld.Length);
                            }
                            else if (!norm.Contains('/') && File.Exists(oldFullPath))
                            {
                                // Le fichier était directement à la racine de Scores/
                                string fileName = Path.GetFileName(oldFullPath);
                                string destPath = Path.Combine(newDir, fileName);
                                if (!File.Exists(destPath))
                                {
                                    File.Move(oldFullPath, destPath);
                                }
                                score.FilePath = $"{cleanNew}/{fileName}".Replace('\\', '/');
                            }
                        }

                        await _database.UpdateAsync(score);
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[DatabaseService] RenameCategoryAsync error: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> DeleteCategoryAsync(string categoryName, string? fallbackCategory = null)
        {
            await Init();
            if (string.IsNullOrWhiteSpace(categoryName)) return false;
            string cleanCat = categoryName.Trim();
            string defaultCat = _settingsService.DefaultCategory;
            string cleanFallback = string.IsNullOrWhiteSpace(fallbackCategory) ? defaultCat : fallbackCategory.Trim();

            if (string.Equals(cleanCat, defaultCat, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(cleanCat, "Default", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(cleanCat, "Général", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(cleanCat, "General", StringComparison.OrdinalIgnoreCase))
            {
                // Ne pas supprimer le dossier par défaut
                return false;
            }

            try
            {
                string scoresRoot = _settingsService.ScoresRootDirectory;
                string oldDir = Path.Combine(scoresRoot, cleanCat);
                string targetDir = Path.Combine(scoresRoot, cleanFallback);
                if (!Directory.Exists(targetDir)) Directory.CreateDirectory(targetDir);

                // Déplacer les partitions en base de données vers le dossier de secours
                var allScores = await _database!.Table<Score>().ToListAsync();
                foreach (var score in allScores)
                {
                    if (string.Equals(score.Category, cleanCat, StringComparison.OrdinalIgnoreCase))
                    {
                        score.Category = cleanFallback;

                        if (!string.IsNullOrWhiteSpace(score.FilePath) && !Path.IsPathRooted(score.FilePath))
                        {
                            string oldFullPath = _settingsService.GetAbsolutePath(score.FilePath);
                            if (File.Exists(oldFullPath))
                            {
                                string fileName = Path.GetFileName(oldFullPath);
                                string newFullPath = Path.Combine(targetDir, fileName);
                                if (File.Exists(newFullPath) && !string.Equals(oldFullPath, newFullPath, StringComparison.OrdinalIgnoreCase))
                                {
                                    string nameOnly = Path.GetFileNameWithoutExtension(fileName);
                                    string ext = Path.GetExtension(fileName);
                                    newFullPath = Path.Combine(targetDir, $"{nameOnly}_{DateTime.Now:yyyyMMddHHmmss}{ext}");
                                }
                                if (!File.Exists(newFullPath))
                                {
                                    File.Move(oldFullPath, newFullPath);
                                }
                                score.FilePath = _settingsService.GetRelativePath(newFullPath);
                            }
                        }

                        await _database.UpdateAsync(score);
                    }
                }

                // Supprimer le répertoire physique s'il existe
                if (Directory.Exists(oldDir))
                {
                    try { Directory.Delete(oldDir, true); } catch { }
                }

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[DatabaseService] DeleteCategoryAsync error: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Consolide et assainit l'arborescence physique des fichiers de partitions :
        /// Tout fichier situé directement à la racine de Scores/ ou hors de son sous-dossier de catégorie
        /// est déplacé physiquement dans Scores/{Category}/ et son chemin relatif est mis à jour en base.
        /// </summary>
        public async Task<int> ConsolidatePhysicalCategoriesAsync()
        {
            await Init();
            string scoresRoot = _settingsService.ScoresRootDirectory;
            if (!Directory.Exists(scoresRoot)) return 0;

            int movedCount = 0;
            var allScores = await _database!.Table<Score>().ToListAsync();
            string defaultCat = _settingsService.DefaultCategory;

            // 0. Si un ancien dossier physique 'Général', 'General' ou similaire existe, migrer ses fichiers vers Default/
            try
            {
                string[] oldGeneralDirNames = { "Général", "General", "Allgemein", "Generale", "Algemeen", "Ogólne", "Geral" };
                string defaultDirPath = Path.Combine(scoresRoot, defaultCat);
                if (!Directory.Exists(defaultDirPath)) Directory.CreateDirectory(defaultDirPath);

                foreach (var oldName in oldGeneralDirNames)
                {
                    string oldPath = Path.Combine(scoresRoot, oldName);
                    if (Directory.Exists(oldPath) && !string.Equals(oldPath, defaultDirPath, StringComparison.OrdinalIgnoreCase))
                    {
                        var files = Directory.GetFiles(oldPath);
                        foreach (var f in files)
                        {
                            string dest = Path.Combine(defaultDirPath, Path.GetFileName(f));
                            if (!File.Exists(dest))
                            {
                                File.Move(f, dest);
                            }
                        }
                        try { Directory.Delete(oldPath, true); } catch { }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[DatabaseService] Error migrating old general folders: {ex.Message}");
            }

            foreach (var score in allScores)
            {
                string cat = (string.IsNullOrWhiteSpace(score.Category) ||
                              string.Equals(score.Category, "Général", StringComparison.OrdinalIgnoreCase) ||
                              string.Equals(score.Category, "General", StringComparison.OrdinalIgnoreCase) ||
                              string.Equals(score.Category, "Allgemein", StringComparison.OrdinalIgnoreCase) ||
                              string.Equals(score.Category, "Generale", StringComparison.OrdinalIgnoreCase) ||
                              string.Equals(score.Category, "Algemeen", StringComparison.OrdinalIgnoreCase) ||
                              string.Equals(score.Category, "Ogólne", StringComparison.OrdinalIgnoreCase) ||
                              string.Equals(score.Category, "Geral", StringComparison.OrdinalIgnoreCase))
                              ? defaultCat : score.Category.Trim();

                if (score.Category != cat)
                {
                    score.Category = cat;
                }

                string targetDir = Path.Combine(scoresRoot, cat);
                if (!Directory.Exists(targetDir))
                {
                    Directory.CreateDirectory(targetDir);
                }

                if (string.IsNullOrWhiteSpace(score.FilePath)) continue;

                // Fichier stocké en relatif ou absolu
                string currentFullPath = _settingsService.GetAbsolutePath(score.FilePath);
                if (!File.Exists(currentFullPath)) continue;

                string fileName = Path.GetFileName(currentFullPath);
                string expectedRelativePath = $"{cat}/{fileName}".Replace('\\', '/');
                string expectedFullPath = Path.Combine(targetDir, fileName);

                // Si le fichier n'est pas déjà dans le bon dossier de catégorie
                if (!string.Equals(Path.GetFullPath(currentFullPath), Path.GetFullPath(expectedFullPath), StringComparison.OrdinalIgnoreCase))
                {
                    try
                    {
                        if (File.Exists(expectedFullPath))
                        {
                            string nameWithoutExt = Path.GetFileNameWithoutExtension(fileName);
                            string ext = Path.GetExtension(fileName);
                            int counter = 1;
                            while (File.Exists(expectedFullPath))
                            {
                                fileName = $"{nameWithoutExt}_{counter}{ext}";
                                expectedFullPath = Path.Combine(targetDir, fileName);
                                expectedRelativePath = $"{cat}/{fileName}".Replace('\\', '/');
                                counter++;
                            }
                        }

                        File.Move(currentFullPath, expectedFullPath);
                        score.FilePath = expectedRelativePath;
                        await _database.UpdateAsync(score);
                        movedCount++;
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"[DatabaseService] Error consolidating score '{score.Title}': {ex.Message}");
                    }
                }
                else if (score.FilePath != expectedRelativePath)
                {
                    score.FilePath = expectedRelativePath;
                    await _database.UpdateAsync(score);
                }
            }

            return movedCount;
        }

        public async Task<bool> MoveScoreToCategoryAsync(Score score, string newCategory)
        {
            await Init();
            if (score == null) return false;
            string cleanCat = string.IsNullOrWhiteSpace(newCategory) ? _settingsService.DefaultCategory : SanitizeCategoryName(newCategory);

            try
            {
                if (!score.IsExternal && !string.IsNullOrWhiteSpace(score.FilePath))
                {
                    string oldFullPath = _settingsService.GetAbsolutePath(score.FilePath);
                    if (File.Exists(oldFullPath))
                    {
                        string scoresRoot = _settingsService.ScoresRootDirectory;
                        string targetDir = Path.Combine(scoresRoot, cleanCat);
                        if (!Directory.Exists(targetDir)) Directory.CreateDirectory(targetDir);

                        string fileName = Path.GetFileName(oldFullPath);
                        string newFullPath = Path.Combine(targetDir, fileName);

                        if (!string.Equals(oldFullPath, newFullPath, StringComparison.OrdinalIgnoreCase))
                        {
                            if (File.Exists(newFullPath))
                            {
                                string nameOnly = Path.GetFileNameWithoutExtension(fileName);
                                string ext = Path.GetExtension(fileName);
                                newFullPath = Path.Combine(targetDir, $"{nameOnly}_{DateTime.Now:yyyyMMddHHmmss}{ext}");
                            }

                            File.Move(oldFullPath, newFullPath);
                            score.FilePath = _settingsService.GetRelativePath(newFullPath);
                        }
                    }
                }

                score.Category = cleanCat;
                await _database!.UpdateAsync(score);
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[DatabaseService] MoveScoreToCategoryAsync error: {ex.Message}");
                return false;
            }
        }

        private static string SanitizeCategoryName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return "Default";
            var invalidChars = Path.GetInvalidFileNameChars();
            var cleaned = new string(name.Trim().Where(c => !invalidChars.Contains(c) && c != '/' && c != '\\').ToArray());
            return string.IsNullOrWhiteSpace(cleaned) ? "Default" : cleaned;
        }

        #endregion

        #endregion
    }

    public class BackupFile
    {
        public string FileName { get; set; } = string.Empty;
        public string FullPath { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public long SizeInBytes { get; set; }
        public bool IsExternal { get; set; }
        public string DisplayDate => Date.ToString("dd/MM/yyyy HH:mm:ss");
        public string DisplaySize => SizeInBytes < 1024 * 1024 ? $"{SizeInBytes / 1024.0:F1} Ko" : $"{SizeInBytes / (1024.0 * 1024.0):F1} Mo";
    }
}
