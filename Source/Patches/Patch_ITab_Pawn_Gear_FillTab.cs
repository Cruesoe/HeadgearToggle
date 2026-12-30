using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace HeadgearToggle.Patches;

// A postfix still runs when another mod's prefix (Vanilla UI+) skips the base game's drawing.
[HarmonyPatch]
public static class Patch_ITab_Pawn_Gear_FillTab
{
    private const float Margin = 10f;
    private const float Top = 5f;
    private const float CloseButtonWidth = 26f;

    // Combat Extended swaps the Gear tab for its own subclass, which doesn't call the base method.
    private static readonly Type? CombatExtendedTab = AccessTools.TypeByName("CombatExtended.ITab_Inventory");

    public static IEnumerable<MethodBase> TargetMethods()
    {
        yield return AccessTools.DeclaredMethod(typeof(ITab_Pawn_Gear), "FillTab");
        if (CombatExtendedTab != null && AccessTools.DeclaredMethod(CombatExtendedTab, "FillTab") is { } fillTab)
        {
            yield return fillTab;
        }
    }

    public static void Postfix(ITab_Pawn_Gear __instance, Vector2 ___size)
    {
        Type type = __instance.GetType();
        bool combatExtended = type == CombatExtendedTab;
        if (HeadgearUi.TakeDrawnElsewhere() || !combatExtended && type != typeof(ITab_Pawn_Gear)
            || Find.Selector.SingleSelectedThing is not Pawn pawn || !HiddenHeadgear.CanToggle(pawn))
        {
            return;
        }

        Text.Font = GameFont.Small;
        float width = Keyed.ButtonWidth;

        // Combat Extended's first row starts higher and has its text on the left.
        float x = combatExtended ? ___size.x - CloseButtonWidth - Margin - width : Margin;
        HeadgearUi.TabButton(new Rect(x, Top, width, Text.LineHeight), pawn);
    }
}
