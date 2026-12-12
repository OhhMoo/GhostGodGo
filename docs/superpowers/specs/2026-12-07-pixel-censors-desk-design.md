# Ghost God Go: The Bureau Desk — Design Document

**Date:** 2026-12-07  
**Project:** Ghost God Go (HIST 169 Final Project)  
**Target:** Main playable release at `/` (`dist/index.html` and `dist/ghost-god-go.zip`), archiving the prior Returning Clerk circuit under `dist/archive/circuit/`.

---

## 1. Intent and Why

*Ghost God Go* argues that **classification itself, not belief or disbelief, was the Meiji state's technology of control**: categories (*Superstition*, *Religion*, *State Cult*, *Folklore*) shifted across legal regimes, officials disagreed on how to apply them, and ordinary people constantly broke out of the boxes.

*The Censor's Desk* (UT Austin JapanLab) proves how powerfully a **tactile desk simulation** teaches historical bureaucracy: players feel shifting rules through a slide-out rule sheet, commit to decisions with physical stamps, confront real people across the counter while blacking out lines with a brush/pencil, and watch past decisions boomerang back as follow-up papers and scandals.

This redesign brings that tactile pixel-art desk loop to *Ghost God Go* using **100% original code, original pixel-art characters and animations, our own researched HIST 169 cases, and our 20 credited public-domain woodblock prints**.

---

## 2. Goals, Non-Goals, and Anti-Goals

### Goals
- **Make Era Inversion tactile:** Players move chronologically through three Meiji legal regimes (1869–71, 1873–87, 1889–1912) plus a 1870 orientation, watching the slide-out Rules sheet rewrite itself as laws change.
- **Full *Censor's Desk* mechanic set adapted to our theme:**
  - Gazette/Edict era briefings with typewriter text.
  - Clock-in / clock-out timecards, incoming file stack, slide-out Rules sheet, 4 physical hanko stamps stamped directly onto paper coordinates, and a `提出!` Turn-In tray.
  - Face-to-face **Witness Hearings** with animated pixel characters, **freehand sumi-brush redaction** over real text lines, live `ReactionBox` dialogue triggers when specific passages are crossed out, Undo, and a brush-signed confirmation card before submitting the verdict.
  - **Delayed Classification Failure papers** (cases resurfacing in later eras as commodities, cults, or disputes) and **Bombshell scandals** (high-stakes pushback with option to revisit the day or live with the fallout).
  - End-of-game **Archive Ledger** showing side-by-side what the local witness said vs. what the clerk's stamp & brush redactions preserved or erased, culminating in one of three narrative endings.
- **Retro pixel-art bureau aesthetic with character animations:** Crisp `image-rendering: pixelated` pixel art throughout the desk, tools, window weather, and 6 animated pixel portraits (idle breathing, eye blink, talking mouth, shocked/relieved expressions).
- **Historical rigor & source transparency:** Every case grounds its dates, actors, and claims in `research/encounters-draft.md` and `game/src/data/circuit-cases.js` / `hundred-tales.js`. Clicking any dossier's pinned museum print opens the uncropped/high-res public-domain artwork, accession record, and Historian's Note separating documented facts from fictional bureau framing.
- **Unity-portable asset & data boundary:** Keep all pixel sprite sheets as standalone PNGs with explicit frame metadata and all story/hearing/rule data in clean, engine-agnostic JSON/JS modules so a future Unity 2D port can reuse them directly.

### Non-Goals
- No Unity Editor build or C# rewrite in this phase (Unity Editor is not installed on the authoring machine).
- No backend server, multiplayer, or external runtime dependencies (must run as pure static HTML/CSS/JS offline, on GitHub Pages, and inside an itch.io HTML5 ZIP).
- No numeric score meters shown during active play (per user decision: pure *Censor's Desk* narrative consequences & Bombshell feedback).

### Anti-Goals
- **Zero copied code, text, audio, or sprites from *The Censor's Desk*.** *The Censor's Desk* is credited solely as a design reference (as already noted in `AGENTS.md`).
- **No fabricated historical rulings, shrine histories, or citations.** Dramatized desk dialogue, fictional bureau supervisor/witness scenes, and hypothetical consequences must always be labeled as dramatization, with Historian's Notes stating exact source boundaries.
- **No unreadable tiny pixel text.** While sprites, borders, desk props, and characters use crisp low-res pixel art, body prose on dossiers and petitions must remain comfortably readable on both desktop (`1280×800`) and narrow screens (`390×844`) with accessible contrast and keyboard fallback.

---

## 3. Constraints

- **Static web bundle:** Built via `npm run build` (`scripts/build.mjs`) into `dist/`, packaged via `npm run package:game` (`scripts/package-game.py`) into `dist/ghost-god-go.zip` with relative asset URLs.
- **Preserve prior builds:** Archive the current Returning Clerk circuit (`game/circuit/`) to `dist/archive/circuit/`, keeping `dist/archive/` (original 10-case prototype) and `dist/archive/slice/` (8-tile slice) intact.
- **Zero external font/CDN requirements:** Must render crisply offline using local CSS/pixel-art bitmap styling and system monospace/serif fallbacks (or bundled fonts already in `game/unity/Assets/Resources/Type/` if needed).
- **Accessibility & reduced motion:**
  - Full keyboard support (including accessible click-to-redact passage toggles alongside freehand canvas brush drawing so keyboard/touchscreen users are never blocked on hearings or signing).
  - Respect `prefers-reduced-motion: reduce` (pauses rain/lamp/idle sprite loops and skips typewriter/slide delays).
- **Save persistence:** `localStorage` under a dedicated key (`ghost-god-go.bureau-desk.v1`) so existing Returning Clerk saves are untouched.

---

## 4. Approaches Considered

1. **Dual Delivery (Web + Unity 2D simultaneously):** Author both an HTML5 pixel-art web game and a full C# Unity 2D project in `game/unity/` sharing sprites and JSON data. *Trade-off:* Double maintenance overhead while Unity cannot be compiled or tested locally.
2. **Unity 2D Project Only (`game/unity/`):** Build exclusively in Unity C#. *Trade-off:* Blocked from local compilation, runtime playtesting, visual verification, and WebGL export because Unity Editor and `.NET` are not installed on this machine.
3. **Pixel-Art Web First (Selected):** Build the complete pixel-art desk game in static HTML5/CSS/JS + Canvas with standalone PNG sprite sheets and structured data modules. *Why selected:* Delivers the full pixel-art *Censor's Desk* experience immediately, supports real-browser verification in Chrome and automated test coverage, exports cleanly to itch.io today, and keeps art/data cleanly separated if a Unity 2D port is later desired.

---

## 5. Gameplay & Content Design

### 5.1 Screens & Navigation Flow
1. **Title Screen**: Pixel-art bureau ledger cover with animated rain window background, `Ghost God Go: The Bureau Desk` pixel plaque, and strikethrough-on-hover menu buttons:
   - `Continue` (shown when a valid save exists)
   - `Story` (starts at Tutorial · 1870)
   - `Chapter Select` (all 4 chapters unlocked immediately for instructors & playtesters: Tutorial 1870, Era I · 1869–71, Era II · 1873–87, Era III · 1889–1912)
   - `Colophon & Sources` (artwork credits, bibliography, AI-use & design credits)
   - `Sound` (mute toggle + volume slider)
   - *Chapter Select & Save Semantics (Builder Call):* Replaying any chapter updates only that chapter's recorded entries in `localStorage` without wiping other completed chapters. Launching Era II or Era III directly without prior-era data injects one canonical historical follow-up dossier (`followup-sekien` in Era II; `followup-kokkuri` in Era III) so Classification Failure is always visible. Finishing Era III always opens the 1912 Archive Ledger (noting whether all 4 chapters or a partial run were completed).
2. **Chapter Loop** (repeats for Tutorial + Eras I, II, III):
   - **Stage 1 · Gazette / Ministry Briefing**: Full-screen pixel-framed Meiji dispatch headline + woodblock detail + typewriter context establishing the era's legal regime. Click/Enter advances.
   - **Stage 2 · Desk Inspection (Mode A)**:
     - **Clock-In**: Click the wooden timecard (`出勤`) to punch in and populate the day's dossier stack (base cases + any delayed follow-up papers queued by prior era choices).
     - **Inspect Dossier**: Click the left file stack to slide a case dossier onto the central desk blotter. Each dossier shows:
       - Header (Date, Location, Document Source / Witness identity, Era tag)
       - Case summary & witness testimony rewritten for the **chronological Meiji moment** (1869–1910), preserving every cited fact, actor, and date from `research/encounters-draft.md` and `circuit-cases.js`, with a toggleable **Field Note / Second Perspective** tab on dossiers that have multiple primary evidence prints so all **20 credited public-domain prints** remain inspectable.
       - Pinned **Evidence Print thumbnail** (our public-domain museum artwork) — clicking opens the full-resolution zoom lightbox + accession metadata + **Historian's Note**
       - Optional **Pull-Out Era Rules sheet** on the right edge (slides open/closed on click; lists 3–4 era-specific directives that explicitly invert across eras)
     - **Pick Up & Stamp (4 Physical Hanko)**:
       - Top-right rack holds 4 carved wooden stamps:
         1. **Superstition** (`迷信` — suppress / investigate)
         2. **Religion** (`宗教` — register & regulate)
         3. **State Cult** (`国祭` — promote as public/civic rite)
         4. **Folklore** (`民俗` — archive as custom/narrative)
       - Clicking a stamp lifts it from the rack and attaches its pixel sprite to the cursor (or highlights active stamp for keyboard/touch).
       - Clicking anywhere on the open dossier stamps a crisp pixelated ink seal at that exact `(x, y)` position with shake + thud SFX. Clicking with another stamp updates the active classification cleanly (final active stamp determines the classification, while visual ink impressions stay on the page).
     - **Turn-In Tray (`提出!`)**: Located top-center. Once stamped, clicking the tray (or pressing a Submit button/key) files the dossier, plays a paper-swipe animation, records the classification, and queues any consequence text, follow-up papers, or Bombshell triggers.
     - **Clock-Out**: Once the stack is empty, the timecard flips to `退勤` (Clock Out). Clicking concludes the desk shift.
   - **Stage 3 · Day-End Consequences & Bombshell Check**:
     - Plays each case's narrative consequence card (dramatized social/official response grounded in cited scholarship, written for that chapter's era, with expandable Historian's Note).
     - **Bombshell Scandal**: If one or more filings violate an era's hard political red line (see exact matrix in Section 5.2a), a dramatic **BOMBSHELL DISPATCH** interrupts the evening with an urgent telegram from Chief Nakamura (combining multiple triggers in one shift into a single numbered dispatch so the player isn't spammed). The player chooses either **Re-work the Shift (Restart Day)** or **Stand by Your Record (Proceed with Scandal Recorded)**—giving *Censor's Desk* stakes without hard-locking play.
   - **Stage 4 · Face-to-Face Witness Hearing & Brush Redaction (Mode B)**:
     - Triggered at the climax of each era (and introduced briefly by Chief Nakamura in the Tutorial).
     - *Relationship to Mode A (Builder Call):* Each hearing is a **distinct formal appeal/petition record** filed alongside the Mode A dossier (it never silently overwrites the Mode A stamp or contradicts a Bombshell). The witness's opening dialogue includes a dynamic line reacting directly to whichever stamp you just placed on their case in Mode A.
     - **Left Panel**: Meiji office interior with animated weather window (rain / evening lantern / falling leaves), wooden counter, and the **animated pixel character** (64×64 native sprite upscaled cleanly, animating `idle`, `blink`, `talk`, `shocked`, `pleased`).
     - **Bottom Bar**: Typewriter dialogue box showing the character's opening monologue, live interruptions when lines are redacted, and closing remarks.
     - **Right Panel (Dark Desk Mat)**:
       - **Petition / Testimony Document** with 3 clearly marked target passages (hidden `ReactionBox` hitboxes).
       - **Sumi Brush Tool (`筆`)** & **Undo (`戻`)**: Toggle brush to draw freehand black sumi-ink strokes directly onto an HTML5 `<canvas>` layered over the document. Whenever a stroke's bounding segments intersect a passage's `ReactionBox` beyond the coverage threshold (or when a keyboard/touch user taps the accessible `[Redact line]` toggle beside a passage), that passage flips to `redacted = true` and the character across the counter **reacts live** with a sprite expression change + dialogue line!
       - **Sign-Off Card (`署名`)**: Sitting left of the document on the desk mat, reading *"Sign when your redactions are complete."* Drawing a brush stroke across the signature box (or activating the accessible Sign button) verifies the signature and reveals the **Hearing Disposition** (`Approve & File Petition`, `Forward Heavily Redacted Record`, or `Dismiss Petition`—tailored cleanly to each witness).
       - **Closing Remarks & Transition**: Character responds to the final signed & redacted petition (acknowledging specifically what you crossed out vs. left intact), then the chapter advances to the next Era.
3. **Final Screen — The 1912 Archive Ledger & Ending**:
   - Presents one of **3 narrative endings** driven silently by a deterministic 3-axis hidden accumulator (Section 5.2b):
     1. **The Obedient Index** (consistently enforced state/ministry priorities and heavy redactions — office commends your order; local accounts vanish from the archive).
     2. **The Sympathetic Register** (consistently protected local practitioners and preserved petitions unredacted — communities remember you; the ministry transfers you out of Tokyo).
     3. **The Accidental Folklore Archive** (navigated shifting regime pressures while preserving voices, names, and variants under *Folklore* / restrained redaction — echoing the historical Inoue-to-Yanagita turn).
   - **Side-by-Side Archive Ledger**: Lists every desk dossier, follow-up paper, and signed witness hearing you handled, comparing **What Happened Locally (Witness / Evidence)** vs. **What Your Bureau Record Preserved or Blacked Out**, with full citations and option to replay any chapter or start a new career.

---

### 5.2 Complete Chapter, Case & Hearing Roster

All 11 existing cases from `game/src/data/circuit-cases.js` and `game/src/data/hundred-tales.js` are preserved with their exact citations and public-domain art:

| Chapter | Legal Regime & Slide-Out Rules | Desk Stack (Mode A) | Delayed Follow-Ups (Classification Failures) | Witness Hearing (Mode B) |
| --- | --- | --- | --- | --- |
| **Tutorial · 1870** | *Bureau Orientation* — Learn stack, rules, 4 stamps, evidence lightbox, turn-in. | `doryo` (*A red mask goes to town*, 1870–71, art: `meguro-pilgrims`) | — | **Section Chief Nakamura** (brief interactive desk walkthrough + practice brush sign-off) |
| **Era I · 1869–71** | *Department of Divinities (Jingikan)* — 1) Favor state shrine transfers (*shinbutsu bunri*); 2) Scrutinize unlicensed Buddhist miracles; 3) Commercial woodblocks are not official cults. | `satsuma` (1869, `memorial-tablet`), `sekien` (1805 reissue, `tengu`), `goryo` (863/901 precedent, `gion-festival`) | — | **Satsuma Family Elder (Kiyo)** — Petition to recover her mother's Buddhist mortuary tablet after temple demolition (`satsuma` hearing). Redactable lines: *Buddhist posthumous name*, *criticism of Ichiki's survey*, *demand for shrine address*. |
| **Era II · 1873–87** | *Kyōbushō & Home Ministry* — 1) Suppress unlicensed mediums (*kuchiyose*, *itako*) & fortune-telling (`kokkuri`); 2) Enforce shrine registers (`Otsu no. 31`); 3) Watch memorials for anti-tax agitation. | `mediums` (1873–74, `calligraphy`), `shrine` (1879 Okayama, `register`), `kokkuri` (1886–87, `kokkuri`), `sogoro` (1878 Hiratsuka, `sogoro-kuniyoshi-ghost`) | **Follow-up from Era I**: e.g., if `sekien` stamped *Superstition*, a *Tokyo Bookstall Clipping* arrives showing reprints selling faster than ever; if `doryo` stamped *Superstition*, an *Ekōin Crowd Report* arrives showing thousands still attending. | **Hiratsuka Petitioner (Genji)** — Defends the 1878 Sakura Sōgorō shrine (`sogoro` hearing, with `sogoro-yoshiiku-farewell` & `sogoro-1878-title` evidence). Redactable lines: *tax protest lineage*, *O-San's curse/vow*, *1878 Hiratsuka founder's role*. |
| **Era III · 1889–1912** | *Constitutional Meiji (Art. 28 & 1908 Order)* — 1) Respect bounded religious freedom; 2) Refer possession claims interfering with medicine to doctors; 3) Archive vanishing rural lore as folklore; 4) Avoid heavy-handed suppression without proof of harm. | `fox` (1892 Shimane, `foxfires`), `tono` (1910 Tōno kappa, `kappa`), `hundred` (*The Hundredth Flame*, Edo 1776 → 1912 file, `candle-game` / `tanuki` / `rokurokubi` / `lantern-oiwa`) | **Follow-up from Era II**: e.g., if `kokkuri` stamped *Superstition*, *Kokkuri Kaidan 3rd Printing* arrives mocking official warnings; if `mediums` stamped *Superstition*, *Aomori Prefectural Notice* arrives noting *itako* still travel village to village. | **Two Climax Hearings**: (1) **Shimane Relative (O-Haru)** on Dr. Shimamura's 1892 fox-possession report (`fox` hearing — redactable lines: *five-yen neighbor debt*, *fox accusation*, *"hysteria" diagnosis*); (2) **Edo/Tokyo Bookseller** on *The Hundredth Flame* (`hundred` finale — redactable lines: *the 100th-wick monster promise*, *the invented oil-licking creature*, *the friend's oral whistle*). |

*Note on `hundred` (*The Hundredth Flame*):* In Era III's desk stack, `hundred` opens as an interactive multi-leaf story booklet inside the dossier containing the **complete 12-passage, 5-ending Twine story** from `game/src/data/hundred-tales.js` (so all 12 passages and its 4 prints—`candle-game`, `tanuki`, `rokurokubi`, `print-shop`, `artisans`, `night-rain`, `night-procession`, `lantern-oiwa`—stay fully playable!). After reaching the epilogue inside the booklet, the player stamps the dossier and meets the **Bookseller** in the finale hearing, whose opening line reflects the player's actual Twine ending and whose 3 redactable lines concern the 1718 lamp-game rule, the oral storytellers' variant details, and the commercial booklet attribution (valid across every Twine branch).

#### 5.2a Complete Bombshell & Delayed Follow-Up Matrix (Builder Call)

**Bombshell Red-Line Triggers** (strictly grounded in each era's legal regime):
| Chapter | Case | Trigger Stamp | Scandal Dispatch Reason |
| --- | --- | --- | --- |
| **Era I (1869–71)** | `satsuma` | `religion` | Searching for closed-temple Buddhist priests directly defies Satsuma's 1869 domain closure & tablet-transfer directive. |
| **Era I (1869–71)** | `sekien` | `state` | Recommending a commercial Edo yōkai woodblock for state worship embarrasses the Jingikan review board. |
| **Era II (1873–87)** | `mediums` | `religion` | Offering official religious registration to *kuchiyose* / *itako* mediums directly contravenes the Jan. 1873 Ministry of Doctrine ban. |
| **Era II (1873–87)** | `sogoro` | `state` | Proposing a state-loyalty memorial to a peasant tax petitioner draws an immediate Home Ministry rebuke over rural agitation. |
| **Era III (1889–1912)** | `tono` | `superstition` | Launching a suppression inquiry against a published 1910 literary folklore narrative violates Article 28 restraint norms. |
| **Era III (1889–1912)** | `fox` | `state` | Routing a medical possession dispute to Fushimi Inari Shrine rank notices ignores the 1908 Home Ministry medical-interference order. |

*(Tutorial has no Bombshell so players can experiment freely. Multiple triggers in one shift consolidate into one numbered dispatch; standing by a Bombshell logs the scandal and never deadlocks progression.)*

**Delayed Follow-Up Papers (Classification Failures):**
Follow-up papers are **interactive, stampable 1-page dossiers** that enter the next era's desk stack, requiring a fresh classification and adding their own consequence + Archive Ledger entry:
- **Era II receives up to 2 follow-ups from Tutorial / Era I:**
  - `followup-doryo` (*Ekōin Exhibition Crowd Report*): triggered if `doryo` was stamped `superstition` or `state` — crowds still pack Ekōin despite your memo.
  - `followup-sekien` (*Tokyo Bookstall Reprint Clipping*, art: `print-shop`): triggered if `sekien` was stamped `superstition` or `religion` (and used as the canonical default when jumping directly to Era II via Chapter Select) — Sekien's woodblocks keep selling as popular commodities.
- **Era III receives up to 2 follow-ups from Era II:**
  - `followup-kokkuri` (*Kokkuri Kaidan — Third Printing*, art: `kokkuri`): triggered if `kokkuri` was stamped `superstition` or `state` (and canonical default when jumping directly to Era III via Chapter Select) — popular manuals mock official warnings and multiply sales.
  - `followup-mediums` (*Aomori Itinerant Notice*, art: `night-rain`): triggered if `mediums` was stamped `superstition` or `folklore` — officials complain *itako* continue traveling village to village despite the Tokyo ban.

#### 5.2b Deterministic Hidden Ending Evaluation (Builder Call)

No numbers are shown during play. Silently in `engine.js`, three integer axes accumulate across all stamped dossiers, follow-up papers, hearings, and Bombshell responses: `obedience`, `sympathy`, and `archive`.
- **Desk & Follow-Up Stamps:** Each `(case, stamp)` adds era-inverted weights `[obedience, sympathy, archive]` (e.g., stamping `satsuma` as `state` in Era I adds `+2 obedience`; stamping `tono` as `folklore` in Era III adds `+2 archive, +1 sympathy`).
- **Witness Hearing Redactions & Dispositions:** Each redacted line adds `+1 obedience`; each preserved line adds `+1 sympathy` and `+1 archive`. Disposition adds `+2` to its corresponding axis (`Dismiss` → `obedience`, `Approve as Submitted` → `sympathy`, `Forward Carefully Preserved / Annotated` → `archive`).
- **Bombshell Choice:** `Re-work Shift` resets that shift's axes and adds `+1 obedience` on completion; `Stand by Record` adds `+2 sympathy`.
- **Ending Selection (1912 Archive Ledger):**
  1. If `archive >= obedience` **and** `archive >= sympathy` (or if `Math.abs(obedience - sympathy) <= 2` and the player filed at least 3 `folklore` entries with ≤50% of hearing lines redacted): **The Accidental Folklore Archive**.
  2. Else if `obedience > sympathy`: **The Obedient Index**.
  3. Else (`sympathy >= obedience`): **The Sympathetic Register**.

---

### 5.3 Pixel Art & Character Animation System

- **Palette:** Restrained Meiji woodblock-meets-pixel-bureau palette:
  - Desk mahogany (`#3b231b`, `#5a3828`, `#784e38`), olive/slate desk blotter (`#4e5a44`, `#26343d`), aged washi (`#e5dec9`, `#cfc5aa`), sumi ink (`#171c22`), vermilion hanko ink (`#9e342b`), indigo ink (`#25445e`), ochre brass (`#c49a52`), parchment sage (`#9aa58f`).
- **Original Pixel Assets (Generated via deterministic script `scripts/generate-pixel-art.mjs` using pure PNG generation / ImageMagick):**
  - Stored under `game/desk/sprites/` as clean PNGs (reusable in Unity 2D with point filtering!):
    - **6 Animated Character Sprite Sheets** (each 64×64 per frame, horizontal strip of 5 frames: `idle1`, `idle2_breathe`, `blink`, `talk`, `shocked`, plus optional `pleased` 6th frame):
      1. `char-nakamura.png` — Section Chief Nakamura (mustachioed Meiji senior clerk in dark haori & stiff collar)
      2. `char-clerk.png` — Player's Junior Clerk (glasses, indigo haori, holding brush — matching the existing clerk identity)
      3. `char-kiyo.png` — Satsuma Family Elder (older woman in plain indigo kimono holding a wrapped wooden box)
      4. `char-genji.png` — Hiratsuka Petitioner (weathered rural village leader in cotton haori & straw-hat cord)
      5. `char-oharu.png` — Shimane Relative (worried young rural woman in striped kasuri kimono)
      6. `char-bookseller.png` — Tokyo Bookseller (bespectacled Edo-born print merchant with stitched booklet)
    - **Desk Props & Tools** (`sprites/props/`):
      - 4 carved wooden hanko stamps (`stamp-superstition.png`, `stamp-religion.png`, `stamp-state.png`, `stamp-folklore.png`) + 4 pixelated ink-impression overlays (`ink-superstition.png`, etc.)
      - Sumi brush cursor (`brush-tool.png`), Undo slip (`undo-slip.png`), Timecard (`timecard.png`), Turn-in Tray (`tray.png`), File Stack (`stack.png`), Window background frames (rain / evening glow / overcast)
  - **Animations:**
    - Sprite-sheet frame cycling via CSS `steps()` / JS state machine (character blinks periodically, switches to `talk` frame while typewriter text prints, jumps to `shocked` when a sensitive line is redacted, shifts to `pleased` if preserved).
    - Rain streaks & warm lantern flicker outside the office window (`prefers-reduced-motion` pauses all loops).
    - Stamp lift, hover shadow, and impact bounce + dust/ink micro-shake on paper press.
    - Paper slide-in from stack and swipe into `提出!` tray.
    - Menu button censor-bar strikethrough animation on hover/focus.

---

### 5.4 Technical Architecture & File Layout

```text
game/desk/
├── index.html             # Static entry point
├── desk.css               # Pixel-art UI, responsive scaling, animations, reduced-motion
├── engine.js              # Pure state machine (chapters, queues, follow-ups, redactions, bombshells, endings, save/load)
├── audio.js               # Ambient evening-register.ogg + Web Audio Foley (stamp, swipe, brush, punch, bombshell)
├── brush.js               # HTML5 Canvas freehand sumi-brush renderer + ReactionBox intersection + Signature check + Undo
├── ui.js                  # Screen controller (Title, Briefing, Desk Mode A, Hearing Mode B, Consequences, Bombshell, Ledger)
├── data/
│   ├── chapters.js        # Tutorial + 3 Meiji Eras (gazette briefings, slide-out Rules, bombshell rules)
│   ├── dossiers.js        # All 11 cases + delayed Classification Failure follow-up papers (with citations & art IDs)
│   └── hearings.js        # Chief Nakamura tutorial + 4 witness hearings (passages, ReactionBoxes, live dialogue, endings)
└── sprites/               # Generated standalone pixel-art PNG sprite sheets & props (Unity-ready)

scripts/
├── generate-pixel-art.mjs # Deterministic pixel-art PNG generator (outputs game/desk/sprites/)
├── build.mjs              # Updated: builds game/desk/ -> dist/, archives game/circuit/ -> dist/archive/circuit/
├── package-game.py        # Packages dist/ (excluding archive/) into dist/ghost-god-go.zip
└── test-desk.mjs          # Automated tests: data integrity, citations, art refs, state machine, follow-ups, bombshells, all 3 endings
```

---

## 6. What Is Left to the Builder

- Exact pixel dimensions and layout breakpoints so the 480×300 aesthetic scales smoothly to desktop (`1280×800`, `1440×900`) and mobile (`390×844`) without horizontal overflow or illegible prose.
- Exact stroke-coverage threshold for `ReactionBox` hit detection (e.g., ≥25% horizontal overlap of a passage rect triggers redaction) and signature-box minimum stroke length.
- Specific prose polish for the 4 follow-up Classification Failure dispatches and live witness dialogue lines, staying strictly within the cited evidence in `research/encounters-draft.md` and labeling all fictional exchanges clearly.
- Synthesized Web Audio envelopes for the brush scratch, timecard punch, paper swipe, stamp thud, and bombshell sting.
