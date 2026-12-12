# The Censor’s Desk · interaction reference ledger

Inspected December 7, 2026. The reference is UT Austin JapanLab’s published Unity WebGL build, `JPNCNSR-WebGL-1.3`. The host page sets a **960 × 600** desktop canvas. The four publisher images are **1920 × 1080**, with different framing. Screenshot coordinates below are measured from the upper-left of the corresponding image. [Playable embed](https://html-classic.itch.zone/html/11409728/JPNCNSR-WebGL-1.3/index.html) · [Publisher’s page](https://bentobranden.itch.io/the-censors-desk)

## Desk geometry

| Element | Observation in the 1920 × 1080 desk image |
| --- | --- |
| Blotter | Approximately x 254–1644 and y 105–1026, or 72.4% of the frame width and 85.3% of its height. A thin outline separates it from the wooden surface. |
| Open file | Approximately x 615–1247 and y 155–973. Its upright sheet occupies about a third of the frame width and three quarters of its height. |
| Tray and stack | The submission tray is centered at x ≈ 960 and clipped by the top edge. A narrow edge of the incoming stack is visible on the far left. |
| Tools | The two reference stamps sit along the upper-right edge. The exposed Rules sheet begins around x 1840 in the lower right. |
| Flat-color samples | Wood at (1750, 500) is `#66352e`. Mat at (500, 430) is `#675f30`. Paper at (700, 172) is `#d4b9a5`. |

In the live 960 × 600 canvas, exact olive-mat fill pixels span x 88–861 and y 62–564. The first open file’s paper fill spans x 312–620 and y 111–515, inside its outline. These are measurements from the actual playable viewport.

The serialized scene provides a second coordinate system. In `level2`, the center-anchored `PaperStack` (object 13) sits at (−1082, 0). The `TurnInTray` (17) sits at (0, 675). Both use local scale 48. The Rules rectangle (15) measures 600 × 450 in canvas units and sits at (1390, −225). Pixel measurements above come from the published image. The capture and scene do not establish a 480 × 300 internal rendering grid. [Published desk image](https://img.itch.zone/aW1hZ2UvMjY1NjEyMC8xNTgyNjAzNy5wbmc=/original/EjUyCa.png)

## Stamp pickup, impact and ink

The two serialized stamp faces sit at center-anchor x 1200, with y 384 for approval and 192 for denial. Each actual stamp rectangle measures 500 × 375 local units, at 0.48 local scale with pivot (0.5, 0.25). The approval idle sprite contains two separated opaque regions. In its trimmed 76 × 108 image, the wooden block occupies rows 2–61 and the detached shadow rows 74–105.

The approval and denial animations each use nine sprite changes. Both have a nominal rate of **24 frames per second** and stop at frame **21**, or **875 ms**. The frame changes occur at 0, 4, 6, 7, 9, 13, 17, 18 and 20. The approval sequence raises the tool over its shadow, stretches it through its descent, shows the compact block with no detached shadow, then stretches it upward and restores the idle silhouette. The first compact contact drawing begins at frame 7, about 292 ms into this clip. The clips contain no audio event marker. The interval between a player's click and the game's actual sound remains unmeasured.

In the live first file, clicking the top rack slot, pressing the paper at (551, 236), then returning the tool left a **96 × 72 px** approval imprint at x 503–598 and y 201–272 in **#32534a**. Repeating with the lower slot at (547, 358) left a second **96 × 72 px** impression at x 499–594 and y 323–394 in **#612638**. Both marks remained visible. These measurements use pixel differences against the same open document.

The desk screenshot shows boxed burgundy characters over the upper-right part of the file, independent of the printed text. Pixels matching `#612638` in that group extend from x 1003–1194 and y 304–447. These bounds include the visible cluster of impressions. [Published desk image](https://img.itch.zone/aW1hZ2UvMjY1NjEyMC8xNTgyNjAzNy5wbmc=/original/EjUyCa.png)

## Rules, opening menu and briefing

In the live 960 × 600 canvas, the numbered sheet occupies y 300–524. Clicking the exposed strip at (946, 380) moved its left edge from x 920 to x 660, a **260 px horizontal travel**. Clicking the same location again returned it to x 920. Its full width is 300 px in the open state, with 40 px visible when closed. The shipped metadata contains `MoveRules` and the Rules object has a button component. The serialized bundle contains three animation clips, for the two stamps and the menu strikeout. A live frame trace sampled the left edge at y 430. After pointer release it reached x 756 at 106 ms, x 668 at 209 ms and x 660 at 323 ms. On return it reached x 851 at 125 ms and x 920 at 242 ms. These are presented-frame times on Chrome’s software renderer. The 100–125 ms sampling gaps leave the exact authored duration and easing curve unresolved.

The title frame centers a narrow bound book with small vertically stacked controls. The live build also exposes a Tutorial entry. The serialized menu strikeout switches sprites at frames 0 through 6 at 60 Hz and ends at frame 7, about **117 ms**. The briefing frame places a small newspaper clipping above a short caption on a darkened desk. [Title](https://img.itch.zone/aW1hZ2UvMjY1NjEyMC8xNTgyNjAzNS5wbmc=/original/fQIgjc.png) · [Briefing](https://img.itch.zone/aW1hZ2UvMjY1NjEyMC8xNTgyNjAzNi5wbmc=/original/xVJu%2Fj.png)

## Interview geometry and interaction

The divider in the published interview image falls at approximately **32.6%** of the width. The witness sits behind a counter with a shuttered window behind the head. The wider desk side uses a dark slate mat (`#313a41`). Its signature card lies to the left of the upright petition, with the brush and Undo slip at the far right. Dialogue occupies the bottom edge. The image shows freehand strokes across text. Metadata identifies `InterviewLevelManager`, `MarkupScript`, `ReactionBox` and `ReadyCheck`. Those names establish components in the published build. The original geometric threshold for triggering dialogue remains unknown. [Published hearing image](https://img.itch.zone/aW1hZ2UvMjY1NjEyMC8yNTQ3OTQyMC5wbmc=/original/LpmtOh.png)

## Values used by The Bureau Desk

| Control | Release setting |
| --- | --- |
| Desktop desk | A mat with 13% left, 12% right, 7.5% top and 5.5% bottom insets. The upright file grows to `clamp(435px, 40vw, 580px)` for readable testimony. Narrow screens move the rack above the paper. |
| Pickup and impact | Four independently selectable wooden hanko, a 68 px held sprite and a 22 px shadow offset. The Bureau Desk’s 210 ms press reaches its lowest position at 57% of the animation and rebounds. Each press retains a normalized paper coordinate. The final classification governs filing. |
| Ink | Four original 64 × 44 transparent seals in vermilion, indigo, ochre and green. The ink layer preserves earlier impressions. |
| Rules | The lower-right tab opens the era’s circular in 240 ms with an ease-out transition. A scrollable rule list keeps the return control reachable on phones. |
| Hearing | A 32:68 desktop split with the witness above the petition on mobile. Redaction requires a union of horizontal ink coverage of at least 25% inside a passage. Signing requires at least 24 CSS pixels of stroke inside the card. Keyboard and touch controls write the same decision record. |
| Reduced motion | Tool, drawer, portrait, window and text transitions resolve immediately under the system preference. |

## Evidence and reproduction

| Evidence | Result |
| --- | --- |
| REA 6.7.0 browser scenario | `capture-browser-scenario` completed `scenario_start`, `wait_canvas`, `wait_player` and `settle_title`. Evidence ID `ev_0e52f73e1c42a628086a5afedbf41ad7fc8548db01581fd206dfa65adb1addfe`. The manifest records the real URL, viewport and steps. |
| Additional Chrome observation | Coordinate-driven Chrome captures of the public canvas show the title, menu hover, briefing, clock card, both Rules positions, an open file, pickup, impact and both residual ink marks. The published interview frame supplies the witness proportions. |
| REA static JavaScript run | `analyze-javascript-application` on the decompressed Build directory returned a provider timeout with partial observation `ev_06797a2f7f925a110f16a097bb808043e9512380e1788a4319689b8df446988f`. The first loader-only retry returned partial observation `ev_d18121647f4648407ae4dced0bc5eaf68c102178f74f65cf8b1302d2323a0f97`. A clean REA 6.7.0 retry under Node 24.22.3 parsed the original 20,672-byte loader, visiting 4,816 AST nodes with zero parse failures. Evidence ID `ev_a9e339879060717f1472cf24dd52e111ad654c32a0ebc0d1c794680bea93309b`. The loader SHA-256 is `75083a3271c601c2933e0b94cb8b59c17f7ff8fed2c923868dfd978e82bde964`. The whole-directory retry under the same runtime reached the 300-second limit on the 347,062-byte Emscripten framework, partial evidence `ev_06797a2f7f925a110f16a097bb808043e9512380e1788a4319689b8df446988f`. Plain-text inspection confirms the framework contains canvas sizing, pointer-lock and touch hooks. Gameplay measurements above come from the live frames and the Unity assets. |
| Host and serialized assets | The host’s canvas attributes and desktop CSS give the 960 × 600 size. UnityPy 1.25.4 decoded the actual UnityFS bundle, SHA-256 `2552dd84add24170d7046bb054a5b57f202608d831987e84ac90a84524db3de7`. Clip IDs are `sharedassets1.assets:14` (Strikeout) and `resources.assets:17,18` (approval and denial). |
| IL2CPP metadata | The shipped `global-metadata.dat` contains `APP_STAMP`, `DEN_STAMP`, `DOC_LOGIC`, `LevelManager`, `InterviewLevelManager`, `MarkupScript`, `ReactionBox`, `ReadyCheck` and `Bombshell`. Class names alone establish neither timing nor control flow. |
| Publisher images | SHA-256 prefixes in title, briefing, desk and interview order are `b3b8015664a0`, `436e5b34535c`, `e9d43885b662` and `ffdcc722e7db`. The game ships newly drawn desk art. |

The local session retained the scenario and original inputs under `/tmp/censors-desk-inspect/`, live interaction frames under `/tmp/bureau-live-reference/`, the successful loader analysis in `/tmp/censors-desk-inspect/rea-loader-success.json`, and timestamped Rules samples in `/tmp/bureau-ref-rules-trace.json`. The publisher links and bundle identity above identify the originals if temporary files expire.

The CLI invocations used the pinned REA package. For the successful loader-only run, the input directory contained the original `Build/loader.js` and the process ran under Node 24.22.3.

```sh
npx -y rea-agents@6.7.0 capture-browser-scenario /tmp/censors-desk-inspect/rea-scenario.json --format json
npx -y rea-agents@6.7.0 analyze-javascript-application /tmp/censors-desk-inspect/Build --json
npx -y rea-agents@6.7.0 analyze-javascript-application /tmp/bureau-rea-root-input --json
```
