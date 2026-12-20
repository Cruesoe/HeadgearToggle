using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace HeadgearToggle.Patches;

// A postfix still runs when another mod's prefix (Vanilla UI+) skips the base game's drawing.
[HarmonyPatch(typeof(ITab_Pawn_Gear), "FillTab")]
public static class Patch_ITab_Pawn_Gear_FillTab
{
    private const float Left = 10f;
    private const float Top = 5f;

    public static void Postfix(ITab_Pawn_Gear __instance)
    {
        if (__instance.GetType() != typeof(ITab_Pawn_Gear) || Find.Selector.SingleSelectedThing is not Pawn pawn || !HiddenHeadgear.CanToggle(pawn))
        {
            return;
        }

        Text.Font = GameFont.Small;
        Rect rect = new Rect(Left, Top, Keyed.CheckboxWidth, Text.LineHeight);
        bool hidden = HiddenHeadgear.IsHidden(pawn);
        bool wanted = hidden;
        Widgets.CheckboxLabeled(rect, Keyed.HideHeadgear, ref wanted);
        TooltipHandler.TipRegion(rect, Keyed.HideHeadgearTip);
        if (wanted != hidden)
        {
            HiddenHeadgear.SetHidden(pawn, wanted);
        }
    }
}
