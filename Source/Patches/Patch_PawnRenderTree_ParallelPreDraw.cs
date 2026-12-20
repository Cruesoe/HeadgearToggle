using HarmonyLib;
using Verse;

namespace HeadgearToggle.Patches;

// Without the Headgear flag the game neither draws head apparel nor hides the hair under it.
[HarmonyPatch(typeof(PawnRenderTree), nameof(PawnRenderTree.ParallelPreDraw))]
public static class Patch_PawnRenderTree_ParallelPreDraw
{
    public static void Prefix(ref PawnDrawParms parms)
    {
        if (parms.pawn != null && !parms.flags.FlagSet(PawnRenderFlags.StylingStation) && HiddenHeadgear.ModeOf(parms.pawn) == HeadgearMode.Hidden)
        {
            parms.flags &= ~PawnRenderFlags.Headgear;
        }
    }
}
