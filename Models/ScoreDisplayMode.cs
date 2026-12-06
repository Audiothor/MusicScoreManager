namespace MusicScoreManager.Models;

/// <summary>
/// Modes d'affichage visuel des partitions dans le visualiseur.
/// </summary>
public enum ScoreDisplayMode
{
    Normal = 0,
    SoftPaper = 1,
    Sepia = 2,
    NightInverted = 3,
    NightAmber = 4
}

public static class ScoreDisplayModeHelper
{
    public static readonly ScoreDisplayMode[] AllModes =
    {
        ScoreDisplayMode.Normal,
        ScoreDisplayMode.SoftPaper,
        ScoreDisplayMode.Sepia,
        ScoreDisplayMode.NightInverted,
        ScoreDisplayMode.NightAmber
    };

    public static string GetDisplayName(ScoreDisplayMode mode)
    {
        var loc = Services.LocalizationService.Instance;
        return mode switch
        {
            ScoreDisplayMode.Normal => loc.GetString("Score_DisplayMode_Normal", "Normal (Blanc d'origine)"),
            ScoreDisplayMode.SoftPaper => loc.GetString("Score_DisplayMode_SoftPaper", "Papier doux (Anti-éblouissement)"),
            ScoreDisplayMode.Sepia => loc.GetString("Score_DisplayMode_Sepia", "Papier Sépia / Crème"),
            ScoreDisplayMode.NightInverted => loc.GetString("Score_DisplayMode_NightInverted", "Nuit (Inversé noir & blanc)"),
            ScoreDisplayMode.NightAmber => loc.GetString("Score_DisplayMode_NightAmber", "Nuit Ambre (Fosse d'orchestre)"),
            _ => mode.ToString()
        };
    }

    public static bool IsNightMode(ScoreDisplayMode mode)
        => mode == ScoreDisplayMode.NightInverted || mode == ScoreDisplayMode.NightAmber;

    public static ScoreDisplayMode ParseOrDefault(string? value, ScoreDisplayMode fallback = ScoreDisplayMode.Normal)
    {
        if (!string.IsNullOrWhiteSpace(value) && Enum.TryParse<ScoreDisplayMode>(value, true, out var parsed))
        {
            return parsed;
        }
        return fallback;
    }
}
