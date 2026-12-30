using HarmonyLib;
using RimWorld;
using Verse;

namespace HeadgearToggle.Patches;

// Takes back only the flags the pawn's headgear set, so other reasons to hide hair, beard or eyes still apply.
[HarmonyPatch(typeof(PawnRenderTree), "AdjustParms")]
public static class Patch_PawnRenderTree_AdjustParms
{
    public static void Prefix(ref PawnDrawParms parms, out ulong __state)
    {
        __state = parms.skipFlags;
    }

    public static void Postfix(PawnRenderTree __instance, ref PawnDrawParms parms, ulong __state)
    {
        Pawn pawn = __instance.pawn;
        if (parms.skipFlags == __state || pawn.apparel == null)
        {
            return;
        }

        HeadgearMode mode = HiddenHeadgear.DrawnModeOf(pawn);
        if (mode == HeadgearMode.Shown || mode == HeadgearMode.Hidden && parms.flags.FlagSet(PawnRenderFlags.StylingStation))
        {
            return;
        }

        ulong restore = HeadgearRules.HeadgearOnlyFlags(pawn.apparel.WornApparel);
        if (mode == HeadgearMode.ShownWithHair)
        {
            restore &= RenderSkipFlagDefOf.Hair | (ulong)RenderSkipFlagDefOf.Beard | RenderSkipFlagDefOf.Eyes;
        }

        parms.skipFlags &= ~restore | __state;
    }
}
