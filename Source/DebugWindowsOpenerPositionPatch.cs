using System;
using HarmonyLib;
using UnityEngine;
using Verse;

namespace Lilly.DeveloperToolsPosition;

/// <summary>
/// Applies a temporary GUI-space translation only while the vanilla developer
/// toolbar is drawn. The original GUI matrix is restored even if the target
/// method throws an exception.
/// </summary>
[HarmonyPatch(typeof(DebugWindowsOpener), nameof(DebugWindowsOpener.DevToolStarterOnGUI))]
internal static class DebugWindowsOpenerPositionPatch
{
    [HarmonyPrefix]
    private static void Prefix(out Matrix4x4 __state)
    {
        __state = GUI.matrix;

        DeveloperToolsPositionSettings settings = DeveloperToolsPositionMod.CurrentSettings;
        if (!Prefs.DevMode || settings == null)
        {
            return;
        }

        settings.ClampValues();

        if (Mathf.Approximately(settings.HorizontalOffsetPercent, 0f)
            && Mathf.Approximately(settings.VerticalOffsetPercent, 0f))
        {
            return;
        }

        float offsetX = UI.screenWidth * 0.5f * settings.HorizontalOffsetPercent / 100f;
        float offsetY = UI.screenHeight * settings.VerticalOffsetPercent / 100f;

        // Apply the offset in the existing GUI coordinate space so UI scaling
        // remains consistent with UI.screenWidth and UI.screenHeight.
        GUI.matrix = __state * Matrix4x4.Translate(new Vector3(offsetX, offsetY, 0f));
    }

    [HarmonyFinalizer]
    private static Exception Finalizer(Exception __exception, Matrix4x4 __state)
    {
        GUI.matrix = __state;
        return __exception;
    }
}
