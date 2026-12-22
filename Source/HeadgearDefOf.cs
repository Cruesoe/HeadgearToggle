using RimWorld;
using Verse;

namespace HeadgearToggle;

[DefOf]
public static class HeadgearDefOf
{
    public static BodyPartGroupDef Neck = null!;

    static HeadgearDefOf()
    {
        DefOfHelper.EnsureInitializedInCtor(typeof(HeadgearDefOf));
    }
}
