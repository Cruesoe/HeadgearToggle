using Verse;

namespace HeadgearToggle;

public class HeadgearToggleSettings : ModSettings
{
    public HeadgearMode defaultMode = HeadgearMode.Shown;

    public override void ExposeData()
    {
        Scribe_Values.Look(ref defaultMode, "defaultMode", HeadgearMode.Shown);
    }
}
