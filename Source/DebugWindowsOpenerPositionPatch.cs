using HarmonyLib;
using UnityEngine;
using Verse;

namespace Lilly.DeveloperToolsPosition;

/// <summary>
/// Moves only the vanilla developer toolbar's immediate window.
/// Patching ImmediateWindow's Rect moves both its rendering position and
/// the WindowStack hit-test/input area together.
/// </summary>
[HarmonyPatch(typeof(WindowStack), nameof(WindowStack.ImmediateWindow))]
internal static class DebugWindowsOpenerPositionPatch
{
    // This is the ID passed by Verse.DebugWindowsOpener.DevToolStarterOnGUI().
    private const int DeveloperToolbarWindowId = 1593759361;

    [HarmonyPrefix]
    private static void Prefix(int ID, ref Rect rect)
    {
        if (ID != DeveloperToolbarWindowId)
        {
            return;
        }

        DeveloperToolsPositionSettings settings = DeveloperToolsPositionMod.CurrentSettings;
        if (settings == null)
        {
            return;
        }

        settings.ClampValues();

        // X=-50..+50 means up to half of the screen width in either direction.
        rect.x += UI.screenWidth * settings.HorizontalOffsetPercent / 100f;

        // Y=0..+100 means from the vanilla top position down by one screen height.
        rect.y += UI.screenHeight * settings.VerticalOffsetPercent / 100f;
    }
}
