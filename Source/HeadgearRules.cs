using System.Collections.Generic;
using RimWorld;
using Verse;

namespace HeadgearToggle;

public static class HeadgearRules
{
    // Follows how the game picks the head or body render node, so a burka is body apparel. Neck-only items such as slave collars don't count.
    public static bool IsHeadgear(Apparel apparel)
    {
        ApparelProperties props = apparel.def.apparel;
        if (props.parentTagDef == PawnRenderNodeTagDefOf.ApparelBody || CoversOnlyNeck(props.bodyPartGroups))
        {
            return false;
        }

        ApparelLayerDef layer = props.LastLayer;
        return props.parentTagDef == PawnRenderNodeTagDefOf.ApparelHead || layer == ApparelLayerDefOf.Overhead || layer == ApparelLayerDefOf.EyeCover;
    }

    // The render skip flags only the worn headgear asks for, not ones other worn apparel also sets.
    public static ulong HeadgearOnlyFlags(List<Apparel> worn)
    {
        ulong headgear = 0;
        ulong other = 0;
        for (int i = 0; i < worn.Count; i++)
        {
            if (IsHeadgear(worn[i]))
            {
                headgear |= SkipFlags(worn[i].def.apparel);
            }
            else
            {
                other |= SkipFlags(worn[i].def.apparel);
            }
        }

        return headgear & ~other;
    }

    // Same rules as the game's PawnRenderTree.AdjustParms.
    private static ulong SkipFlags(ApparelProperties props)
    {
        ulong flags = 0;
        if (props.renderSkipFlags != null)
        {
            for (int i = 0; i < props.renderSkipFlags.Count; i++)
            {
                if (props.renderSkipFlags[i] != RenderSkipFlagDefOf.None)
                {
                    flags |= props.renderSkipFlags[i];
                }
            }

            return flags;
        }

        if (props.bodyPartGroups.Contains(BodyPartGroupDefOf.UpperHead))
        {
            flags |= RenderSkipFlagDefOf.Hair;
        }

        if (props.bodyPartGroups.Contains(BodyPartGroupDefOf.FullHead))
        {
            flags |= RenderSkipFlagDefOf.Hair | (ulong)RenderSkipFlagDefOf.Beard | RenderSkipFlagDefOf.Eyes;
        }

        return flags;
    }

    private static bool CoversOnlyNeck(List<BodyPartGroupDef> groups)
    {
        for (int i = 0; i < groups.Count; i++)
        {
            if (groups[i] != HeadgearDefOf.Neck)
            {
                return false;
            }
        }

        return groups.Count > 0;
    }
}
