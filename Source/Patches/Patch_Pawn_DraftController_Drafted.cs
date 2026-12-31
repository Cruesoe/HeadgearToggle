using HarmonyLib;
using RimWorld;

namespace HeadgearToggle.Patches;

// Redraws a colonist whose headgear shows only while drafted.
[HarmonyPatch(typeof(Pawn_DraftController), nameof(Pawn_DraftController.Drafted), MethodType.Setter)]
public static class Patch_Pawn_DraftController_Drafted
{
    public static void Prefix(Pawn_DraftController __instance, out bool __state)
    {
        __state = __instance.Drafted;
    }

    public static void Postfix(Pawn_DraftController __instance, bool __state)
    {
        if (__instance.Drafted != __state && HiddenHeadgear.ModeOf(__instance.pawn) == HeadgearMode.HiddenUnlessDrafted)
        {
            __instance.pawn.Drawer.renderer.SetAllGraphicsDirty();
        }
    }
}
