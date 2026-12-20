using System.Collections.Generic;
using RimWorld;
using Verse;

namespace HeadgearToggle;

// Game lifetime: a new instance is made for every new or loaded game.
public class HiddenHeadgear : GameComponent
{
    public static HiddenHeadgear? Current { get; private set; }

    private HashSet<Pawn> pawns = new HashSet<Pawn>();

    public HiddenHeadgear(Game game)
    {
        Current = this;
    }

    public static bool CanToggle(Pawn pawn) => pawn.RaceProps.Humanlike && !pawn.Dead && pawn.Faction == Faction.OfPlayer;

    public static bool IsHidden(Pawn pawn)
    {
        HiddenHeadgear? current = Current;
        return current != null && current.pawns.Count > 0 && current.pawns.Contains(pawn) && pawn.Faction == Faction.OfPlayerSilentFail;
    }

    public static void SetHidden(Pawn pawn, bool hidden)
    {
        HiddenHeadgear? current = Current;
        if (current == null)
        {
            return;
        }

        bool changed = hidden ? current.pawns.Add(pawn) : current.pawns.Remove(pawn);
        if (changed)
        {
            pawn.Drawer.renderer.SetAllGraphicsDirty();
        }
    }

    public override void ExposeData()
    {
        if (Scribe.mode == LoadSaveMode.Saving)
        {
            pawns.RemoveWhere(pawn => pawn.Discarded || pawn.Destroyed);
        }

        Scribe_Collections.Look(ref pawns, "pawns", LookMode.Reference);
        if (Scribe.mode == LoadSaveMode.PostLoadInit)
        {
            pawns ??= new HashSet<Pawn>();
            pawns.RemoveWhere(pawn => pawn == null);
        }
    }
}
