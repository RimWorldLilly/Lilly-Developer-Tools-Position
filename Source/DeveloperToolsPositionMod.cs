using System.Reflection;
using HarmonyLib;
using UnityEngine;
using Verse;

namespace Lilly.DeveloperToolsPosition;

/// <summary>
/// Loads this mod's settings and applies the Harmony patches.
/// </summary>
public sealed class DeveloperToolsPositionMod : Mod
{
    private readonly DeveloperToolsPositionSettings settings;

    public static DeveloperToolsPositionSettings CurrentSettings { get; private set; }

    public DeveloperToolsPositionMod(ModContentPack content) : base(content)
    {
        settings = GetSettings<DeveloperToolsPositionSettings>();
        CurrentSettings = settings;

        var harmony = new Harmony("Lilly.DeveloperToolsPosition");
        harmony.PatchAll(Assembly.GetExecutingAssembly());
    }

    public override string SettingsCategory()
    {
        return "LillyDevToolsPosition_SettingsCategory".Translate();
    }

    public override void DoSettingsWindowContents(Rect inRect)
    {
        var listing = new Listing_Standard();
        listing.Begin(inRect);

        listing.Label("LillyDevToolsPosition_HorizontalLabel".Translate(settings.HorizontalOffsetPercent.ToString("0")));
        settings.HorizontalOffsetPercent = Mathf.Round(listing.Slider(
            settings.HorizontalOffsetPercent,
            DeveloperToolsPositionSettings.MinimumHorizontalOffset,
            DeveloperToolsPositionSettings.MaximumHorizontalOffset));
        listing.Gap(8f);

        listing.Label("LillyDevToolsPosition_VerticalLabel".Translate(settings.VerticalOffsetPercent.ToString("0")));
        settings.VerticalOffsetPercent = Mathf.Round(listing.Slider(
            settings.VerticalOffsetPercent,
            DeveloperToolsPositionSettings.MinimumVerticalOffset,
            DeveloperToolsPositionSettings.MaximumVerticalOffset));
        listing.Gap(12f);

        listing.Label("LillyDevToolsPosition_Explanation".Translate());
        listing.Gap(8f);

        if (listing.ButtonText("LillyDevToolsPosition_ResetButton".Translate()))
        {
            settings.ResetToDefault();
        }

        listing.End();
    }
}
