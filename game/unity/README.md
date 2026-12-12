# Ghost God Go in Unity

Open `game/unity` in Unity 6 (`6000.6.12f1`). The active scene is `Assets/Scenes/BureauDesk.unity`, which runs the full multi-era Meiji desk game (*Ghost God Go: The Bureau Desk*). `Assets/Scenes/Casebook.unity` holds an earlier folding-book Sōgorō prototype.

## Running in the Unity Editor

1. Open `Assets/Scenes/BureauDesk.unity` in the Project window, or select `Ghost God Go -> Open Bureau Desk Scene` from the top menu bar.
2. Press Play.

## Exporting WebGL

Make sure the Web Build Support module is installed in Unity.

- Select `Ghost God Go -> Export Bureau Desk (WebGL)` in the Unity Editor.
- The exporter builds `Assets/Scenes/BureauDesk.unity` into `game/unity/Build/WebBureau/` with WebGL compression off so static hosts like GitHub Pages and itch.io can serve it without custom headers, and copies font licenses from `Licenses/*.txt`.
- Copy `game/unity/Build/WebBureau/` to `docs/` to update the live GitHub Pages build at https://ohhmoo.github.io/GhostGodGo/.

## Data, sprites, and audio

- Localized game data lives in `Assets/Resources/Data/BureauData.json` (English), `BureauData_zh.json` (Simplified Chinese), and `BureauData_ja.json` (Japanese).
- `scripts/generate-pixel-art.mjs` generates the 26 pixel-art PNGs in `Assets/Resources/Sprites/` (imported uncompressed with point filtering by `Assets/Editor/PixelSpriteImport.cs`).
- `game/unity/tools/make-bureau-effects.py` synthesizes the six 16-bit mono 44.1 kHz WAV Foley clips in `Assets/Resources/Sound/`: `bureau-stamp.wav`, `bureau-paper.wav`, `bureau-brush.wav`, `bureau-punch.wav`, `bureau-bombshell.wav`, and `bureau-tick.wav`.
- Public-domain museum prints live in `Assets/Resources/Art/`, and the original ambient loop is `Assets/Resources/Sound/evening-register.ogg`.

## Fonts and licenses

The UI uses Jersey 20, Fusion Pixel 12px, Tinos, and Desk Sans (built from Apache-licensed Droid Sans and Droid Sans Fallback Full). All license files sit in `game/unity/Licenses/` and copy into WebGL exports automatically.
