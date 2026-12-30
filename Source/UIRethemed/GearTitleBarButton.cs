using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using HeadgearToggle;
using RimWorld;
using UIRethemed.Core;
using UnityEngine;
using Verse;

namespace HeadgearToggleUIRethemed;

// The headgear button beside the settings gear on UI Rethemed - Inspector Tabs' Gear tab. If this part fails, the Gear tab's own button shows instead.
[StaticConstructorOnStartup]
public static class GearTitleBarButton
{
    private const float TitleBarHeight = 30f;

    private static readonly Texture2D Icon = CoreWidgets.Icon("hard-hat");

    private static bool failed;

    static GearTitleBarButton()
    {
        Type? widgets = AccessTools.TypeByName("UIRethemed.InspectorTabs.InspectorTabsWidgets");
        MethodInfo? headerButtons = widgets == null ? null : AccessTools.Method(widgets, "HeaderButtons", new[] { typeof(Vector2), typeof(bool) });
        if (headerButtons != null)
        {
            new Harmony("cruesoe.headgeartoggle.uirethemed").Patch(headerButtons, postfix: new HarmonyMethod(typeof(GearTitleBarButton), nameof(Postfix)));
        }
    }

    // Runs for every themed tab; __1 is whether the settings gear is shown.
    private static void Postfix(Vector2 __0, bool __1)
    {
        if (failed || (MainButtonDefOf.Inspect.TabWindow as MainTabWindow_Inspect)?.OpenTabType != typeof(ITab_Pawn_Gear)
            || Find.Selector.SingleSelectedThing is not Pawn pawn || !HiddenHeadgear.CanToggle(pawn))
        {
            return;
        }

        try
        {
            HeadgearMode mode = HiddenHeadgear.ModeOf(pawn);
            Rect slot = CoreWidgets.HeaderSlot(new Rect(0f, 0f, __0.x, TitleBarHeight), __1 ? 2 : 1);
            HeadgearUi.MarkDrawnElsewhere();
            if (CoreWidgets.HeaderTool(slot, Icon, Keyed.ButtonLabel(mode), Keyed.TipBody(mode)))
            {
                Failsafe.Later(() => Find.WindowStack.Add(new ChoiceMenu(pawn.LabelShortCap, Icon, () => Choices(pawn))));
            }
        }
        catch (Exception exception)
        {
            failed = true;
            Log.Warning($"[Headgear Toggle] The button on UI Rethemed's Gear tab failed and is off until restart.\n{exception}");
        }
    }

    private static List<ChoiceSection> Choices(Pawn pawn)
    {
        HeadgearMode current = HiddenHeadgear.ModeOf(pawn);
        ChoiceSection section = new ChoiceSection();
        foreach (HeadgearMode mode in Keyed.Modes)
        {
            section.items.Add(new ChoiceItem
            {
                label = Keyed.ModeLabel(mode),
                tip = Keyed.ModeTip(mode),
                on = mode == current,
                action = () => HiddenHeadgear.SetMode(pawn, mode),
            });
        }

        return new List<ChoiceSection> { section };
    }
}
