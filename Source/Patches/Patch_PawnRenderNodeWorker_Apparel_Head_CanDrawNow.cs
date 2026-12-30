using HarmonyLib;
using Verse;

namespace HeadgearToggle.Patches;

[HarmonyPatch(typeof(PawnRenderNodeWorker_Apparel_Head), nameof(PawnRenderNodeWorker_Apparel_Head.CanDrawNow))]
public static class Patch_PawnRenderNodeWorker_Apparel_Head_CanDrawNow
{
    public static void Postfix(PawnRenderNode n, PawnDrawParms parms, ref bool __result)
    {
        if (__result && n.apparel != null && parms.pawn != null && !parms.flags.FlagSet(PawnRenderFlags.StylingStation)
            && HiddenHeadgear.DrawnModeOf(parms.pawn) == HeadgearMode.Hidden && HeadgearRules.IsHeadgear(n.apparel))
        {
            __result = false;
        }
    }
}
