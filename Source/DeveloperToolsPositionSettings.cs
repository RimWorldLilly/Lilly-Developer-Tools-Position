using UnityEngine;
using Verse;

namespace Lilly.DeveloperToolsPosition;

/// <summary>
/// Persistent offsets for the vanilla developer toolbar.
/// Values are percentages of the current UI screen dimensions.
/// </summary>
public sealed class DeveloperToolsPositionSettings : ModSettings
{
    public const float MinimumHorizontalOffset = -50f;
    public const float MaximumHorizontalOffset = 50f;
    public const float MinimumVerticalOffset = 0f;
    public const float MaximumVerticalOffset = 100f;

    public float HorizontalOffsetPercent;
    public float VerticalOffsetPercent;

    public override void ExposeData()
    {
        Scribe_Values.Look(ref HorizontalOffsetPercent, "horizontalOffsetPercent", 0f);
        Scribe_Values.Look(ref VerticalOffsetPercent, "verticalOffsetPercent", 0f);

        if (Scribe.mode == LoadSaveMode.PostLoadInit)
        {
            ClampValues();
        }
    }

    public void ClampValues()
    {
        HorizontalOffsetPercent = Mathf.Clamp(
            HorizontalOffsetPercent,
            MinimumHorizontalOffset,
            MaximumHorizontalOffset);
        VerticalOffsetPercent = Mathf.Clamp(
            VerticalOffsetPercent,
            MinimumVerticalOffset,
            MaximumVerticalOffset);
    }

    public void ResetToDefault()
    {
        HorizontalOffsetPercent = 0f;
        VerticalOffsetPercent = 0f;
    }
}
