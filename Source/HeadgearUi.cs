using System;
using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace HeadgearToggle;

public static class HeadgearUi
{
    private const float BadgeSize = 12f;

    private static readonly Color ButtonFill = new Color(0f, 0f, 0f, 0.55f);
    private static readonly Color ButtonBorder = new Color(1f, 1f, 1f, 0.25f);

    // Combat Extended swaps the Gear tab for its own subclass, which doesn't call the base method.
    public static readonly Type? CombatExtendedTab = AccessTools.TypeByName("CombatExtended.ITab_Inventory");

    // Session lifetime: hair styles are defs.
    private static readonly Dictionary<HairDef, Texture2D> HairIcons = new Dictionary<HairDef, Texture2D>();

    // Set when Vanilla UI+'s doll or UI Rethemed's title bar drew the button, so the Gear tab's own button is left out of that event.
    private static bool drawnElsewhere;

    public static void MarkDrawnElsewhere() => drawnElsewhere = true;

    public static bool TakeDrawnElsewhere()
    {
        bool drawn = drawnElsewhere;
        drawnElsewhere = false;
        return drawn;
    }

    public static bool IsGearTab(Type? type) => type != null && (type == typeof(ITab_Pawn_Gear) || type == CombatExtendedTab);

    public static void TabButton(Rect rect, Pawn pawn)
    {
        HeadgearMode mode = HiddenHeadgear.ModeOf(pawn);
        TooltipHandler.TipRegion(rect, Keyed.Tip(mode));
        if (Widgets.ButtonText(rect, Keyed.ButtonLabel(mode)))
        {
            OpenMenu(pawn);
        }
    }

    public static void PortraitButton(Pawn pawn, Rect rect)
    {
        MarkDrawnElsewhere();
        if (!HiddenHeadgear.CanToggle(pawn))
        {
            return;
        }

        HeadgearMode mode = HiddenHeadgear.ModeOf(pawn);
        HeadgearMode drawn = HiddenHeadgear.DrawnModeOf(pawn);
        Widgets.DrawBoxSolid(rect, ButtonFill);
        GUI.color = ButtonBorder;
        Widgets.DrawBox(rect);
        GUI.color = Color.white;
        Rect icon = rect.ContractedBy(3f);
        Apparel? hat = WornHeadgear(pawn);
        if (hat != null)
        {
            Widgets.ThingIcon(icon, hat, drawn == HeadgearMode.Hidden ? 0.35f : 1f);
        }
        else if (HairIcon(pawn) is { } hair)
        {
            GUI.DrawTexture(icon, hair);
        }

        if (Badge(pawn, drawn) is { } badge)
        {
            GUI.DrawTexture(new Rect(rect.xMax - BadgeSize - 1f, rect.yMax - BadgeSize - 1f, BadgeSize, BadgeSize), badge);
        }

        Widgets.DrawHighlightIfMouseover(rect);
        TooltipHandler.TipRegion(rect, Keyed.Tip(mode));
        if (Widgets.ButtonInvisible(rect))
        {
            SoundDefOf.Tick_High.PlayOneShotOnCamera();
            OpenMenu(pawn);
        }
    }

    public static IEnumerable<FloatMenuOption> ItemMenuOptions(Pawn pawn, Thing thing)
    {
        if (thing is Apparel apparel && HiddenHeadgear.CanToggle(pawn) && IsWornHeadgear(pawn, apparel))
        {
            return Options(pawn);
        }

        return Array.Empty<FloatMenuOption>();
    }

    public static Texture2D? ItemBadge(Pawn pawn, Thing thing)
    {
        return thing is Apparel apparel && IsWornHeadgear(pawn, apparel) ? Badge(pawn, HiddenHeadgear.DrawnModeOf(pawn)) : null;
    }

    private static void OpenMenu(Pawn pawn) => Find.WindowStack.Add(new FloatMenu(Options(pawn)));

    private static List<FloatMenuOption> Options(Pawn pawn)
    {
        List<FloatMenuOption> options = new List<FloatMenuOption>();
        foreach (HeadgearMode mode in Keyed.Modes)
        {
            options.Add(new FloatMenuOption(Keyed.ButtonLabel(mode), () => HiddenHeadgear.SetMode(pawn, mode)));
        }

        return options;
    }

    private static Texture2D? Badge(Pawn pawn, HeadgearMode mode) => mode switch
    {
        HeadgearMode.Hidden => Widgets.CheckboxOffTex,
        HeadgearMode.ShownWithHair => HairIcon(pawn),
        _ => null,
    };

    private static Texture2D? HairIcon(Pawn pawn)
    {
        HairDef? hair = pawn.story?.hairDef;
        if (hair == null || hair.noGraphic)
        {
            return null;
        }

        if (!HairIcons.TryGetValue(hair, out Texture2D? icon))
        {
            icon = hair.Icon;
            HairIcons[hair] = icon;
        }

        return icon;
    }

    private static Apparel? WornHeadgear(Pawn pawn)
    {
        List<Apparel>? worn = pawn.apparel?.WornApparel;
        if (worn == null)
        {
            return null;
        }

        for (int i = 0; i < worn.Count; i++)
        {
            if (HeadgearRules.IsHeadgear(worn[i]))
            {
                return worn[i];
            }
        }

        return null;
    }

    private static bool IsWornHeadgear(Pawn pawn, Apparel apparel)
    {
        return HeadgearRules.IsHeadgear(apparel) && pawn.apparel != null && pawn.apparel.WornApparel.Contains(apparel);
    }
}
