using System.Collections.Generic;
using RimWorld;
using Verse;

namespace HeadgearToggle;

// The base game hides hair under anything on the upper head, and hair, beard and eyes under anything on the full head.
public static class HairCover
{
    public static bool IsHeadgear(Apparel apparel)
    {
        List<BodyPartGroupDef> groups = apparel.def.apparel.bodyPartGroups;
        return groups.Contains(BodyPartGroupDefOf.UpperHead) || groups.Contains(BodyPartGroupDefOf.FullHead);
    }

    public static ulong Mask(List<Apparel> worn)
    {
        ulong mask = 0;
        for (int i = 0; i < worn.Count; i++)
        {
            List<BodyPartGroupDef> groups = worn[i].def.apparel.bodyPartGroups;
            if (groups.Contains(BodyPartGroupDefOf.FullHead))
            {
                mask |= RenderSkipFlagDefOf.Hair | (ulong)RenderSkipFlagDefOf.Beard | RenderSkipFlagDefOf.Eyes;
            }
            else if (groups.Contains(BodyPartGroupDefOf.UpperHead))
            {
                mask |= RenderSkipFlagDefOf.Hair;
            }
        }

        return mask;
    }
}
