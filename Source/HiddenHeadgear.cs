using System.Collections.Generic;
using RimWorld;
using Verse;

namespace HeadgearToggle;

// Game lifetime: a new instance is made for every new or loaded game. The class name is saved in games, so it stays.
public class HiddenHeadgear : GameComponent
{
    public static HiddenHeadgear? Current { get; private set; }

    // Saved as "pawns" since the first version, which only hid headgear.
    private HashSet<Pawn> hidden = new HashSet<Pawn>();
    private HashSet<Pawn> withHair = new HashSet<Pawn>();
    private HashSet<Pawn> shown = new HashSet<Pawn>();
    private HashSet<Pawn> hiddenUnlessDrafted = new HashSet<Pawn>();

    public HiddenHeadgear(Game game)
    {
        Current = this;
    }

    public static void Forget() => Current = null;

    public static bool CanToggle(Pawn pawn) => pawn.RaceProps.Humanlike && !pawn.Dead && pawn.Faction == Faction.OfPlayer;

    // Read while pawns draw, so it allocates nothing.
    public static HeadgearMode ModeOf(Pawn pawn)
    {
        HiddenHeadgear? current = Current;
        if (current == null || !pawn.RaceProps.Humanlike || pawn.Faction != Faction.OfPlayerSilentFail)
        {
            return HeadgearMode.Shown;
        }

        if (current.hidden.Contains(pawn))
        {
            return HeadgearMode.Hidden;
        }

        if (current.withHair.Contains(pawn))
        {
            return HeadgearMode.ShownWithHair;
        }

        if (current.hiddenUnlessDrafted.Contains(pawn))
        {
            return HeadgearMode.HiddenUnlessDrafted;
        }

        return current.shown.Contains(pawn) ? HeadgearMode.Shown : HeadgearToggleMod.Settings.defaultMode;
    }

    // How the headgear is drawn right now: never HiddenUnlessDrafted.
    public static HeadgearMode DrawnModeOf(Pawn pawn)
    {
        HeadgearMode mode = ModeOf(pawn);
        if (mode != HeadgearMode.HiddenUnlessDrafted)
        {
            return mode;
        }

        return pawn.Drafted ? HeadgearMode.Shown : HeadgearMode.Hidden;
    }

    public static void SetMode(Pawn pawn, HeadgearMode mode)
    {
        HiddenHeadgear? current = Current;
        if (current == null || ModeOf(pawn) == mode && current.HasOwnMode(pawn))
        {
            return;
        }

        current.hidden.Remove(pawn);
        current.withHair.Remove(pawn);
        current.shown.Remove(pawn);
        current.hiddenUnlessDrafted.Remove(pawn);
        current.SetFor(mode).Add(pawn);
        pawn.Drawer.renderer.SetAllGraphicsDirty();
    }

    public static void RedrawColonists()
    {
        if (Current == null)
        {
            return;
        }

        foreach (Pawn pawn in PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_OfPlayerFaction.ToArray())
        {
            if (pawn.RaceProps.Humanlike)
            {
                pawn.Drawer.renderer.SetAllGraphicsDirty();
            }
        }
    }

    private bool HasOwnMode(Pawn pawn) => hidden.Contains(pawn) || withHair.Contains(pawn) || shown.Contains(pawn) || hiddenUnlessDrafted.Contains(pawn);

    private HashSet<Pawn> SetFor(HeadgearMode mode) => mode switch
    {
        HeadgearMode.Hidden => hidden,
        HeadgearMode.ShownWithHair => withHair,
        HeadgearMode.HiddenUnlessDrafted => hiddenUnlessDrafted,
        _ => shown,
    };

    public override void ExposeData()
    {
        Look(ref hidden, "pawns");
        Look(ref withHair, "withHair");
        Look(ref shown, "shown");
        Look(ref hiddenUnlessDrafted, "hiddenUnlessDrafted");
    }

    private static void Look(ref HashSet<Pawn> pawns, string label)
    {
        if (Scribe.mode == LoadSaveMode.Saving)
        {
            // Dead pawns count as destroyed; one with a corpse can be resurrected.
            pawns.RemoveWhere(pawn => pawn.Discarded || pawn.Destroyed && pawn.Corpse == null);
        }

        Scribe_Collections.Look(ref pawns, true, label, LookMode.Reference);
        if (Scribe.mode == LoadSaveMode.PostLoadInit)
        {
            pawns ??= new HashSet<Pawn>();
            pawns.RemoveWhere(pawn => pawn == null);
        }
    }
}
