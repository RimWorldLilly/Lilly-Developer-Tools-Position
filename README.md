# Lilly Developer Tools Position

RimWorld 1.7 mod that moves the vanilla developer toolbar shown at the top of the screen.

## Settings

Open **Options → Mod Settings → Developer Tools Position**.

- **X axis:** `-50%` to `+50%` of the current UI screen width. Negative values move left; positive values move right. The maximum movement in either direction is half the screen width.
- **Y axis:** `0%` to `+100%` of the current UI screen height. `0%` is the vanilla top position; positive values move down.
- Both values default to `0%`.
- Use **Reset to default position** to restore the vanilla location.

The offset is applied to the developer toolbar's own `WindowStack.ImmediateWindow()` rectangle. This moves its rendered window and hit-test/input area together. Changes are picked up on the next GUI repaint; no game restart or separate apply button is required.

The offsets are calculated from the current `UI.screenWidth` and `UI.screenHeight`, so movement scales with the current resolution and UI dimensions.

## Installation

1. Put this folder in `RimWorld/Mods/`.
2. Enable **Harmony** and this mod.
3. Enable developer mode and adjust the sliders in this mod's settings.

## Build

Run `Build.bat` from the mod root. The project follows the relative-path conventions in [RimWorldModBase README.MD](https://github.com/RimWorldLilly/RimWorldModBase/blob/master/README.MD).
