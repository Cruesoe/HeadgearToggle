using HarmonyLib;
using Verse;

namespace HeadgearToggle;

public class HeadgearToggleMod : Mod
{
    public HeadgearToggleMod(ModContentPack content) : base(content)
    {
        new Harmony(content.PackageId).PatchAll(typeof(HeadgearToggleMod).Assembly);
    }
}
