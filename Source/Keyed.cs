using Verse;

namespace HeadgearToggle;

// Translated once per language, with the checkbox width measured in GameFont.Small.
public static class Keyed
{
    private const float CheckboxGap = 10f;

    private static LoadedLanguage? language;
    private static string hideHeadgear = string.Empty;
    private static string hideHeadgearTip = string.Empty;
    private static float checkboxWidth;

    public static string HideHeadgear
    {
        get
        {
            EnsureLanguage();
            return hideHeadgear;
        }
    }

    public static string HideHeadgearTip
    {
        get
        {
            EnsureLanguage();
            return hideHeadgearTip;
        }
    }

    public static float CheckboxWidth
    {
        get
        {
            EnsureLanguage();
            return checkboxWidth;
        }
    }

    private static void EnsureLanguage()
    {
        if (language == LanguageDatabase.activeLanguage)
        {
            return;
        }

        language = LanguageDatabase.activeLanguage;
        hideHeadgear = "HeadgearToggle_HideHeadgear".Translate();
        hideHeadgearTip = "HeadgearToggle_HideHeadgearTip".Translate();
        GameFont font = Text.Font;
        Text.Font = GameFont.Small;
        checkboxWidth = Text.CalcSize(hideHeadgear).x + CheckboxGap + Widgets.CheckboxSize;
        Text.Font = font;
    }
}
