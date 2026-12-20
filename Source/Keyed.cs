using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace HeadgearToggle;

// Translated once per language; widths are measured in GameFont.Small.
public static class Keyed
{
    private const float ButtonPadding = 20f;

    public static readonly HeadgearMode[] Modes = { HeadgearMode.Shown, HeadgearMode.ShownWithHair, HeadgearMode.Hidden };

    private static readonly string[] ModeKeys = { "HeadgearToggle_Shown", "HeadgearToggle_ShownWithHair", "HeadgearToggle_Hidden" };
    private static readonly Dictionary<string, string> Cache = new Dictionary<string, string>();
    private static readonly string[] ButtonLabels = new string[Modes.Length];
    private static readonly string[] Tips = new string[Modes.Length];

    private static LoadedLanguage? language;
    private static float buttonWidth;

    public static string Get(string key)
    {
        EnsureLanguage();
        if (!Cache.TryGetValue(key, out string? text))
        {
            text = key.Translate();
            Cache[key] = text;
        }

        return text;
    }

    public static string ModeLabel(HeadgearMode mode) => Get(ModeKeys[(int)mode]);

    public static string ModeTip(HeadgearMode mode) => Get(ModeKeys[(int)mode] + "Tip");

    public static string ButtonLabel(HeadgearMode mode)
    {
        EnsureLanguage();
        return ButtonLabels[(int)mode];
    }

    // The mode, what it does, that the headgear is still worn, and how to change it.
    public static string Tip(HeadgearMode mode)
    {
        EnsureLanguage();
        return Tips[(int)mode];
    }

    public static float ButtonWidth
    {
        get
        {
            EnsureLanguage();
            return buttonWidth;
        }
    }

    private static void EnsureLanguage()
    {
        if (language == LanguageDatabase.activeLanguage)
        {
            return;
        }

        language = LanguageDatabase.activeLanguage;
        Cache.Clear();
        GameFont font = Text.Font;
        Text.Font = GameFont.Small;
        buttonWidth = 0f;
        foreach (HeadgearMode mode in Modes)
        {
            int i = (int)mode;
            ButtonLabels[i] = "HeadgearToggle_Button".Translate(Get(ModeKeys[i]));
            Tips[i] = ButtonLabels[i] + "\n\n" + Get(ModeKeys[i] + "Tip") + "\n\n" + Get("HeadgearToggle_StillWornTip") + "\n\n"
                + Get("HeadgearToggle_ClickTip").Colorize(ColoredText.SubtleGrayColor);
            buttonWidth = Mathf.Max(buttonWidth, Text.CalcSize(ButtonLabels[i]).x + ButtonPadding);
        }

        Text.Font = font;
    }
}
