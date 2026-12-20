using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;
using Verse;

namespace HeadgearToggle;

public class HeadgearToggleMod : Mod
{
    public static HeadgearToggleSettings Settings { get; private set; } = new HeadgearToggleSettings();

    public HeadgearToggleMod(ModContentPack content) : base(content)
    {
        Settings = GetSettings<HeadgearToggleSettings>();
        new Harmony(content.PackageId).PatchAll(typeof(HeadgearToggleMod).Assembly);
        HookVanillaUiPlus();
    }

    public override string SettingsCategory() => Content.Name;

    public override void DoSettingsWindowContents(Rect inRect)
    {
        Listing_Standard listing = new Listing_Standard();
        listing.Begin(inRect);
        listing.Label(Keyed.Get("HeadgearToggle_DefaultMode"), tooltip: Keyed.Get("HeadgearToggle_DefaultModeTip"));
        foreach (HeadgearMode mode in Keyed.Modes)
        {
            if (listing.RadioButton(Keyed.ModeLabel(mode), Settings.defaultMode == mode, 12f, Keyed.ModeTip(mode)) && Settings.defaultMode != mode)
            {
                Settings.defaultMode = mode;
                HiddenHeadgear.RedrawColonists();
            }
        }

        listing.End();
    }

    // Vanilla UI+ draws its own paper doll in the Gear tab and takes extra controls through these hooks.
    private static void HookVanillaUiPlus()
    {
        Type? hooks = AccessTools.TypeByName("VanillaUIPlus.GearDollHooks");
        if (hooks == null)
        {
            return;
        }

        AccessTools.Method(hooks, "AddPortraitButton")?.Invoke(null, new object[] { new Action<Pawn, Rect>(HeadgearUi.PortraitButton) });
        AccessTools.Method(hooks, "AddItemMenuOptions", new[] { typeof(Func<Pawn, Thing, IEnumerable<FloatMenuOption>>) })
            ?.Invoke(null, new object[] { new Func<Pawn, Thing, IEnumerable<FloatMenuOption>>(HeadgearUi.ItemMenuOptions) });
        AccessTools.Method(hooks, "AddItemBadge")?.Invoke(null, new object[] { new Func<Pawn, Thing, Texture2D?>(HeadgearUi.ItemBadge) });
    }
}
