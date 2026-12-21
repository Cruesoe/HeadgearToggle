using HarmonyLib;
using Verse.Profile;

namespace HeadgearToggle.Patches;

// The base game calls this when a game is unloaded.
[HarmonyPatch(typeof(MemoryUtility), nameof(MemoryUtility.ClearAllMapsAndWorld))]
public static class Patch_MemoryUtility_ClearAllMapsAndWorld
{
    public static void Postfix() => HiddenHeadgear.Forget();
}
