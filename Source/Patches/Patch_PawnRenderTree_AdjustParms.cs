using HarmonyLib;
using Verse;

namespace HeadgearToggle.Patches;

// Takes back only the hair, beard and eye flags the pawn's headgear set, so other reasons to hide them still apply.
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
        if (parms.skipFlags == __state || pawn.apparel == null || HiddenHeadgear.ModeOf(pawn) != HeadgearMode.ShownWithHair)
        {
            return;
        }

        ulong mask = HairCover.Mask(pawn.apparel.WornApparel);
        parms.skipFlags = (parms.skipFlags & ~mask) | (__state & mask);
    }
}
