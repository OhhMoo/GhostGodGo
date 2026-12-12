# Ghost God Go: The Bureau Desk — Multi-Agent Reverse-Engineering & Rebuild Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking. Note: this workspace is not a git repository; verify each task via its test/build checkpoint instead of committing.

**Goal:** Use `/reverse-engineer-anything` (REA) to capture the exact tactile desk geometry, stamping feel, and interview-redaction UX of *The Censor's Desk*, then rebuild *Ghost God Go* as an original, static pixel-art web game at `/` with animated Meiji characters, 3 chronological eras, 11 researched historical cases, 4 face-to-face brush-redaction hearings, Bombshells, delayed Classification Failure papers, and the 1912 Archive Ledger.

**Architecture:** Clean separation between (1) REA visual/interaction reference extraction, (2) a zero-DOM pure state machine (`game/desk/engine.js`), (3) standalone historical data modules (`game/desk/data/*.js`) reusing `window.HundredTales` and all 20 credited museum artworks, (4) deterministic palette-locked PNG sprite sheets (`game/desk/sprites/`) reusable in Unity 2D later, and (5) a crisp pixel-art HTML5/Canvas + DOM runtime (`game/desk/brush.js`, `audio.js`, `desk.css`, `ui.js`). The prior Returning Clerk release (`game/circuit/`) is preserved under `dist/archive/circuit/`.

**Tech Stack:** Static HTML5 / CSS3 (`image-rendering: pixelated`) / ES2022 JS (no bundler, no backend), HTML5 Canvas 2D for sumi-brush redaction, Web Audio API + `evening-register.ogg`, Node.js 24 (`node:test` / `node:assert/strict` / `node:vm`), ImageMagick (`magick`) / Node PNG generator for pixel sprite sheets, REA CLI (`npx -y rea-agents@6.7.0`), Codex CLI (`codex` 0.174.0) or parallel subagents for multi-agent execution, and Chrome for real-browser visual/layout verification.

**Spec:** `docs/superpowers/specs/2026-12-07-pixel-censors-desk-design.md`

---

## Global Constraints

- **Zero copied assets/code:** Never copy C#, sprites, text, or audio from *The Censor's Desk*; REA findings inform original layout, animation timing, and tactile feel only.
- **Historical rigor & labeling:** Every case and consequence cites real page, plate, entry, or document locators matching `research/encounters-draft.md`; dramatized scenes, fictional bureau dialogue, and hypothetical reactions are explicitly labeled; all 20 museum prints remain inspectable with full credits and links.
- **No visible numeric meters during play:** Pure narrative consequences, Bombshell dispatches, follow-up papers, and final Archive Ledger + 3 endings.
- **Offline static bundle:** Zero external CDNs or web fonts; relative asset paths only; works on localhost, GitHub Pages subpath, and unpacked `dist/ghost-god-go.zip` on itch.io.
- **Accessibility & responsiveness:** Readable prose on `1280×800` and `390×844` (zero horizontal overflow), full keyboard controls including accessible `[Redact line]` and `[Sign card]` fallbacks in hearings, and full `prefers-reduced-motion: reduce` support.
- **Save isolation:** Persist under `ghost-god-go.bureau-desk.v1` without touching `ghost-god-go.single-circuit.v1`.

## Review Focus

1. **Re-stamping a dossier before Turn-In (`提出!`):** Applying multiple stamps to one open paper updates only the active final stamp; Turn-In must never double-count consequences, Bombshells, follow-ups, or ending axes (tested in Task 2).
2. **Invalid desk actions (`提出!` before stamping, or drawing from stack while a dossier is already open):** Engine rejects the action cleanly without mutating the stack, losing the open paper, or advancing state (tested in Task 2).
3. **Brush redaction + Undo before signing a hearing:** Drawing across a passage's `ReactionBox` marks it redacted, and pressing `Undo` reverts the stroke and clears that passage's redacted flag before final submission (tested in Task 5).
4. **Mid-campaign Chapter Select with empty storage:** Launching Era II or Era III directly from a fresh state injects its canonical follow-up dossier (`followup-sekien` / `followup-kokkuri`), never throws on missing prior-era state, and produces a valid labeled partial-career Archive Ledger & Ending upon finishing Era III (tested in Task 2).
5. **Corrupt or blocked `localStorage`:** Malformed JSON, wrong version, or storage write errors degrade gracefully to an in-memory fresh career without breaking UI render (tested in Task 2).

---

## Multi-Agent Dispatch Topology

Work splits cleanly across **5 non-overlapping ownership tracks** (dispatchable via parallel subagents or `codex exec` workers, with the Coordinator owning REA capture, integration, and final QA):

| Track / Agent | Owned Files (Exclusive Write Scope) | Parallel Wave | Depends On |
| --- | --- | --- | --- |
| **Lead / Platform & REA** | `docs/superpowers/specs/censors-desk-style-ledger.md`, `game/desk/index.html`, `game/desk/desk.css`, `game/desk/ui.js`, `scripts/build.mjs`, `scripts/package-game.py`, `package.json` | Wave 1 (Task 1) → Wave 3 (Tasks 7–8) | Tasks 2–6 interfaces |
| **Codex Worker A · Engine & Tests** | `game/desk/engine.js`, `scripts/test-desk.mjs` | Wave 2 (Task 2) | Task 1 (none hard-blocking) |
| **Codex Worker B · Historical Data & Writing** | `game/desk/data/chapters.js`, `game/desk/data/dossiers.js`, `game/desk/data/hearings.js` | Wave 2 (Task 3) | Existing `research/encounters-draft.md`, `circuit-cases.js`, `hundred-tales.js` |
| **Codex Worker C · Pixel Art & Animation Assets** | `scripts/generate-pixel-art.mjs`, `game/desk/sprites/**` | Wave 2 (Task 4) | Task 1 style ledger palette & frame sizes |
| **Codex Worker D · Brush Canvas & Audio Foley** | `game/desk/brush.js`, `game/desk/audio.js` | Wave 2 (Tasks 5–6) | Task 1 stamping/brush timing notes |

*Strict file-ownership rule:* No two parallel workers write the same file. All cross-module calls obey the exact `window.*` contracts defined in each task's **Interfaces** block below.

---

### Task 1: REA Deep-Dive — Capture Exact Style, Layout & Stamping Mechanics of *The Censor's Desk*

**Files:**
- Create: `docs/superpowers/specs/censors-desk-style-ledger.md`
- Reference (read-only): `/tmp/censors-desk-inspect/` (screenshots + unpacked Unity metadata)

**Interfaces:**
- Consumes: Live public WebGL embed `https://html-classic.itch.zone/html/11409728/JPNCNSR-WebGL-1.3/index.html` and REA CLI (`npx -y rea-agents@6.7.0`).
- Produces: `docs/superpowers/specs/censors-desk-style-ledger.md` containing verified visual tokens, proportions, animation timings, stamp/ink/rule-sheet/interview mechanics, and clear separation of REA Evidence vs. original *Ghost God Go* design choices.

- [ ] **Step 1: Run REA CLI browser scenario against the live *The Censor's Desk* WebGL page**

Create `/tmp/censors-desk-inspect/rea-scenario.json` to launch Chrome via REA (`capture-browser-scenario`), wait for `#unity-canvas` load, capture title/desk/rules/stamp/interview state screenshots into `/tmp/censors-desk-inspect/rea-captures/`, and save complete REA Evidence JSON to `/tmp/censors-desk-inspect/rea-evidence.json`.

Run:
```bash
npx -y rea-agents@6.7.0 capture-browser-scenario /tmp/censors-desk-inspect/rea-scenario.json --format json > /tmp/censors-desk-inspect/rea-evidence.json
```
Expected: Exit code `0` (or if headless WebGL software rendering blocks live Unity interaction, record that limitation explicitly in the ledger and supplement with REA `analyze-javascript-application` on `/tmp/censors-desk-inspect/Build/` + direct inspection of the 4 official itch.io screenshots + IL2CPP metadata constants).

- [ ] **Step 2: Run REA static JS inspection on the WebGL loader & framework**

Decompress `/tmp/censors-desk-inspect/Build/framework.js.br` to `/tmp/censors-desk-inspect/Build/framework.js` and run REA `analyze-javascript-application --detail summary` to capture Evidence IDs for canvas sizing (`960×600`), cursor locking, and pointer/input bridge hooks.

Run:
```bash
npx -y rea-agents@6.7.0 analyze-javascript-application /tmp/censors-desk-inspect/Build --json > /tmp/censors-desk-inspect/rea-js-evidence.json
```
Expected: Valid REA Evidence JSON written with `evidence_id`.

- [ ] **Step 3: Inspect captured frames and write `docs/superpowers/specs/censors-desk-style-ledger.md`**

Document exact measurements and mechanics for Workers C, D, and Platform UI:
1. **Viewport & Aspect Ratio:** `960×600` (16:10, native pixel grid `480×300` at 2× integer scale) with dark desk wood frame, olive/slate blotter mat (`~76%` width × `86%` height), top-center `提出!` turn-in tray, left paper stack edge, top-right stamp rack, bottom-right slide-out yellow/sage Rules tab.
2. **Stamping Feel:** Stamp block dimensions (`~84×68` CSS px at 960×600), pickup lift (hides/replaces pointer with held stamp + translucent drop shadow offset `(+0, +28px)` underneath), press dip animation (`120ms` down + `90ms` rebound), rectangular boxed kanji ink imprint left at click `(x, y)` inside paper bounds, red/vermilion for suppressive/denial vs. indigo/jade/ochre variants for our 4 hanko.
3. **Interview Split Layout:** Left `32%` office interior (shuttered window behind NPC, desk wood foreground, NPC centered at bust height); right `68%` dark slate desk mat holding left **Sign Card**, center **Petition Sheet**, right **Undo + Brush** pad; bottom full-width crisp pixel subtitle bar.
4. **Menu & Briefing Style:** Centered vertical ledger title plaque with dotted binding edge, red-brown bordered buttons with animated horizontal censor strikethrough on hover/focus; newspaper briefing card (`KYOKUJITSU TIMES` style) over dimmed desk with centered 2-line white pixel caption beneath.
5. **Evidence Provenance Table:** Explicitly cite REA Evidence IDs, screenshot observations, IL2CPP class names (`APP_STAMP`, `DEN_STAMP`, `DOC_LOGIC`, `LevelManager`, `InterviewLevelManager`, `MarkupScript`, `ReactionBox`, `ReadyCheck`, `Bombshell`), and unknowns.

- [ ] **Step 4: Verify style ledger exists and covers all 5 sections**

Run: `test -s docs/superpowers/specs/censors-desk-style-ledger.md && rg -c "^## " docs/superpowers/specs/censors-desk-style-ledger.md`
Expected: `>= 5` top-level sections.

---

### Task 2: Pure State Machine, Bombshell/Follow-Up Queue & Ending Evaluator (`game/desk/engine.js`)

**Files:**
- Create: `game/desk/engine.js`
- Create: `scripts/test-desk.mjs`

**Interfaces:**
- Consumes: `{ chapters, dossiers, hearings }` data objects (defined in Task 3; Task 2 tests use minimal mock fixtures first, then Task 3 extends `scripts/test-desk.mjs` to run against real data).
- Produces: `window.BureauEngine` exporting:
  - `HEADINGS`: `{ superstition, religion, state, folklore }`
  - `STORAGE_KEY`: `'ghost-god-go.bureau-desk.v1'`
  - `createCareer(playerName?: string) -> CareerState`
  - `loadCareer(storageGet: () => string | null) -> CareerState | null`
  - `saveCareer(state: CareerState, storageSet: (raw: string) => void) -> boolean`
  - `startChapter(state, chapterId, catalog) -> CareerState` (handles Story continuation + direct Chapter Select canonical follow-up injection without clobbering other chapters)
  - `clockIn(state, catalog) -> boolean`
  - `drawNextDossier(state) -> boolean`
  - `stampActiveDossier(state, heading, imprint: { x: number, y: number }) -> boolean`
  - `turnInDossier(state, catalog) -> { ok: boolean, queuedFollowUps: string[], triggeredBombshell: boolean }`
  - `clockOut(state, catalog) -> { ok: boolean, hasBombshell: boolean, bombshellItems: Array<object> }`
  - `resolveBombshell(state, choice: 'rework' | 'stand', catalog) -> boolean`
  - `startHearing(state, catalog) -> boolean`
  - `setHearingRedactions(state, redactedIds: string[]) -> boolean`
  - `signHearing(state) -> boolean`
  - `submitHearing(state, dispositionId: string, catalog) -> { ok: boolean, nextStage: 'hearing' | 'chapter-done' | 'ledger' }`
  - `computeEnding(state, catalog) -> { endingId: 'obedient' | 'sympathetic' | 'folklore', axes: { obedience: number, sympathy: number, archive: number }, completeCareer: boolean }`

- [ ] **Step 1: Write failing unit tests in `scripts/test-desk.mjs`**

Write deterministic tests covering:
- Full happy-path chapter loop (`briefing` → `clockIn` → `drawNextDossier` → `stampActiveDossier` → `turnInDossier` → `clockOut` → `consequences` → `hearing` → `signHearing` → `submitHearing`).
- **Review Focus #1:** Stamping an open dossier with `superstition`, then `folklore` before `turnInDossier` records only `folklore` once (single consequence, single ending axis delta, no duplicate follow-ups).
- **Review Focus #2:** Calling `turnInDossier` when `activeStamp === null` returns `{ ok: false }`; calling `drawNextDossier` while `activeDossierId !== null` returns `false` and preserves stack length.
- **Review Focus #4:** Calling `startChapter(fresh, 'era2', catalog)` and `startChapter(fresh, 'era3', catalog)` with empty history injects `followup-sekien` / `followup-kokkuri` respectively and produces a valid `computeEnding` with `completeCareer: false`.
- **Review Focus #5:** `loadCareer` on corrupt JSON, wrong version, or throwing `storageGet` returns `null`; `saveCareer` when `storageSet` throws returns `false` without throwing.
- Bombshell consolidation: 2 red-line violations in one shift produce 1 consolidated Bombshell list; `resolveBombshell(state, 'rework', catalog)` resets that shift cleanly and adds `+1 obedience` on re-completion; `'stand'` records scandal and adds `+2 sympathy`.
- Ending determinism: Verify all 3 endings (`obedient`, `sympathetic`, `folklore`) are reachable and tie-breaks match Spec Section 5.2b.

- [ ] **Step 2: Run test to verify it fails**

Run: `node scripts/test-desk.mjs`
Expected: FAIL (`ENOENT` for `game/desk/engine.js`).

- [ ] **Step 3: Implement `window.BureauEngine` in `game/desk/engine.js`**

Implement pure, JSON-serializable state transitions with explicit stage names (`'briefing'`, `'desk'`, `'consequences'`, `'bombshell'`, `'hearing'`, `'ledger'`). Keep `chapterRecords[chapterId]` keyed by chapter ID so Chapter Select replays overwrite only that chapter's entries and recompute hidden axes cleanly from all stored `chapterRecords` (guaranteeing zero double-counting on restarts or replays).

- [ ] **Step 4: Run test to verify all engine tests pass**

Run: `node scripts/test-desk.mjs`
Expected: PASS (exit code 0, all engine & review-focus assertions green).

---

### Task 3: Chronological Chapters, 11 Cases, 4 Delayed Follow-Ups & 5 Hearings (`game/desk/data/*`)

**Files:**
- Create: `game/desk/data/chapters.js`
- Create: `game/desk/data/dossiers.js`
- Create: `game/desk/data/hearings.js`
- Modify: `scripts/test-desk.mjs` (append full real-data schema, citation, art-ID, Twine, Bombshell, follow-up, and 3-ending reachability assertions)

**Interfaces:**
- Consumes: `window.HundredTales` (`game/src/data/hundred-tales.js`), `window.sliceArtCatalog` (`game/slice/art/credits.js`), `window.CircuitArt` (`game/slice/art/circuit/art-catalog.js`), and `research/encounters-draft.md` for verified historical citations.
- Produces:
  - `window.BureauChapters`: array of 4 chapters (`tutorial`, `era1`, `era2`, `era3`) with `{ id, eraLabel, years, title, briefing: { masthead, headline, subhead, body, art }, rules: string[], stackIds: string[], defaultFollowUp: string | null, hearingIds: string[], nextChapterId: string | null }`.
  - `window.BureauDossiers`: map of all 11 base dossiers (`doryo`, `satsuma`, `sekien`, `goryo`, `mediums`, `shrine`, `kokkuri`, `sogoro`, `fox`, `tono`, `hundred`) + 4 follow-up dossiers (`followup-doryo`, `followup-sekien`, `followup-kokkuri`, `followup-mediums`). Each entry has `{ id, chapterId, isFollowUp?, isTwineBooklet?, title, date, place, sender, summary, testimony, extraTab?: { label, body, art, source }, art, secondaryArt?, documented, source, url?, outcomes: { [heading]: { action, consequence, localOmission, source, axes: [obedience, sympathy, archive], bombshell?: { headline, body }, triggersFollowUp?: string } } }`.
  - `window.BureauHearings`: map of 5 hearings (`hearing-nakamura`, `hearing-kiyo`, `hearing-genji`, `hearing-oharu`, `hearing-bookseller`), each with `{ id, chapterId, relatedCaseId, speaker: { id, name, role, spriteId }, weather: 'rain' | 'evening' | 'overcast', openingBase, stampReactions: { superstition, religion, state, folklore }, documentTitle, documentHeader, passages: Array<{ id, text, sensitive: boolean, reactLine, reactExpr: 'shocked' | 'pleased' | 'talk', preserveNote, redactNote }>, dispositions: Array<{ id, label, summary, axes: [o, s, a], closingLine }>, documented, source }`.

- [ ] **Step 1: Add real-data validation tests to `scripts/test-desk.mjs`**

Assert:
- Exactly 4 chapters (`tutorial`, `era1`, `era2`, `era3`), 11 base dossiers + 4 follow-ups, 5 hearings.
- Every dossier, outcome, extraTab, and hearing carries a non-empty source locator matching `/\b(?:pp?\.\s*(?:\d|[ivxlcdm])|(?:image|fig\.|art\.|entry|no\.|item|plate|PID|tale|doc\.)\s*\d)/i`.
- Every `art` and `secondaryArt` ID exists in `[...sliceArtCatalog, ...CircuitArt]`, and **all 20 credited artworks** are referenced across the game (including `window.HundredTales`).
- Every Bombshell trigger in Spec Section 5.2a (`satsuma:religion`, `sekien:state`, `mediums:religion`, `sogoro:state`, `tono:superstition`, `fox:state`) is present and Tutorial has zero Bombshells.
- All 4 follow-ups (`followup-doryo`, `followup-sekien`, `followup-kokkuri`, `followup-mediums`) are reachable via `triggersFollowUp`.
- Full 4-chapter simulated playthroughs using real data reach all 3 endings (`obedient`, `sympathetic`, `folklore`).

- [ ] **Step 2: Run test to verify it fails**

Run: `node scripts/test-desk.mjs`
Expected: FAIL (`ENOENT` for `game/desk/data/chapters.js`).

- [ ] **Step 3: Author `chapters.js`, `dossiers.js`, and `hearings.js`**

Ground every historical fact strictly in `research/encounters-draft.md`, `game/src/data/circuit-cases.js`, and `game/src/data/hundred-tales.js`. Ensure:
- Every dossier reads in crisp, scannable Meiji desk prose (short paragraphs that fit cleanly inside the pixel desk frame without overwhelming scrolling).
- All secondary evidence prints (`artisans`, `sogoro-1878-title`, `sogoro-yoshiiku-farewell`, `print-shop`, `night-rain`, `night-procession`, `lantern-oiwa`, `tanuki`, `rokurokubi`) are wired into dossiers, briefings, follow-ups, or `hundred`'s Twine booklet so every one of the 20 museum works is accessible.
- Each of the 4 Era hearings has 3 distinct, historically meaningful redactable passages (plus Chief Nakamura's 1-line practice slip in Tutorial).

- [ ] **Step 4: Run test to verify all data & playthrough assertions pass**

Run: `node scripts/test-desk.mjs`
Expected: PASS (exit code 0, all 11 cases, 4 follow-ups, 5 hearings, 20 artworks, 6 Bombshells, and 3 endings verified).

---

### Task 4: Deterministic Pixel-Art Sprite Sheet & Prop Generator (`scripts/generate-pixel-art.mjs`)

**Files:**
- Create: `scripts/generate-pixel-art.mjs`
- Create (generated output): `game/desk/sprites/*.png` and `game/desk/sprites/manifest.js`
- Modify: `scripts/test-desk.mjs` (verify every manifest PNG exists, has valid PNG magic bytes, and matches exact declared pixel dimensions)

**Interfaces:**
- Consumes: Palette & proportions from `docs/superpowers/specs/censors-desk-style-ledger.md` and character list from `game/desk/data/hearings.js`.
- Produces:
  - 6 animated character sprite strips (`320×64` PNG = five `64×64` frames: `0:idle1`, `1:idle2`, `2:blink`, `3:talk`, `4:shocked`; plus `384×64` with `5:pleased`): `char-nakamura.png`, `char-clerk.png`, `char-kiyo.png`, `char-genji.png`, `char-oharu.png`, `char-bookseller.png`.
  - 4 wooden hanko stamp sprites (`48×48` PNG): `stamp-superstition.png`, `stamp-religion.png`, `stamp-state.png`, `stamp-folklore.png`.
  - 4 pixelated kanji ink-seal imprints (`64×44` transparent PNG): `ink-superstition.png` (`迷信`), `ink-religion.png` (`宗教`), `ink-state.png` (`国祭`), `ink-folklore.png` (`民俗`).
  - Desk prop & background sprites: `prop-tray.png` (`128×36`), `prop-timecard.png` (`56×72`), `prop-stack.png` (`64×84`), `prop-brush.png` (`40×40`), `prop-undo.png` (`48×56`), `bg-office-window.png` (`160×180` 2-frame weather strip).
  - `game/desk/sprites/manifest.js` exporting `window.BureauSprites` (`{ id: { src, width, height, frameWidth, frameHeight, frames } }`).

- [ ] **Step 1: Add sprite manifest & PNG dimension checks to `scripts/test-desk.mjs`**

Read each generated PNG's IHDR chunk (bytes 16..24) in Node and assert exact `width` and `height` matching `window.BureauSprites`, plus verify every `hearing.speaker.spriteId` exists in `window.BureauSprites`.

- [ ] **Step 2: Run test to verify it fails**

Run: `node scripts/test-desk.mjs`
Expected: FAIL (`ENOENT` for `game/desk/sprites/manifest.js`).

- [ ] **Step 3: Implement `scripts/generate-pixel-art.mjs` and generate all PNG sprites**

Build a zero-dependency Node PNG encoder (`zlib.deflateSync` + CRC32) with pixel-art drawing primitives (dithered wood grain, crisp 1px dark outlines, pixel shading, expressive Meiji clothing/hair/eyewear/facial expressions for all 6 characters, carved hanko handles, pixel-rasterized kanji seals with slight ink-bleed texture) so sprites are 100% deterministic, crisp at 1×/2×/3× integer zoom, and directly importable into Unity 2D later.

Run: `node scripts/generate-pixel-art.mjs`
Expected: Prints list of generated PNGs under `game/desk/sprites/` and writes `game/desk/sprites/manifest.js`.

- [ ] **Step 4: Run tests and visually inspect generated character & stamp sprites**

Run: `node scripts/test-desk.mjs`
Expected: PASS. Also inspect `char-nakamura.png`, `char-kiyo.png`, `char-genji.png`, `stamp-superstition.png`, and `ink-superstition.png` using the `Read` tool to verify silhouette clarity, contrast, and zero visual glitches.

---

### Task 5: Freehand Sumi-Brush Canvas, `ReactionBox` Hitboxes & Sign Card (`game/desk/brush.js`)

**Files:**
- Create: `game/desk/brush.js`
- Modify: `scripts/test-desk.mjs` (unit-test geometry intersection, ≥25% coverage threshold, Undo rollback, and signature stroke detection)

**Interfaces:**
- Consumes: Document DOM container, passage bounding boxes (`Array<{ id, x, y, width, height }>`), signature box rect (`{ x, y, width, height }`), callbacks `onRedactionChange(redactedIds, newlyTriggeredId)`, `onSigned(isSigned)`.
- Produces: `window.BureauBrush` exporting:
  - Pure geometry helpers (testable without DOM):
    - `computeRedactedBoxes(strokes, boxes, threshold = 0.25) -> string[]` (bins horizontal coverage of each stroke segment intersecting a box's vertical band; returns IDs with `>= threshold` horizontal coverage)
    - `isSignatureValid(strokes, signRect, minLength = 24) -> boolean`
  - Controller factory `createBrushSurface(config) -> { setEnabled(bool), undo(), clear(), toggleAccessibleRedaction(passageId), markAccessibleSigned(), getState(), destroy() }`:
    - Draws jagged sumi-ink pixel-stepped strokes on a `<canvas>` over the petition & signature card (mouse + touch via Pointer Events).
    - Supports both freehand drawing and keyboard/touch accessible toggles (`toggleAccessibleRedaction`, `markAccessibleSigned`) while keeping a unified `redactedIds` + `signed` state.

- [ ] **Step 1: Add pure brush & Undo tests to `scripts/test-desk.mjs`**

Test:
- Short graze (<25% width of a `ReactionBox`) does **not** redact the passage.
- Horizontal stroke spanning ≥25% width of a `ReactionBox` returns that passage ID.
- **Review Focus #3:** Pushing a stroke that redacts passage `'p1'`, then popping it via Undo returns `[]` (clearing `'p1'`).
- Signature stroke inside `signRect` of length `< 24` returns `false`; length `>= 24` returns `true`; stroke outside `signRect` returns `false`.

- [ ] **Step 2: Run test to verify it fails**

Run: `node scripts/test-desk.mjs`
Expected: FAIL (`ENOENT` for `game/desk/brush.js`).

- [ ] **Step 3: Implement `game/desk/brush.js`**

Implement both the pure geometry functions and the Pointer Events `<canvas>` controller (respecting HiDPI / CSS scaling via `getBoundingClientRect()` coordinate normalization, pixel-snapped sumi ink rendering, and clean `destroy()` listener teardown).

- [ ] **Step 4: Run test to verify brush tests pass**

Run: `node scripts/test-desk.mjs`
Expected: PASS.

---

### Task 6: Ambient Music & Pixel-Desk Foley Audio (`game/desk/audio.js`)

**Files:**
- Create: `game/desk/audio.js`

**Interfaces:**
- Consumes: `sound/evening-register.ogg` (copied into `dist/sound/`).
- Produces: `window.BureauAudio` exporting `{ unlock(), play(kind), setMuted(bool), setVolume(n), setQuiet(bool), get prefs() }` where `kind` supports `'stamp' | 'swipe' | 'brush' | 'punch' | 'bombshell' | 'tick' | 'paper'`.

- [ ] **Step 1: Implement `game/desk/audio.js`**

Extend the clean Web Audio pattern from `game/slice/audio.js` with distinct tactile Foley envelopes: low wooden thud for `'stamp'`, filtered noise whoosh for `'swipe'`/`'paper'`, soft bristle scratch for `'brush'`, mechanical clack for `'punch'`, ominous low brass/bell interval for `'bombshell'`, subtle typewriter `'tick'`. Persist preferences under `ghost-god-go.bureau-audio.v1`, pause when `document.hidden`, and guard all calls when `AudioContext` is unavailable.

- [ ] **Step 2: Verify syntax and smoke-load in Node VM**

Run: `node -e "import('node:fs').then(fs=>new Function(fs.readFileSync('game/desk/audio.js','utf8')))" && echo "OK"`
Expected: `OK`.

---

### Task 7: Pixel-Art Desk & Witness Hearing UI (`game/desk/index.html`, `desk.css`, `ui.js`)

**Files:**
- Create: `game/desk/index.html`
- Create: `game/desk/desk.css`
- Create: `game/desk/ui.js`

**Interfaces:**
- Consumes: `window.BureauEngine`, `window.BureauChapters`, `window.BureauDossiers`, `window.BureauHearings`, `window.HundredTales`, `window.BureauSprites`, `window.BureauBrush`, `window.BureauAudio`, `window.sliceArtCatalog`, `window.CircuitArt`.
- Produces: Complete playable single-page pixel-art web application rendering all 7 views (`title`, `briefing`, `desk`, `consequences`, `bombshell`, `hearing`, `ledger`) plus modals (`chapterSelect`, `evidenceLightbox`, `colophon`, `sound`).

- [ ] **Step 1: Build `game/desk/index.html`**

Minimal semantic shell loading `desk.css`, art catalogs (`art/credits.js`, `art/circuit/art-catalog.js`), `data/hundred-tales.js`, `sprites/manifest.js`, `data/chapters.js`, `data/dossiers.js`, `data/hearings.js`, `engine.js`, `brush.js`, `audio.js`, and `ui.js` with `<main id="stage">` and `<dialog id="modal">`.

- [ ] **Step 2: Author `game/desk/desk.css`**

Implement the Task 1 REA style ledger in pure CSS:
- Crisp `image-rendering: pixelated` on all sprites, borders, stamp marks, and character portraits.
- Title screen: rain-streaked office backdrop, bound ledger plaque, censor-bar hover strikethrough (`::after` sweep).
- Mode A Desk: mahogany desk perimeter, olive/slate blotter mat, left incoming stack, top-center `提出!` turn-in tray, top-right 4-hanko wooden stamp rack with pickup cursor sprite + stamp-press bounce animation, bottom-right slide-out Rules sheet (`transform: translateX(...)`), wooden clock-in/out timecard, pinned museum print thumbnail with zoom icon.
- Mode B Hearing: 32%/68% split layout on desktop (stacked cleanly on `<= 760px` mobile), animated rain/evening window behind animated pixel character sprite (`background-position` frame stepping), bottom typewriter dialogue strip, right dark desk mat with Sign Card (`署名`), Petition sheet + `<canvas>` brush overlay + accessible inline `[Redact]` buttons, Undo & Brush controls.
- Full `@media (max-width: 760px)` responsive layout with zero horizontal overflow and `@media (prefers-reduced-motion: reduce)` halting all animations.

- [ ] **Step 3: Author `game/desk/ui.js`**

Wire every interactive surface cleanly to `window.BureauEngine`, `window.BureauBrush`, and `window.BureauAudio`:
- **Title & Chapter Select:** `Continue` (if saved), `Story`, `Chapter Select` (4 unlocked chapters with completion badges), `Colophon & Sources` (all 20 credited artworks + bibliography + design reference credit to *The Censor's Desk* & *Ready, Set, Yokohama!* + AI-use disclosure), `Sound`.
- **Mode A Desk:**
  - Timecard `出勤` punch-in → stack draw → dossier view with optional `Field Note / Alternate Evidence` tab → clicking pinned museum print opens full-res lightbox + accession credit + Historian's Note.
  - For `hundred`: renders the interactive 12-passage Twine booklet right inside the desk dossier (with Replay option) so players reach an ending before stamping.
  - Physical stamp pickup (follows pointer with drop shadow; keyboard shortcut `1`–`4` or button click also selects stamp) → clicking dossier places pixelated ink imprint at `(x, y)` with impact bounce + `'stamp'` SFX → clicking `提出!` tray submits with swipe animation.
  - Slide-out Era Rules sheet toggles smoothly and highlights current regime directives.
  - Empty stack flips timecard to `退勤` → opens Stage 3 Consequences & consolidated Bombshell dispatch (`Re-work Shift` vs. `Stand by Record`).
- **Mode B Hearing:**
  - Character portrait animator cycling `idle1`/`idle2`/`blink`, switching to `talk` during typewriter playback, snapping to `shocked` or `pleased` on live `ReactionBox` triggers.
  - Mounts `window.BureauBrush.createBrushSurface(...)` aligned over the petition passages + Sign Card; updates live dialogue immediately when a passage is newly redacted; reveals Hearing Disposition buttons once signed; plays closing remarks before advancing.
- **1912 Archive Ledger:** Displays Ending banner (*The Obedient Index* / *The Sympathetic Register* / *The Accidental Folklore Archive*), partial-vs-full career note if applicable, and side-by-side witness-vs-archive table for every handled dossier, follow-up, and hearing.

- [ ] **Step 4: Syntax-check `game/desk/ui.js`**

Run: `node -e "import('node:fs').then(fs=>new Function(fs.readFileSync('game/desk/ui.js','utf8')))" && echo "OK"`
Expected: `OK`.

---

### Task 8: Build Pipeline, Archive Returning Clerk, Package ZIP & Real-Browser Verification

**Files:**
- Modify: `scripts/build.mjs`
- Modify: `scripts/package-game.py`
- Modify: `package.json`
- Modify: `docs/writing/ai-use-log.md`

**Interfaces:**
- `npm run build` outputs the new pixel desk game at `dist/`, archives Returning Clerk at `dist/archive/circuit/`, and preserves `dist/archive/` + `dist/archive/slice/`.
- `npm test` runs both `scripts/test-desk.mjs` and `scripts/test-circuit.mjs`.
- `npm run package:game` outputs `dist/ghost-god-go.zip` containing the standalone pixel desk game at ZIP root (excluding `archive/`).

- [ ] **Step 1: Update `scripts/build.mjs`, `scripts/package-game.py`, and `package.json`**

- In `scripts/build.mjs`: copy `game/circuit/` + its dependencies into `dist/archive/circuit/`; copy `game/desk/` + `game/slice/art/` + `game/slice/sound/` + `docs/specs/assets/` + `game/src/data/hundred-tales.js` into `dist/`. Keep `dist/slice/index.html` redirecting to `../`.
- Check `scripts/package-game.py` so it packages `dist/` (excluding `archive/`, `slice/`, and `*.zip`) cleanly into `dist/ghost-god-go.zip` with all `sprites/`, `art/`, `assets/`, `sound/`, and `data/` files included.
- Update `package.json` `scripts.test` to run `node scripts/test-desk.mjs && node scripts/test-circuit.mjs` and add `build:sprites`: `node scripts/generate-pixel-art.mjs`.

- [ ] **Step 2: Run full build, test suite, and itch.io ZIP packaging**

Run: `npm run build && npm test && npm run package:game`
Expected: Exit code `0`; both desk and circuit test suites pass; `dist/ghost-god-go.zip` is created and verified to contain `index.html`, `desk.css`, `ui.js`, `sprites/manifest.js`, and all art/audio assets.

- [ ] **Step 3: Real-browser end-to-end verification in Chrome (Desktop `1280×800` & Mobile `390×844`)**

Start local server (`npm start` in background or ephemeral Node static server) and run a Playwright/Chrome verification script covering:
1. Title screen render + zero console/page errors + zero broken `<img>` elements.
2. Complete Tutorial (`doryo` dossier: clock in, open rules, open museum print lightbox, pick up stamp, click paper to place ink seal, submit to `提出!`, clock out, complete Chief Nakamura practice brush redaction + signature).
3. Complete Era I (`satsuma`, `sekien`, `goryo`, trigger & test Bombshell dispatch, complete Kiyo hearing with canvas brush drag across a passage + Undo + re-redact + sign card).
4. Verify Chapter Select direct jump into Era II & Era III (canonical follow-up present, `hundred` Twine booklet playable, Bookseller hearing completable, 1912 Archive Ledger renders).
5. Capture screenshots at `1280×800` and `390×844` (Title, Mode A Desk stamped, Mode B Hearing mid-redaction, 1912 Archive Ledger) and inspect them directly with `Read`, asserting `scrollWidth <= innerWidth` (zero horizontal overflow) on both viewports.

- [ ] **Step 4: Update `docs/writing/ai-use-log.md`**

Log REA style inspection, multi-agent rebuild, pixel-sprite generation, and browser verification accurately so the student's HIST 169 AI-use statement stays up to date.

---

## Self-Review Checklist (Completed)

- **Spec coverage:** Every requirement in `docs/superpowers/specs/2026-12-07-pixel-censors-desk-design.md` (Title strikethrough menu, 4 unlocked chapters, chronological Era Inversion, 11 cases + 4 stampable follow-ups + 6 Bombshells, full 12-node *Hundredth Flame* Twine booklet, 4 physical hanko coordinate stamping, 5 animated pixel hearings with freehand canvas brush + Undo + Sign Card + keyboard fallbacks, 20 museum prints + Historian's Notes, 1912 Archive Ledger + 3 endings, Returning Clerk archived to `dist/archive/circuit/`, ZIP packaging) maps to Tasks 1–8.
- **Interface consistency:** Verified exact matching global names (`BureauEngine`, `BureauChapters`, `BureauDossiers`, `BureauHearings`, `BureauSprites`, `BureauBrush`, `BureauAudio`, `HundredTales`) and method signatures across Tasks 2–7.
- **Review Focus coverage:** All 5 edge-case failure modes have explicit assertions pinned to Tasks 2 and 5.
