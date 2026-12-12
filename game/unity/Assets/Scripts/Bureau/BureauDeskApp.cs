using System;
using System.Collections.Generic;
using UnityEngine;

namespace GhostGodGo.Bureau
{
    public class BureauDeskApp : MonoBehaviour
    {
        private const string PrefReduced = "GhostGodGo.BureauDesk.ReducedMotion";

        // Palette matching The Censor's Desk & Meiji woodblock tones
        private static readonly Color ColInk = new Color32(23, 28, 34, 255);             // #171C22
        private static readonly Color ColInkSoft = new Color32(58, 62, 68, 255);
        private static readonly Color ColBookTan = new Color32(175, 158, 148, 255);      // #AF9E94
        private static readonly Color ColBookEdge = new Color32(126, 108, 98, 255);
        private static readonly Color ColBookStitch = new Color32(102, 86, 78, 255);
        private static readonly Color ColCrimson = new Color32(97, 38, 56, 255);         // #612638
        private static readonly Color ColCrimsonBright = new Color32(158, 52, 43, 255);  // #9E342B
        private static readonly Color ColNewsPaper = new Color32(227, 221, 209, 255);    // #E3DDD1
        private static readonly Color ColWashi = new Color32(229, 222, 201, 255);        // #E5DEC9
        private static readonly Color ColWashiWarm = new Color32(212, 185, 165, 255);    // #D4B9A5
        private static readonly Color ColRulesBg = new Color32(186, 176, 137, 255);      // #BAB089
        private static readonly Color ColRulesDark = new Color32(142, 133, 98, 255);
        private static readonly Color ColOchre = new Color32(196, 154, 82, 255);         // #C49A52
        private static readonly Color ColIndigo = new Color32(37, 68, 94, 255);          // #25445E
        private static readonly Color ColGreen = new Color32(50, 92, 74, 255);           // #325C4A
        private static readonly Color ColPaperWhite = new Color32(246, 242, 232, 255);

        private BureauDatabase _db;
        private BureauState _state;
        private BureauAudio _audio;
        private BureauSceneVisuals _visuals;

        private Font _sansFont;
        private Font _serifFont;
        private Font _kanjiFont;
        private Font _timesFont;
        private Font _cjkReadableFont;
        private readonly Dictionary<string, Texture2D> _artCache = new Dictionary<string, Texture2D>();
        private readonly Dictionary<string, GUIStyle> _styleCache = new Dictionary<string, GUIStyle>();

        private string _loadError = "";
        private bool _reducedMotion;

        // Menu state
        private string _menuOverlay = ""; // "", "chapters", "colophon", "sound"
        private string _hoveredMenuId = "";
        private float _hoverStrikeProgress;
        private Vector2 _colophonScroll;

        // Briefing & Typewriter state
        private string _typeTarget = "";
        private float _typeShown;
        private float _typeTickAccum;

        // Desk Mode A state
        private string _heldHeading = "";
        private string _hoveredStampHeading = "";
        private string _lastTooltipHeading = "";
        private float _stampTooltipAlpha;
        private bool _manualOpen;
        private bool _deskBrushMode;
        private float _stampPressTimer;
        private Vector2 _stampPressPos;
        private float _integrityFlashTimer;
        private string _stampBlockMessage = "";
        private float _stampBlockTimer;
        private bool _rulesOpen;
        private float _rulesSlide; // 0 = closed, 1 = open
        private bool _showingExtraTab;
        private bool _showBookletNote;
        private Vector2 _dossierScroll;
        private Vector2 _rulesScroll;
        private bool _tutorialOpenedRules;
        private string _deskToast = "";
        private float _deskToastTimer;

        // Consequences / Evening Returns state
        private int _consequenceIdx;
        private bool _consequenceNoteOpen;
        private Vector2 _consequenceScroll;

        // Hearing Mode B state
        private bool _brushActive = true;
        private bool _isDrawingStroke;
        private BrushStrokeData _currentStroke;
        private readonly HashSet<string> _manualRedactedIds = new HashSet<string>();
        private bool _manualSigned;
        private readonly Dictionary<string, Rect> _passageRects = new Dictionary<string, Rect>();
        private Rect _signBoxRect = new Rect(330f, 152f, 128f, 76f);
        private Rect _petitionWorkRect = new Rect(480f, 34f, 376f, 538f);
        private bool _inHearingClosing;

        // Lightbox / Historian modal state
        private bool _lightboxOpen;
        private string _lightboxArtId = "";
        private string _lightboxTitle = "";
        private string _lightboxDocumented = "";
        private string _lightboxSource = "";
        private Vector2 _lightboxScroll;

        // Ledger state
        private Vector2 _ledgerScroll;

        // Deferred GUI action so layout doesn't mutate mid-OnGUI
        private Action _pendingAction;

        private void Awake()
        {
            Application.targetFrameRate = 60;

            _audio = gameObject.AddComponent<BureauAudio>();
            _audio.Initialize();

            _visuals = gameObject.AddComponent<BureauSceneVisuals>();
            _visuals.Initialize();

            Font latinPixel = Resources.Load<Font>("Type/DeskPixelLatin");
            Font kanjiPixel = Resources.Load<Font>("Type/DeskPixel");
            _kanjiFont = kanjiPixel != null ? kanjiPixel : Resources.Load<Font>("Type/DeskSans");
            _sansFont = latinPixel != null ? latinPixel : _kanjiFont;
            _serifFont = latinPixel != null ? latinPixel : _kanjiFont;
            _timesFont = Resources.Load<Font>("Type/DeskTimes");
            if (_timesFont == null) _timesFont = Resources.Load<Font>("Type/DeskSerif");
            _cjkReadableFont = Resources.Load<Font>("Type/DeskSans");
            if (_cjkReadableFont == null) _cjkReadableFont = _kanjiFont;
            _reducedMotion = PlayerPrefs.GetInt(PrefReduced, 0) == 1;
            _visuals.ReducedMotion = _reducedMotion;

            if (EnableLanguageSwitcher) BureauLoc.LoadSaved();
            else BureauLoc.SetLanguage("en");
            LoadDatabase();
            _state = new BureauState(_db);
            _state.Load();

            // Cold-open typewriter intro before landing on Bureau's Log menu
            _showingIntro = true;
            _showingTitle = true;
            StartTypewriter(BureauLoc.T("intro_script"));
            SyncVisualMode();
        }

        private void OnDisable()
        {
            Cursor.visible = true;
        }

        private void OnApplicationQuit()
        {
            Cursor.visible = true;
        }

        private void LoadDatabase()
        {
            _loadError = "";
            string resPath = BureauLoc.DataResourcePath();
            TextAsset asset = Resources.Load<TextAsset>(resPath);
            if (asset == null && resPath != "Data/BureauData")
                asset = Resources.Load<TextAsset>("Data/BureauData");
            if (asset == null) asset = Resources.Load<TextAsset>("BureauData");
            if (asset == null || string.IsNullOrEmpty(asset.text))
            {
                _loadError = BureauLoc.T("err_missing");
                _db = new BureauDatabase();
                _db.BuildIndex();
                return;
            }

            try
            {
                _db = JsonUtility.FromJson<BureauDatabase>(asset.text);
                if (_db == null) _db = new BureauDatabase();
                _db.BuildIndex();
            }
            catch (Exception ex)
            {
                _loadError = BureauLoc.Tf("err_parse", ex.Message);
                _db = new BureauDatabase();
                _db.BuildIndex();
            }
        }

        private void SwitchLanguage(string langCode)
        {
            if (string.IsNullOrEmpty(langCode) || langCode == BureauLoc.Current) return;

            bool wasComplete = IsTypewriterComplete();
            BureauLoc.SetLanguage(langCode);
            LoadDatabase();
            if (_state != null) _state.SetDatabase(_db);
            _styleCache.Clear();

            if (_showingIntro)
            {
                StartTypewriter(BureauLoc.T("intro_script"));
                if (wasComplete) FinishTypewriter();
            }
            else if (!IsShowingTitle && _state != null)
            {
                string st = _state.Data.stage;
                if (st == "briefing")
                {
                    ChapterData ch = _state.CurrentChapter;
                    if (ch != null)
                    {
                        StartTypewriter(ch.briefingBody);
                        if (wasComplete) FinishTypewriter();
                    }
                }
                else if (st == "ending")
                {
                    StartTypewriter(GetEndingEpilogue(_state.ComputeEnding().endingId));
                    if (wasComplete) FinishTypewriter();
                }
                else if (st == "hearing")
                {
                    HearingData h = _db.GetHearing(_state.Data.activeHearingId);
                    if (h != null)
                    {
                        if (_inHearingClosing)
                        {
                            int cut = _state.Data.redactedIds != null ? _state.Data.redactedIds.Count : 0;
                            string closing = cut > 0
                                ? (!string.IsNullOrEmpty(h.closingRedacted) ? h.closingRedacted : BureauLoc.T("hearing_closing_redacted_fallback"))
                                : (!string.IsNullOrEmpty(h.closingUnredacted) ? h.closingUnredacted : BureauLoc.T("hearing_closing_unredacted_fallback"));
                            StartTypewriter(closing);
                        }
                        else
                        {
                            StartTypewriter(BuildHearingOpening(h));
                        }
                        if (wasComplete) FinishTypewriter();
                    }
                }
            }

            if (_audio != null) _audio.Play("swipe", 0.05f, 0.75f);
        }

        private Texture2D GetArtworkTexture(string artId)
        {
            if (string.IsNullOrEmpty(artId)) return null;
            if (_artCache.TryGetValue(artId, out Texture2D cached)) return cached;

            Texture2D tex = Resources.Load<Texture2D>("Art/" + artId);
            if (tex == null) tex = Resources.Load<Texture2D>("Sprites/" + artId);
            _artCache[artId] = tex;
            return tex;
        }

        private bool IsShowingTitle
        {
            get { return _showingTitle || _state == null || _state.Data.stage == "title"; }
        }
        private bool _showingIntro = true;
        private bool _showingTitle = true;

        private void Update()
        {
            float dt = Time.unscaledDeltaTime;

            // Hover strikethrough animation (117ms sweep matching The Censor's Desk)
            if (!string.IsNullOrEmpty(_hoveredMenuId))
            {
                if (_reducedMotion) _hoverStrikeProgress = 1f;
                else _hoverStrikeProgress = Mathf.MoveTowards(_hoverStrikeProgress, 1f, dt / 0.117f);
            }
            else
            {
                _hoverStrikeProgress = 0f;
            }

            // Stamp hover tooltip 150ms fade-in
            if (!_manualOpen && !_lightboxOpen && !string.IsNullOrEmpty(_hoveredStampHeading))
            {
                if (_hoveredStampHeading != _lastTooltipHeading)
                {
                    _lastTooltipHeading = _hoveredStampHeading;
                    _stampTooltipAlpha = _reducedMotion ? 1f : 0f;
                }
                if (_reducedMotion) _stampTooltipAlpha = 1f;
                else _stampTooltipAlpha = Mathf.MoveTowards(_stampTooltipAlpha, 1f, dt / 0.15f);
            }
            else
            {
                _lastTooltipHeading = "";
                _stampTooltipAlpha = 0f;
            }

            // Slide-out Era Rules sheet (240ms smooth travel)
            float rulesTarget = _rulesOpen ? 1f : 0f;
            if (_reducedMotion) _rulesSlide = rulesTarget;
            else _rulesSlide = Mathf.MoveTowards(_rulesSlide, rulesTarget, dt / 0.24f);

            // Pause all timed events while the Bureau Manual overlay or Chapter Intro screen is open
            bool timersPaused = _manualOpen || (!IsShowingTitle && _state != null && _state.Data.stage == "chapter-intro");
            if (!timersPaused)
            {
                // Stamp press impact rebound timer (210ms)
                if (_stampPressTimer > 0f)
                    _stampPressTimer = Mathf.Max(0f, _stampPressTimer - dt);

                // Archive integrity flash & conflict block timers
                if (_integrityFlashTimer > 0f)
                    _integrityFlashTimer = Mathf.Max(0f, _integrityFlashTimer - dt);
                if (_stampBlockTimer > 0f)
                    _stampBlockTimer = Mathf.Max(0f, _stampBlockTimer - dt);

                // Desk toast notification fade
                if (_deskToastTimer > 0f)
                    _deskToastTimer = Mathf.Max(0f, _deskToastTimer - dt);

                // Typewriter update (Briefing & Hearing)
                if (!string.IsNullOrEmpty(_typeTarget) && _typeShown < _typeTarget.Length)
                {
                    if (_reducedMotion)
                    {
                        _typeShown = _typeTarget.Length;
                    }
                    else
                    {
                        float prev = _typeShown;
                        _typeShown = Mathf.Min(_typeTarget.Length, _typeShown + dt * 44f);
                        _typeTickAccum += (_typeShown - prev);
                        if (_typeTickAccum >= 2.8f)
                        {
                            _typeTickAccum = 0f;
                            _audio.Play("tick", 0.08f, 0.35f);
                        }
                    }
                }
            }

            bool isTypingHearing = !_manualOpen && !IsShowingTitle && _state != null && _state.Data.stage == "hearing"
                && !string.IsNullOrEmpty(_typeTarget) && _typeShown < _typeTarget.Length - 0.5f;
            _visuals.SetHearingTalking(isTypingHearing);

            // Keyboard shortcuts (Escape closes manual / lightbox / drops held stamp / closes menu overlay)
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (_manualOpen)
                {
                    _manualOpen = false;
                    _audio.Play("swipe", 0.04f, 0.7f);
                }
                else if (_lightboxOpen)
                {
                    CloseLightbox();
                }
                else if (!string.IsNullOrEmpty(_heldHeading))
                {
                    SetHeldStamp("");
                }
                else if (IsShowingTitle && !string.IsNullOrEmpty(_menuOverlay))
                {
                    _menuOverlay = "";
                }
            }

            // Right click puts wooden stamp back on rack
            if (!IsShowingTitle && _state != null && _state.Data.stage == "desk" && !string.IsNullOrEmpty(_heldHeading))
            {
                if (Input.GetMouseButtonDown(1))
                    SetHeldStamp("");
            }

            // Keep OS cursor synced cleanly
            bool hideCursor = !IsShowingTitle
                && !_lightboxOpen
                && _state != null
                && _state.Data.stage == "desk"
                && !string.IsNullOrEmpty(_heldHeading);
            if (Cursor.visible == hideCursor)
                Cursor.visible = !hideCursor;
        }

        private void SetHeldStamp(string heading)
        {
            _heldHeading = heading ?? "";
            if (!string.IsNullOrEmpty(_heldHeading))
                _audio.Play("pickup", 0.05f, 0.8f);
            SyncDeskVisualProps();
        }

        private void ShowToast(string message, float seconds = 2.6f)
        {
            _deskToast = message;
            _deskToastTimer = seconds;
        }

        private void StartTypewriter(string text)
        {
            _typeTarget = text ?? "";
            _typeShown = _reducedMotion ? _typeTarget.Length : 0f;
            _typeTickAccum = 0f;
        }

        private string VisibleTypeText()
        {
            if (string.IsNullOrEmpty(_typeTarget)) return "";
            int count = Mathf.Clamp(Mathf.FloorToInt(_typeShown), 0, _typeTarget.Length);
            return _typeTarget.Substring(0, count);
        }

        private bool IsTypewriterComplete()
        {
            return string.IsNullOrEmpty(_typeTarget) || _typeShown >= _typeTarget.Length - 0.1f;
        }

        private void FinishTypewriter()
        {
            if (!string.IsNullOrEmpty(_typeTarget))
                _typeShown = _typeTarget.Length;
        }

        private void SyncVisualMode()
        {
            SetHeldStamp("");
            _isDrawingStroke = false;
            _currentStroke = null;

            if (IsShowingTitle)
            {
                _visuals.SetMode(BureauVisualMode.Menu);
                _audio.SetDucked(false);
                return;
            }

            string st = _state.Data.stage;
            switch (st)
            {
                case "chapter-intro":
                    _visuals.SetMode(BureauVisualMode.Briefing);
                    _audio.SetDucked(true);
                    break;
                case "briefing":
                    _visuals.SetMode(BureauVisualMode.Briefing);
                    _audio.SetDucked(true);
                    ChapterData ch = _state.CurrentChapter;
                    if (ch != null) StartTypewriter(ch.briefingBody);
                    break;
                case "desk":
                    _visuals.SetMode(BureauVisualMode.OfficeDesk);
                    _audio.SetDucked(false);
                    SyncDeskVisualProps();
                    break;
                case "consequences":
                case "bombshell":
                case "review":
                case "petition":
                case "audit":
                case "chapter-done":
                case "ending":
                case "credits":
                    _visuals.SetMode(BureauVisualMode.Briefing);
                    _audio.SetDucked(true);
                    if (st == "bombshell" || st == "review" || st == "petition" || st == "audit")
                        _audio.Play("bombshell", 0.02f, 0.9f);
                    if (st == "ending") StartTypewriter(GetEndingEpilogue(_state.ComputeEnding().endingId));
                    break;
                case "hearing":
                    _visuals.SetMode(BureauVisualMode.HearingRoom);
                    _audio.SetDucked(true);
                    EnterActiveHearing();
                    break;
                case "ledger":
                    _visuals.SetMode(BureauVisualMode.Ledger);
                    _audio.SetDucked(false);
                    _ledgerScroll = Vector2.zero;
                    break;
                default:
                    _visuals.SetMode(BureauVisualMode.Menu);
                    _audio.SetDucked(false);
                    break;
            }
        }

        private void SyncDeskVisualProps()
        {
            if (_state == null || _visuals == null) return;
            bool isTutorial = _state.Data.chapterId == "tutorial";
            int stackCount = _state.Data.stack != null ? _state.Data.stack.Count : 0;
            bool hasActive = !string.IsNullOrEmpty(_state.Data.activeDossierId);
            bool canTurnIn = hasActive && !string.IsNullOrEmpty(_state.Data.activeStamp);
            bool canClockOut = !hasActive && stackCount == 0;
            _visuals.SyncDeskProps(stackCount, canTurnIn, canClockOut, _heldHeading, isTutorial, "char-clerk");
        }

        private void EnterActiveHearing()
        {
            _visuals.ClearAllStrokes();
            _manualRedactedIds.Clear();
            _manualSigned = _state.Data.signed;
            if (_state.Data.redactedIds != null)
            {
                for (int i = 0; i < _state.Data.redactedIds.Count; i++)
                    _manualRedactedIds.Add(_state.Data.redactedIds[i]);
            }
            _passageRects.Clear();
            _brushActive = true;
            _isDrawingStroke = false;
            _currentStroke = null;
            _inHearingClosing = false;

            HearingData h = _db.GetHearing(_state.Data.activeHearingId);
            if (h == null) return;

            _visuals.ConfigureHearing(h.spriteId, h.weather);
            _visuals.SetHearingToolHighlight(_brushActive);

            StartTypewriter(BuildHearingOpening(h));
        }

        private string BuildHearingOpening(HearingData h)
        {
            if (h == null) return "";
            string opening = "";
            FiledDossierRecord related = _state.FindFiledDossier(h.relatedCaseId);
            if (related != null)
            {
                if (!string.IsNullOrEmpty(related.twineEnding))
                {
                    string endingReact = h.GetEndingReaction(related.twineEnding);
                    if (!string.IsNullOrEmpty(endingReact))
                        opening = endingReact + " ";
                }
                string stampReact = h.GetStampReaction(related.heading);
                if (!string.IsNullOrEmpty(stampReact))
                    opening += stampReact + " ";
            }
            opening += h.openingBase ?? "";
            return opening.Trim();
        }

        private void OpenLightbox(string artId, string title, string documented, string source)
        {
            SetHeldStamp("");
            _lightboxArtId = artId ?? "";
            _lightboxTitle = title ?? "";
            _lightboxDocumented = documented ?? "";
            _lightboxSource = source ?? "";
            _lightboxScroll = Vector2.zero;
            _lightboxOpen = true;
            _audio.SetDucked(true);
            _audio.Play("swipe", 0.04f, 0.7f);
        }

        private void CloseLightbox()
        {
            _lightboxOpen = false;
            if (!IsShowingTitle && _state != null && _state.Data.stage == "desk")
                _audio.SetDucked(false);
        }

        // --- Navigation Actions ---

        private void ActionStartStory()
        {
            _audio.EnsureMusicPlaying();
            _audio.Play("swipe");
            _showingTitle = false;
            _menuOverlay = "";
            _tutorialOpenedRules = false;
            _rulesOpen = false;
            _rulesSlide = 0f;
            _state.ResetCareer("Clerk");
            _state.StartChapter("tutorial");
            SyncVisualMode();
        }

        private void ActionContinueCareer()
        {
            _audio.EnsureMusicPlaying();
            _audio.Play("swipe");
            _showingTitle = false;
            _menuOverlay = "";
            SyncVisualMode();
        }

        private void ActionStartChapter(string chapterId)
        {
            _audio.EnsureMusicPlaying();
            _audio.Play("swipe");
            _showingTitle = false;
            _menuOverlay = "";
            _tutorialOpenedRules = false;
            _rulesOpen = false;
            _rulesSlide = 0f;
            _consequenceIdx = 0;
            _state.StartChapter(chapterId);
            SyncVisualMode();
        }

        private void ActionReturnToTitle()
        {
            SetHeldStamp("");
            _lightboxOpen = false;
            _showingTitle = true;
            _menuOverlay = "";
            _audio.Play("swipe");
            SyncVisualMode();
        }

        // --- GUI Rendering (Locked to 960x600 Virtual Pixel Space) ---

        private void OnGUI()
        {
            Rect vp = _visuals.ViewportScreenRect;
            float scale = _visuals.ViewportScale;
            if (vp.width <= 1f || vp.height <= 1f) return;

            Matrix4x4 prevMatrix = GUI.matrix;
            GUI.matrix = Matrix4x4.TRS(new Vector3(vp.x, vp.y, 0f), Quaternion.identity, new Vector3(scale, scale, 1f));
            GUI.BeginGroup(new Rect(0f, 0f, BureauSceneVisuals.VirtualWidth, BureauSceneVisuals.VirtualHeight));

            if (!string.IsNullOrEmpty(_loadError))
            {
                DrawLoadError();
            }
            else if (_showingIntro)
            {
                DrawIntroScreen();
            }
            else if (IsShowingTitle)
            {
                DrawMenuScreen();
            }
            else
            {
                switch (_state.Data.stage)
                {
                    case "chapter-intro": DrawChapterIntroScreen(); break;
                    case "briefing": DrawBriefingScreen(); break;
                    case "desk": DrawDeskModeA(); break;
                    case "consequences": DrawConsequencesScreen(); break;
                    case "bombshell": DrawBombshellScreen(); break;
                    case "review": DrawPerformanceReviewScreen(); break;
                    case "petition": DrawPetitionDoorScreen(); break;
                    case "audit": DrawAuditScreen(); break;
                    case "hearing": DrawHearingModeB(); break;
                    case "chapter-done": DrawChapterDoneScreen(); break;
                    case "ending": DrawEndingScreen(); break;
                    case "ledger": DrawLedgerScreen(); break;
                    case "credits": DrawCreditsScreen(); break;
                    default: DrawMenuScreen(); break;
                }
            }

            if (_manualOpen)
                DrawManualOverlay();

            if (_lightboxOpen)
                DrawLightboxModal();

            // Draw held stamp cursor on top of everything in Mode A
            if (!IsShowingTitle && !_lightboxOpen && !_manualOpen && _state != null && _state.Data.stage == "desk" && !string.IsNullOrEmpty(_heldHeading))
                DrawHeldStampCursor();

            GUI.EndGroup();
            GUI.matrix = prevMatrix;

            if (_pendingAction != null)
            {
                Action act = _pendingAction;
                _pendingAction = null;
                act();
            }
        }

        private void DrawLoadError()
        {
            Rect box = new Rect(180f, 210f, 600f, 180f);
            DrawPixelPanel(box, ColNewsPaper, ColCrimsonBright, 3f);
            GUI.Label(new Rect(box.x + 20f, box.y + 18f, box.width - 40f, 30f), BureauLoc.T("err_title"), GetStyle(18, ColCrimsonBright, true, TextAnchor.MiddleCenter));
            GUI.Label(new Rect(box.x + 24f, box.y + 58f, box.width - 48f, 100f), _loadError, GetStyle(14, ColInk, false, TextAnchor.UpperCenter));
        }

        // =====================================================================
        // SCREEN 0: COLD-OPEN TYPEWRITER INTRO PAGE
        // =====================================================================

        private void DrawIntroScreen()
        {
            Rect sheet = new Rect(130f, 54f, 700f, 492f);
            Fill(new Rect(sheet.x + 8f, sheet.y + 8f, sheet.width, sheet.height), new Color(0f, 0f, 0f, 0.55f));
            DrawPixelPanel(sheet, ColNewsPaper, ColInk, 3f);
            DrawPixelBorder(new Rect(sheet.x + 5f, sheet.y + 5f, sheet.width - 10f, sheet.height - 10f), ColBookEdge, 1f);

            GUI.Label(new Rect(sheet.x + 24f, sheet.y + 18f, sheet.width - 196f, 24f),
                BureauLoc.T("intro_header"), GetStyle(14, ColCrimson, true, TextAnchor.MiddleLeft));
            GUI.Label(new Rect(sheet.x + 24f, sheet.y + 42f, sheet.width - 196f, 18f),
                BureauLoc.T("intro_subtitle"), GetStyle(11, ColInkSoft, false, TextAnchor.MiddleLeft));
            DrawLanguageSwitcher(new Rect(sheet.xMax - 166f, sheet.y + 18f, 142f, 26f));
            Fill(new Rect(sheet.x + 24f, sheet.y + 68f, sheet.width - 48f, 2f), ColCrimson);

            bool finished = _typeShown >= _typeTarget.Length - 0.5f;
            int shownChars = Mathf.Clamp(Mathf.FloorToInt(_typeShown), 0, _typeTarget.Length);
            string caret = (!finished || (Mathf.FloorToInt(Time.unscaledTime * 2.2f) % 2 == 0)) ? " _" : "";
            string visibleText = _typeTarget.Substring(0, shownChars) + caret;

            Rect bodyRect = new Rect(sheet.x + 26f, sheet.y + 84f, sheet.width - 52f, 326f);
            GUI.Label(bodyRect, visibleText, GetStyle(14, ColInk, false, TextAnchor.UpperLeft));

            if (!finished && (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return)))
            {
                _typeShown = _typeTarget.Length;
                _audio.Play("punch");
            }
            else if (finished && (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return)))
            {
                _pendingAction = () => { _showingIntro = false; _audio.Play("paper"); };
            }

            Fill(new Rect(sheet.x + 24f, sheet.yMax - 68f, sheet.width - 48f, 1f), ColBookEdge);
            GUI.Label(new Rect(sheet.x + 26f, sheet.yMax - 54f, 380f, 34f),
                finished ? BureauLoc.T("intro_hint_done") : BureauLoc.T("intro_hint_typing"),
                GetStyle(11, ColInkSoft, false, TextAnchor.MiddleLeft));

            Rect enterBtn = new Rect(sheet.xMax - 238f, sheet.yMax - 54f, 214f, 34f);
            if (DrawPixelButton(enterBtn, finished ? BureauLoc.T("intro_btn_enter") : BureauLoc.T("intro_btn_skip"), ColCrimson, ColPaperWhite))
            {
                if (!finished)
                {
                    _typeShown = _typeTarget.Length;
                    _audio.Play("punch");
                }
                else
                {
                    _pendingAction = () => { _showingIntro = false; _audio.Play("paper"); };
                }
            }
        }

        // =====================================================================
        // SCREEN 1: MENU ("BUREAU'S LOG" — vertical warm-tan book + crimson plaque)
        // =====================================================================

        private void DrawMenuScreen()
        {
            // Persistent live language switcher in top-right corner of menu viewport
            DrawLanguageSwitcher(new Rect(804f, 10f, 144f, 26f));

            if (_menuOverlay == "chapters")
            {
                DrawChapterSelectOverlay();
                return;
            }
            if (_menuOverlay == "colophon")
            {
                DrawColophonOverlay();
                return;
            }
            if (_menuOverlay == "sound")
            {
                DrawSoundOverlay();
                return;
            }

            // Centered vertical bound ledger book (#AF9E94)
            Rect book = new Rect(324f, 40f, 312f, 520f);
            // Book drop shadow
            Fill(new Rect(book.x + 8f, book.y + 8f, book.width, book.height), new Color(0f, 0f, 0f, 0.45f));
            // Book body + crisp 2px pixel outline
            DrawPixelPanel(book, ColBookTan, ColInk, 3f);
            // Left spine panel
            Fill(new Rect(book.x + 3f, book.y + 3f, 24f, book.height - 6f), ColBookEdge);
            // Dotted vertical binding stitch
            for (float sy = book.y + 14f; sy < book.yMax - 14f; sy += 12f)
                Fill(new Rect(book.x + 28f, sy, 3f, 6f), ColBookStitch);

            // Deep crimson title plaque (#612638)
            Rect plaque = new Rect(book.x + 48f, book.y + 36f, book.width - 68f, 118f);
            DrawPixelPanel(plaque, ColCrimson, ColInk, 2f);
            DrawPixelBorder(new Rect(plaque.x + 5f, plaque.y + 5f, plaque.width - 10f, plaque.height - 10f), ColOchre, 1f);
            GUI.Label(new Rect(plaque.x + 8f, plaque.y + 14f, plaque.width - 16f, 24f), BureauLoc.T("menu_kicker"), GetStyle(14, ColWashi, false, TextAnchor.MiddleCenter));
            GUI.Label(new Rect(plaque.x + 8f, plaque.y + 40f, plaque.width - 16f, 36f), BureauLoc.T("menu_title"), GetStyle(24, ColPaperWhite, true, TextAnchor.MiddleCenter));
            GUI.Label(new Rect(plaque.x + 8f, plaque.y + 82f, plaque.width - 16f, 22f), BureauLoc.T("menu_subtitle"), GetStyle(10, ColOchre, false, TextAnchor.MiddleCenter));

            // Menu buttons with animated crimson strikethrough bar on hover
            float bx = book.x + 62f;
            float bw = book.width - 94f;
            float by = plaque.yMax + 34f;
            float bh = 38f;
            float gap = 10f;

            Vector2 mouse = Event.current.mousePosition;
            string currentHover = "";

            if (_state != null && _state.HasResumableCareer())
            {
                if (DrawMenuStrikeButton("continue", new Rect(bx, by, bw, bh), BureauLoc.T("menu_continue"), mouse, ref currentHover))
                    _pendingAction = ActionContinueCareer;
                by += bh + gap;
            }

            if (DrawMenuStrikeButton("chapters", new Rect(bx, by, bw, bh), BureauLoc.T("menu_chapters"), mouse, ref currentHover))
                _pendingAction = () => { _audio.Play("swipe"); _menuOverlay = "chapters"; };
            by += bh + gap;

            if (DrawMenuStrikeButton("colophon", new Rect(bx, by, bw, bh), BureauLoc.T("menu_colophon"), mouse, ref currentHover))
                _pendingAction = () => { _audio.Play("swipe"); _menuOverlay = "colophon"; _colophonScroll = Vector2.zero; };
            by += bh + gap;

            string soundLbl = _audio.Muted ? BureauLoc.T("menu_sound_off") : BureauLoc.T("menu_sound_on");
            if (DrawMenuStrikeButton("sound", new Rect(bx, by, bw, bh), soundLbl, mouse, ref currentHover))
                _pendingAction = () => { _audio.Play("swipe"); _menuOverlay = "sound"; };
            by += bh + gap;

            if (DrawMenuStrikeButton("quit", new Rect(bx, by, bw, bh), BureauLoc.T("menu_quit"), mouse, ref currentHover))
                _pendingAction = () => { Application.Quit(); ShowToast(BureauLoc.T("menu_quit_toast")); };

            if (Event.current.type == EventType.Repaint && currentHover != _hoveredMenuId)
            {
                _hoveredMenuId = currentHover;
                _hoverStrikeProgress = 0f;
                if (!string.IsNullOrEmpty(currentHover))
                    _audio.Play("hover", 0.05f, 0.5f);
            }

            GUI.Label(new Rect(book.x + 36f, book.yMax - 30f, book.width - 48f, 20f), BureauLoc.T("menu_footer"), GetStyle(10, ColInkSoft, false, TextAnchor.MiddleCenter));
        }

        private bool DrawMenuStrikeButton(string id, Rect r, string label, Vector2 mouse, ref string hoveredId)
        {
            bool hover = r.Contains(mouse);
            if (hover) hoveredId = id;

            DrawPixelPanel(r, hover ? ColNewsPaper : ColWashi, ColInk, 2f);
            GUI.Label(r, label, GetStyle(15, ColInk, true, TextAnchor.MiddleCenter));

            if (hover && _hoveredMenuId == id)
            {
                float barW = (r.width - 20f) * Mathf.Clamp01(_hoverStrikeProgress);
                Fill(new Rect(r.x + 10f, r.yMax - 6f, barW, 4f), ColCrimson);
            }

            return GUI.Button(r, GUIContent.none, GUIStyle.none);
        }

        private void DrawChapterSelectOverlay()
        {
            Rect card = new Rect(150f, 54f, 660f, 492f);
            Fill(new Rect(card.x + 8f, card.y + 8f, card.width, card.height), new Color(0f, 0f, 0f, 0.45f));
            DrawPixelPanel(card, ColBookTan, ColInk, 3f);

            Rect hdr = new Rect(card.x + 18f, card.y + 18f, card.width - 36f, 46f);
            DrawPixelPanel(hdr, ColCrimson, ColInk, 2f);
            GUI.Label(hdr, BureauLoc.T("chap_header"), GetStyle(18, ColPaperWhite, true, TextAnchor.MiddleCenter));

            float y = hdr.yMax + 18f;
            if (_db != null && _db.chapters != null)
            {
                for (int i = 0; i < _db.chapters.Length; i++)
                {
                    ChapterData ch = _db.chapters[i];
                    ChapterRecord rec = _state.GetRecord(ch.id);
                    bool done = rec != null && rec.complete;

                    Rect row = new Rect(card.x + 24f, y, card.width - 48f, 82f);
                    DrawPixelPanel(row, ColNewsPaper, ColInk, 2f);

                    Fill(new Rect(row.x + 10f, row.y + 10f, 94f, 24f), ColIndigo);
                    GUI.Label(new Rect(row.x + 10f, row.y + 10f, 94f, 24f), ch.eraLabel.ToUpperInvariant(), GetStyle(11, ColPaperWhite, true, TextAnchor.MiddleCenter));
                    GUI.Label(new Rect(row.x + 114f, row.y + 10f, 140f, 24f), ch.years, GetStyle(12, ColCrimson, true, TextAnchor.MiddleLeft));
                    if (done)
                    {
                        Fill(new Rect(row.xMax - 200f, row.y + 10f, 84f, 22f), ColGreen);
                        GUI.Label(new Rect(row.xMax - 200f, row.y + 10f, 84f, 22f), BureauLoc.T("chap_filed"), GetStyle(10, ColPaperWhite, true, TextAnchor.MiddleCenter));
                    }

                    GUI.Label(new Rect(row.x + 12f, row.y + 38f, row.width - 140f, 34f), ch.title + " — " + ch.headline, GetStyle(14, ColInk, true, TextAnchor.UpperLeft));

                    Rect openBtn = new Rect(row.xMax - 112f, row.y + 22f, 98f, 38f);
                    if (DrawPixelButton(openBtn, done ? BureauLoc.T("chap_replay") : BureauLoc.T("chap_begin"), ColCrimson, ColPaperWhite))
                    {
                        string targetId = ch.id;
                        _pendingAction = () => ActionStartChapter(targetId);
                    }
                    y += 92f;
                }
            }

            if (DrawPixelButton(new Rect(card.x + 24f, card.yMax - 50f, 130f, 34f), BureauLoc.T("btn_back"), ColWashi, ColInk))
                _pendingAction = () => { _audio.Play("swipe"); _menuOverlay = ""; };
        }

        private void DrawColophonOverlay()
        {
            Rect card = new Rect(110f, 42f, 740f, 516f);
            Fill(new Rect(card.x + 8f, card.y + 8f, card.width, card.height), new Color(0f, 0f, 0f, 0.45f));
            DrawPixelPanel(card, ColNewsPaper, ColInk, 3f);

            Rect hdr = new Rect(card.x + 16f, card.y + 16f, card.width - 32f, 42f);
            DrawPixelPanel(hdr, ColCrimson, ColInk, 2f);
            GUI.Label(hdr, BureauLoc.T("colophon_header"), GetStyle(16, ColPaperWhite, true, TextAnchor.MiddleCenter));

            Rect view = new Rect(card.x + 18f, hdr.yMax + 12f, card.width - 36f, card.height - 126f);
            float contentW = view.width - 20f;
            int artCount = (_db != null && _db.artworks != null) ? _db.artworks.Length : 0;
            float estHeight = 480f + artCount * 46f;

            _colophonScroll = GUI.BeginScrollView(view, _colophonScroll, new Rect(0f, 0f, contentW, estHeight));
            float cy = 4f;

            DrawSectionHeading(ref cy, contentW, BureauLoc.T("colophon_sec_designer"));
            DrawParagraph(ref cy, contentW, BureauLoc.T("colophon_body_designer"));

            DrawSectionHeading(ref cy, contentW, BureauLoc.T("colophon_sec_argument"));
            DrawParagraph(ref cy, contentW, BureauLoc.T("colophon_body_argument"));

            DrawSectionHeading(ref cy, contentW, BureauLoc.T("colophon_sec_sources"));
            DrawParagraph(ref cy, contentW, BureauLoc.T("colophon_body_sources"));

            if (_db != null && _db.artworks != null && _db.artworks.Length > 0)
            {
                DrawSectionHeading(ref cy, contentW, BureauLoc.Tf("colophon_sec_prints", _db.artworks.Length));
                for (int i = 0; i < _db.artworks.Length; i++)
                {
                    ArtworkData a = _db.artworks[i];
                    string line = "• " + a.title + " (" + a.date + ") — " + a.artist + ". " + a.institution
                        + (!string.IsNullOrEmpty(a.accession) ? " [" + a.accession + "]" : "")
                        + (!string.IsNullOrEmpty(a.license) ? " (" + a.license + ")" : "");
                    DrawParagraph(ref cy, contentW, line, 11);
                }
            }

            GUI.EndScrollView();

            if (DrawPixelButton(new Rect(card.x + 18f, card.yMax - 46f, 130f, 32f), BureauLoc.T("btn_back"), ColWashi, ColInk))
                _pendingAction = () => { _audio.Play("swipe"); _menuOverlay = ""; };
        }

        private void DrawSoundOverlay()
        {
            Rect card = new Rect(250f, 102f, 460f, 376f);
            Fill(new Rect(card.x + 8f, card.y + 8f, card.width, card.height), new Color(0f, 0f, 0f, 0.45f));
            DrawPixelPanel(card, ColBookTan, ColInk, 3f);

            Rect hdr = new Rect(card.x + 16f, card.y + 16f, card.width - 32f, 42f);
            DrawPixelPanel(hdr, ColCrimson, ColInk, 2f);
            GUI.Label(hdr, BureauLoc.T("sound_header"), GetStyle(15, ColPaperWhite, true, TextAnchor.MiddleCenter));

            float y = hdr.yMax + 22f;
            GUI.Label(new Rect(card.x + 28f, y, 180f, 26f), BureauLoc.Tf("sound_volume", Mathf.RoundToInt(_audio.Volume * 100f)), GetStyle(14, ColInk, true, TextAnchor.MiddleLeft));
            float newVol = GUI.HorizontalSlider(new Rect(card.x + 218f, y + 6f, 214f, 20f), _audio.Volume, 0f, 1f);
            if (Mathf.Abs(newVol - _audio.Volume) > 0.005f) _audio.Volume = newVol;

            y += 46f;
            if (DrawPixelButton(new Rect(card.x + 28f, y, card.width - 56f, 38f), _audio.Muted ? BureauLoc.T("sound_muted") : BureauLoc.T("sound_enabled"), ColNewsPaper, ColInk))
                _pendingAction = () => { _audio.Muted = !_audio.Muted; _audio.Play("pickup"); };

            y += 48f;
            if (DrawPixelButton(new Rect(card.x + 28f, y, card.width - 56f, 38f), _reducedMotion ? BureauLoc.T("sound_motion_on") : BureauLoc.T("sound_motion_off"), ColNewsPaper, ColInk))
                _pendingAction = () =>
                {
                    _reducedMotion = !_reducedMotion;
                    _visuals.ReducedMotion = _reducedMotion;
                    PlayerPrefs.SetInt(PrefReduced, _reducedMotion ? 1 : 0);
                    PlayerPrefs.Save();
                    _audio.Play("pickup");
                };

            y += 52f;
            GUI.Label(new Rect(card.x + 28f, y, 190f, 30f), BureauLoc.T("lang_label"), GetKanjiStyle(12, ColInk, TextAnchor.MiddleLeft));
            DrawLanguageSwitcher(new Rect(card.x + 226f, y, card.width - 254f, 30f));

            if (DrawPixelButton(new Rect(card.x + 28f, card.yMax - 48f, 130f, 34f), BureauLoc.T("btn_back"), ColWashi, ColInk))
                _pendingAction = () => { _audio.Play("swipe"); _menuOverlay = ""; };
        }

        // =====================================================================
        // SCREEN 2: NEWSPAPER BRIEFING (Dimmed desk + centered pixel clipping)
        // =====================================================================

        // =====================================================================
        // SCREEN 1.5: CHAPTER INTRO (Year -> Governing Office -> Directives -> Desk Memo)
        // =====================================================================

        private void DrawChapterIntroScreen()
        {
            ChapterData ch = _state.CurrentChapter;
            if (ch == null) return;

            Rect langRect = new Rect(804f, 12f, 144f, 26f);
            DrawLanguageSwitcher(langRect);

            Rect card = new Rect(104f, 44f, 752f, 512f);
            Fill(new Rect(card.x + 8f, card.y + 8f, card.width, card.height), new Color(0f, 0f, 0f, 0.62f));
            DrawPixelPanel(card, ColNewsPaper, ColInk, 3f);
            DrawPixelBorder(new Rect(card.x + 5f, card.y + 5f, card.width - 10f, card.height - 10f), ColBookEdge, 1f);

            // 1) Year Range (prominent header band)
            Rect yrBand = new Rect(card.x + 20f, card.y + 18f, card.width - 40f, 44f);
            DrawPixelPanel(yrBand, ColInk, ColOchre, 2f);
            string yrText = !string.IsNullOrEmpty(ch.introYears) ? ch.introYears : (ch.years ?? "");
            GUI.Label(yrBand, yrText, GetStyle(22, ColOchre, true, TextAnchor.MiddleCenter));

            // 2) Governing Office Name
            string office = !string.IsNullOrEmpty(ch.governingOffice) ? ch.governingOffice : (ch.eraLabel ?? "");
            GUI.Label(new Rect(card.x + 24f, yrBand.yMax + 10f, card.width - 48f, 30f),
                office, GetStyle(17, ColCrimson, true, TextAnchor.MiddleCenter));
            Fill(new Rect(card.x + 36f, yrBand.yMax + 44f, card.width - 72f, 2f), ColCrimson);

            // 3) Directive Card (max 3 bullets, data-driven #9E2B25 red bold highlights — single source of truth)
            Rect dirCard = new Rect(card.x + 24f, yrBand.yMax + 56f, card.width - 48f, 174f);
            DrawPixelPanel(dirCard, new Color32(239, 233, 220, 255), ColInk, 2f);
            Fill(new Rect(dirCard.x + 2f, dirCard.y + 2f, dirCard.width - 4f, 24f), ColCrimson);
            GUI.Label(new Rect(dirCard.x + 10f, dirCard.y + 2f, dirCard.width - 20f, 24f),
                BureauLoc.T("chapter_intro_directives"), GetStyle(10, ColPaperWhite, true, TextAnchor.MiddleLeft));

            GUI.Label(new Rect(dirCard.x + 14f, dirCard.y + 34f, dirCard.width - 28f, dirCard.height - 42f),
                FormatDirectiveBulletsRich(ch), GetRichStyle(13, ColInk, TextAnchor.UpperLeft));

            // 4) In-World Bureaucratic Desk Memo
            Rect memoCard = new Rect(card.x + 24f, dirCard.yMax + 14f, card.width - 48f, 134f);
            DrawPixelPanel(memoCard, ColWashi, ColBookStitch, 2f);
            Fill(new Rect(memoCard.x + 2f, memoCard.y + 2f, 5f, memoCard.height - 4f), ColCrimson);
            GUI.Label(new Rect(memoCard.x + 16f, memoCard.y + 8f, memoCard.width - 28f, 18f),
                BureauLoc.T("chapter_intro_memo"), GetStyle(10, ColInkSoft, true, TextAnchor.MiddleLeft));
            GUI.Label(new Rect(memoCard.x + 16f, memoCard.y + 30f, memoCard.width - 28f, memoCard.height - 38f),
                "\"" + (ch.deskMemo ?? "") + "\"", GetStyle(12, ColInk, false, TextAnchor.UpperLeft));

            // Footer prompt + Begin Shift button
            GUI.Label(new Rect(card.x + 24f, card.yMax - 50f, card.width - 240f, 34f),
                BureauLoc.T("chapter_intro_hint"), GetStyle(11, ColInkSoft, false, TextAnchor.MiddleLeft));

            Rect goBtn = new Rect(card.xMax - 208f, card.yMax - 50f, 184f, 34f);
            bool clickedBtn = DrawPixelButton(goBtn, BureauLoc.T("chapter_intro_btn"), ColCrimson, ColPaperWhite, 13);

            // Dismissible via button click, click anywhere outside language switcher, OR any keypress
            Event ev = Event.current;
            bool keyDismiss = ev != null && ev.type == EventType.KeyDown && ev.keyCode != KeyCode.None;
            bool clickDismiss = ev != null && ev.type == EventType.MouseDown && ev.button == 0 && !langRect.Contains(ev.mousePosition);

            if (clickedBtn || keyDismiss || clickDismiss)
            {
                if (ev != null && (keyDismiss || clickDismiss)) ev.Use();
                _pendingAction = () =>
                {
                    _audio.Play("paper");
                    _state.DismissChapterIntro();
                    SyncVisualMode();
                };
            }
        }

        private string FormatDirectiveBulletsRich(ChapterData ch)
        {
            if (ch == null) return "";
            if (ch.directiveBullets != null && ch.directiveBullets.Length > 0)
            {
                int limit = Mathf.Min(3, ch.directiveBullets.Length);
                string result = "";
                for (int i = 0; i < limit; i++)
                {
                    if (i > 0) result += "\n";
                    result += "• " + HighlightDirectiveTerms(ch.directiveBullets[i] ?? "", ch.highlightTerms);
                }
                return result;
            }
            return HighlightDirectiveTerms(ch.eraDirectiveBody ?? "", ch.highlightTerms);
        }

        private static string HighlightDirectiveTerms(string text, string[] terms)
        {
            if (string.IsNullOrEmpty(text) || terms == null || terms.Length == 0) return text ?? "";

            // Sort terms longest-first to prevent partial-substring overlap
            List<string> sorted = new List<string>();
            for (int i = 0; i < terms.Length; i++)
            {
                if (!string.IsNullOrEmpty(terms[i])) sorted.Add(terms[i]);
            }
            sorted.Sort((a, b) => b.Length.CompareTo(a.Length));

            // Collect non-overlapping spans
            bool[] used = new bool[text.Length];
            List<KeyValuePair<int, int>> spans = new List<KeyValuePair<int, int>>();
            for (int t = 0; t < sorted.Count; t++)
            {
                string term = sorted[t];
                int idx = 0;
                while (idx <= text.Length - term.Length)
                {
                    int found = text.IndexOf(term, idx, StringComparison.OrdinalIgnoreCase);
                    if (found < 0) break;
                    bool overlap = false;
                    for (int k = found; k < found + term.Length; k++)
                    {
                        if (used[k]) { overlap = true; break; }
                    }
                    if (!overlap)
                    {
                        for (int k = found; k < found + term.Length; k++) used[k] = true;
                        spans.Add(new KeyValuePair<int, int>(found, term.Length));
                    }
                    idx = found + term.Length;
                }
            }
            if (spans.Count == 0) return text;
            spans.Sort((a, b) => a.Key.CompareTo(b.Key));

            System.Text.StringBuilder sb = new System.Text.StringBuilder(text.Length + spans.Count * 28);
            int cursor = 0;
            for (int i = 0; i < spans.Count; i++)
            {
                int s = spans[i].Key;
                int len = spans[i].Value;
                if (s > cursor) sb.Append(text.Substring(cursor, s - cursor));
                sb.Append("<color=#9E2B25><b>");
                sb.Append(text.Substring(s, len));
                sb.Append("</b></color>");
                cursor = s + len;
            }
            if (cursor < text.Length) sb.Append(text.Substring(cursor));
            return sb.ToString();
        }

        private GUIStyle GetRichStyle(int size, Color color, TextAnchor align)
        {
            bool cjk = BureauLoc.IsCjk;
            int tunedSize = cjk ? Mathf.Max(11, size + 1) : (size <= 10 ? 13 : (size <= 14 ? size + 3 : size + 2));
            string key = "RICH|" + (cjk ? "CJK|" : "LAT|") + tunedSize + "|" + ColorUtility.ToHtmlStringRGBA(color) + "|" + (int)align;
            if (!_styleCache.TryGetValue(key, out GUIStyle style))
            {
                Font f = cjk ? (_kanjiFont != null ? _kanjiFont : _sansFont) : (_sansFont != null ? _sansFont : _serifFont);
                style = new GUIStyle
                {
                    font = f,
                    fontSize = tunedSize,
                    fontStyle = FontStyle.Normal,
                    wordWrap = true,
                    richText = true,
                    alignment = align
                };
                style.normal.textColor = color;
                _styleCache[key] = style;
            }
            return style;
        }

        private void DrawBriefingScreen()
        {
            ChapterData ch = _state.CurrentChapter;
            if (ch == null) return;

            // Top-left menu shortcut & top-right live language switcher
            if (DrawPixelButton(new Rect(14f, 12f, 82f, 28f), BureauLoc.T("btn_menu"), ColWashi, ColInk, 12))
                _pendingAction = ActionReturnToTitle;
            DrawLanguageSwitcher(new Rect(804f, 12f, 144f, 26f));

            // Centered pixel newspaper card (#E3DDD1)
            Rect paper = new Rect(176f, 44f, 608f, 396f);
            Fill(new Rect(paper.x + 8f, paper.y + 8f, paper.width, paper.height), new Color(0f, 0f, 0f, 0.55f));
            DrawPixelPanel(paper, ColNewsPaper, ColInk, 3f);

            // Masthead band
            Fill(new Rect(paper.x + 14f, paper.y + 12f, paper.width - 28f, 28f), ColInk);
            GUI.Label(new Rect(paper.x + 18f, paper.y + 12f, paper.width - 36f, 28f), (ch.masthead ?? BureauLoc.T("briefing_default_masthead")).ToUpperInvariant() + "  ·  " + ch.years, GetStyle(12, ColPaperWhite, true, TextAnchor.MiddleCenter));

            // Headline & subhead
            GUI.Label(new Rect(paper.x + 18f, paper.y + 46f, paper.width - 36f, 34f), ch.headline, GetStyle(22, ColInk, true, TextAnchor.MiddleCenter));
            Fill(new Rect(paper.x + 18f, paper.y + 82f, paper.width - 36f, 2f), ColInk);
            GUI.Label(new Rect(paper.x + 18f, paper.y + 86f, paper.width - 36f, 22f), ch.subhead, GetStyle(12, ColCrimson, false, TextAnchor.MiddleCenter));

            // Museum print thumbnail left + typewriter body right + Era Directive Card inside chapter intro
            Rect artBox = new Rect(paper.x + 20f, paper.y + 116f, 196f, 158f);
            DrawPixelPanel(artBox, ColWashiWarm, ColInk, 2f);
            Texture2D briefArt = GetArtworkTexture(ch.briefingArt);
            if (briefArt != null)
                GUI.DrawTexture(new Rect(artBox.x + 6f, artBox.y + 6f, artBox.width - 12f, artBox.height - 32f), briefArt, ScaleMode.ScaleToFit);
            if (DrawPixelButton(new Rect(artBox.x + 8f, artBox.yMax - 24f, artBox.width - 16f, 20f), BureauLoc.T("btn_inspect_note"), ColInk, ColPaperWhite, 10))
                _pendingAction = () => OpenLightbox(ch.briefingArt, ch.headline, ch.briefingDocumented ?? ch.subhead, ch.briefingSource);

            Rect bodyRect = new Rect(artBox.xMax + 18f, paper.y + 116f, paper.xMax - artBox.xMax - 36f, 158f);
            GUI.Label(bodyRect, VisibleTypeText(), GetStyle(13, ColInk, false, TextAnchor.UpperLeft));

            // Era Directive Card inside Chapter Intro (same single-source-of-truth bullets & red terms as Bureau Manual)
            if ((ch.directiveBullets != null && ch.directiveBullets.Length > 0) || !string.IsNullOrEmpty(ch.eraDirectiveBody))
            {
                Rect dirBox = new Rect(paper.x + 20f, artBox.yMax + 8f, paper.width - 40f, 68f);
                DrawPixelPanel(dirBox, new Color32(239, 233, 220, 255), ColInk, 2f);
                string dTitle = !string.IsNullOrEmpty(ch.eraDirectiveTitle) ? ch.eraDirectiveTitle : ((ch.introYears ?? ch.years) + " · " + (ch.governingOffice ?? ch.eraLabel));
                GUI.Label(new Rect(dirBox.x + 10f, dirBox.y + 3f, dirBox.width - 20f, 16f),
                    dTitle, GetStyle(10, ColCrimson, true, TextAnchor.MiddleLeft));
                GUI.Label(new Rect(dirBox.x + 10f, dirBox.y + 19f, dirBox.width - 20f, 46f),
                    FormatDirectiveBulletsRich(ch), GetRichStyle(9, ColInk, TextAnchor.UpperLeft));
            }

            // Source footer line inside clipping
            Fill(new Rect(paper.x + 18f, paper.yMax - 40f, paper.width - 36f, 1f), ColBookStitch);
            GUI.Label(new Rect(paper.x + 18f, paper.yMax - 36f, paper.width - 36f, 30f), BureauLoc.Tf("briefing_source", ch.briefingSource ?? ""), GetStyle(10, ColInkSoft, false, TextAnchor.MiddleLeft));

            if (Event.current.type == EventType.MouseDown && paper.Contains(Event.current.mousePosition) && !IsTypewriterComplete())
            {
                FinishTypewriter();
                Event.current.Use();
            }

            // 2-line white caption underneath on the darkened desk (exact Censor's Desk briefing layout)
            string caption = IsTypewriterComplete()
                ? BureauLoc.Tf("briefing_caption_done", ch.eraLabel, ch.years, ch.title)
                : BureauLoc.Tf("briefing_caption_typing", ch.eraLabel, ch.years, ch.title);
            GUI.Label(new Rect(150f, paper.yMax + 16f, 660f, 44f), caption, GetStyle(14, ColPaperWhite, false, TextAnchor.MiddleCenter));

            Rect goBtn = new Rect(376f, paper.yMax + 68f, 208f, 42f);
            if (DrawPixelButton(goBtn, IsTypewriterComplete() ? BureauLoc.T("briefing_btn_clockin") : BureauLoc.T("briefing_btn_skip"), ColCrimson, ColPaperWhite, 14))
            {
                _pendingAction = () =>
                {
                    if (!IsTypewriterComplete())
                    {
                        FinishTypewriter();
                    }
                    else
                    {
                        _audio.Play("punch");
                        _state.ClockIn();
                        _showingExtraTab = false;
                        _dossierScroll = Vector2.zero;
                        SyncVisualMode();
                    }
                };
            }
        }

        // =====================================================================
        // SCREEN 3: MODE A OFFICE TABLE (World sprites + Dossier + Stamps + Rules)
        // =====================================================================

        private void DrawDeskModeA()
        {
            ChapterData ch = _state.CurrentChapter;
            if (ch == null) return;

            bool hasActive = !string.IsNullOrEmpty(_state.Data.activeDossierId);
            DossierData activeDossier = hasActive ? _db.GetDossier(_state.Data.activeDossierId) : null;
            int stackCount = _state.Data.stack != null ? _state.Data.stack.Count : 0;
            bool canTurnIn = hasActive && !string.IsNullOrEmpty(_state.Data.activeStamp);
            bool canClockOut = !hasActive && stackCount == 0;

            SyncDeskVisualProps();

            // Subtle top-left Menu, Bureau Manual toggle, and Era pill
            if (DrawPixelButton(new Rect(10f, 10f, 58f, 26f), BureauLoc.T("btn_menu"), ColWashi, ColInk, 11))
                _pendingAction = ActionReturnToTitle;

            if (DrawPixelButton(new Rect(72f, 10f, 74f, 26f), _manualOpen ? BureauLoc.T("btn_close") : BureauLoc.T("btn_manual"), _manualOpen ? ColCrimson : ColIndigo, ColPaperWhite, 11))
                _pendingAction = () => { _manualOpen = !_manualOpen; _audio.Play("swipe", 0.04f, 0.75f); };

            Rect eraTag = new Rect(150f, 10f, 226f, 26f);
            DrawPixelPanel(eraTag, ColInk, ColOchre, 1f);
            GUIStyle eraStyle = GetStyle(10, ColPaperWhite, true, TextAnchor.MiddleLeft);
            eraStyle.wordWrap = false;
            GUI.Label(new Rect(eraTag.x + 6f, eraTag.y, eraTag.width - 10f, eraTag.height), ch.eraLabel.ToUpperInvariant() + " · " + ch.years + " · " + ch.title, eraStyle);

            // Turn-in tray hitbox over world-space prop-tray (top-center)
            Rect trayRect = new Rect(384f, 4f, 192f, 54f);
            string trayLabel = canTurnIn ? BureauLoc.T("tray_sign_file") : BureauLoc.T("tray_default");
            Color trayBg = canTurnIn ? new Color(0.62f, 0.21f, 0.17f, 0.90f) : new Color(0.09f, 0.11f, 0.13f, 0.65f);
            Fill(new Rect(trayRect.x + 28f, trayRect.y + 30f, trayRect.width - 56f, 22f), trayBg);
            DrawPixelBorder(new Rect(trayRect.x + 28f, trayRect.y + 30f, trayRect.width - 56f, 22f), canTurnIn ? ColOchre : ColBookStitch, 1f);
            GUI.Label(new Rect(trayRect.x + 28f, trayRect.y + 30f, trayRect.width - 56f, 22f), trayLabel, GetKanjiStyle(11, ColPaperWhite, TextAnchor.MiddleCenter));
            if (GUI.Button(trayRect, GUIContent.none, GUIStyle.none))
            {
                if (canTurnIn)
                {
                    _pendingAction = () =>
                    {
                        SetHeldStamp("");
                        _audio.Play("swipe");
                        TurnInResult res = _state.TurnInDossier();
                        if (res.ok)
                        {
                            _showingExtraTab = false;
                            _showBookletNote = false;
                            _dossierScroll = Vector2.zero;
                            if (_state.Data.stage == "petition") SyncVisualMode();
                            else ShowToast(BureauLoc.Tf("toast_filed_in_tray", ch.eraLabel));
                        }
                    };
                }
                else if (hasActive)
                {
                    ShowToast(_state.IsBookletLockedForStamping()
                        ? BureauLoc.T("toast_booklet_locked")
                        : BureauLoc.T("toast_stamp_first"));
                }
            }

            // Left File Stack hitbox over world-space prop-stack
            Rect stackRect = new Rect(22f, 152f, 92f, 120f);
            if (stackCount > 0)
            {
                Rect badge = new Rect(stackRect.x + 8f, stackRect.yMax - 24f, stackRect.width - 16f, 22f);
                DrawPixelPanel(badge, hasActive ? ColInk : ColCrimson, ColOchre, 1f);
                GUI.Label(badge, BureauLoc.Tf("desk_files", stackCount), GetStyle(10, ColPaperWhite, true, TextAnchor.MiddleCenter));
                if (GUI.Button(stackRect, GUIContent.none, GUIStyle.none))
                {
                    if (!hasActive)
                    {
                        _pendingAction = () =>
                        {
                            _audio.Play("swipe");
                            _state.DrawNextDossier();
                            _showingExtraTab = false;
                            _showBookletNote = false;
                            _dossierScroll = Vector2.zero;
                        };
                    }
                    else
                    {
                        ShowToast(BureauLoc.T("toast_file_open_first"));
                    }
                }
            }

            // Lower-left Timecard hitbox over world-space prop-timecard
            Rect cardRect = new Rect(28f, 418f, 80f, 102f);
            Rect cardTag = new Rect(cardRect.x - 4f, cardRect.yMax + 2f, cardRect.width + 8f, 22f);
            DrawPixelPanel(cardTag, canClockOut ? ColCrimson : ColInk, canClockOut ? ColOchre : ColBookStitch, 1f);
            GUI.Label(cardTag, canClockOut ? BureauLoc.T("desk_clock_out") : BureauLoc.T("desk_clock_in"), GetKanjiStyle(10, ColPaperWhite, TextAnchor.MiddleCenter));
            if (GUI.Button(new Rect(cardRect.x - 4f, cardRect.y, cardRect.width + 8f, cardRect.height + 26f), GUIContent.none, GUIStyle.none))
            {
                if (canClockOut)
                {
                    _pendingAction = () =>
                    {
                        SetHeldStamp("");
                        _audio.Play("punch");
                        ClockOutResult res = _state.ClockOut();
                        if (res.ok)
                        {
                            _consequenceIdx = 0;
                            _consequenceNoteOpen = false;
                            SyncVisualMode();
                        }
                    };
                }
                else
                {
                    ShowToast(BureauLoc.Tf("toast_finish_remaining", stackCount + (hasActive ? 1 : 0)));
                }
            }

            // Compact live language switcher in bottom-left empty wood space below timecard
            DrawLanguageSwitcher(new Rect(10f, 566f, 138f, 24f));

            // Archive Integrity Meter + Grievance / Demotion status strip (top-right next to Turn-In tray)
            DrawArchiveIntegrityMeter(new Rect(586f, 10f, 212f, 26f));
            if (_state.Data.grievanceCounter > 0 && !_state.Data.petitionResolved)
            {
                Rect gPill = new Rect(804f, 10f, 146f, 26f);
                DrawPixelPanel(gPill, ColCrimson, ColOchre, 1f);
                GUIStyle gs = GetStyle(9, ColPaperWhite, true, TextAnchor.MiddleCenter);
                gs.wordWrap = false;
                GUI.Label(gPill, BureauLoc.Tf("desk_grievance", _state.Data.grievanceCounter, _state.Config.grievanceThreshold), gs);
            }
            else if (_state.Data.demotions > 0)
            {
                Rect dPill = new Rect(804f, 10f, 146f, 26f);
                DrawPixelPanel(dPill, ColInk, ColCrimsonBright, 1f);
                GUIStyle ds = GetStyle(9, ColCrimsonBright, true, TextAnchor.MiddleCenter);
                ds.wordWrap = false;
                GUI.Label(dPill, BureauLoc.Tf("desk_demoted", _state.MaxRedactionsPerFile), ds);
            }

            // Right Wooden Stamp Rack (4 physical stamps)
            Vector2 mouse = Event.current.mousePosition;
            string currentStampHover = "";
            for (int i = 0; i < 4; i++)
            {
                string heading = BureauHeadings.Ordered[i];
                Rect sr = BureauSceneVisuals.GetStampRackVirtualRect(i);
                bool isHeld = _heldHeading == heading;
                bool hover = sr.Contains(mouse) || new Rect(sr.x - 16f, sr.y, sr.width + 32f, sr.height + 10f).Contains(mouse);
                if (hover) currentStampHover = heading;

                bool blocked = hasActive && !_state.CanStampActiveDossier(heading);
                Rect tag = new Rect(sr.x - 16f, sr.yMax - 12f, sr.width + 32f, 19f);
                Color tagBg = isHeld
                    ? (blocked ? new Color(0.32f, 0.25f, 0.25f, 0.85f) : BureauHeadings.InkColor(heading))
                    : (blocked ? new Color(0.14f, 0.14f, 0.16f, 0.62f) : new Color(0.09f, 0.11f, 0.13f, 0.90f));
                Fill(tag, tagBg);
                if (blocked)
                    DrawDashedBorder(tag, (hover || isHeld) ? ColCrimsonBright : ColBookStitch, 1f);
                else
                    DrawPixelBorder(tag, (hover || isHeld) ? ColOchre : ColBookStitch, 1f);

                Color textCol = blocked ? new Color(0.85f, 0.80f, 0.76f, 0.72f) : ColPaperWhite;
                GUIStyle tagStyle = GetKanjiStyle(10, textCol, TextAnchor.MiddleCenter);
                tagStyle.wordWrap = false;
                string labelText = BureauLoc.HeadingBadge(heading);
                GUI.Label(tag, labelText, tagStyle);

                if (blocked && (hover || isHeld))
                {
                    Rect warnBadge = new Rect(sr.x - 10f, sr.y + 18f, sr.width + 20f, 16f);
                    Fill(warnBadge, new Color(0.62f, 0.20f, 0.17f, 0.94f));
                    GUI.Label(warnBadge, BureauLoc.T("desk_conflict_badge"), GetKanjiStyle(9, ColPaperWhite, TextAnchor.MiddleCenter));
                }

                if (GUI.Button(new Rect(sr.x - 16f, sr.y, sr.width + 32f, sr.height + 10f), GUIContent.none, GUIStyle.none))
                {
                    string hCapture = heading;
                    _pendingAction = () =>
                    {
                        _deskBrushMode = false;
                        if (_heldHeading == hCapture) SetHeldStamp("");
                        else SetHeldStamp(hCapture);
                    };
                }
            }
            if (Event.current.type == EventType.Repaint)
                _hoveredStampHeading = currentStampHover;

            // Central Open Dossier Sheet
            if (activeDossier != null)
            {
                if (activeDossier.isTwineBooklet && _state.Data.hasBooklet)
                    DrawTwineBookletOnDesk(activeDossier);
                else
                    DrawStandardDossierOnDesk(activeDossier);
            }
            else
            {
                // Empty blotter prompt
                Rect hint = new Rect(300f, 250f, 360f, 90f);
                Fill(hint, new Color(0.09f, 0.11f, 0.13f, 0.68f));
                DrawPixelBorder(hint, ColOchre, 2f);
                string msg = stackCount > 0
                    ? BureauLoc.T("desk_empty_stack")
                    : BureauLoc.T("desk_empty_done");
                GUI.Label(hint, msg, GetStyle(14, ColPaperWhite, true, TextAnchor.MiddleCenter));
            }

            // Guided Interactive Tutorial Callout (Chapter 0 · Orientation)
            if (_state.Data.chapterId == "tutorial")
                DrawTutorialGuideBanner(hasActive, canTurnIn, canClockOut);

            // Slide-out Era Rules Sheet (#BAB089) along bottom-right
            DrawSlideOutRulesSheet(ch);

            // One-line paper-texture Hover Tooltip to the left of the stamp rack (never overlaps stamp hitboxes)
            if (!_manualOpen && !_lightboxOpen && _stampTooltipAlpha > 0.01f && !string.IsNullOrEmpty(_hoveredStampHeading))
                DrawStampHoverTooltip(_hoveredStampHeading, _stampTooltipAlpha);

            // Toast notification if active
            if (_deskToastTimer > 0f && !string.IsNullOrEmpty(_deskToast))
            {
                Rect toast = new Rect(240f, 566f, 480f, 26f);
                DrawPixelPanel(toast, ColInk, ColOchre, 1f);
                GUI.Label(toast, _deskToast, GetKanjiStyle(11, ColPaperWhite, TextAnchor.MiddleCenter));
            }
        }

        private void DrawArchiveIntegrityMeter(Rect r)
        {
            int integrity = _state != null && _state.Data != null ? Mathf.Clamp(_state.Data.archiveIntegrity, 0, 10) : 10;
            bool flashing = _integrityFlashTimer > 0f;
            DrawPixelPanel(r, ColInk, flashing ? ColCrimsonBright : ColOchre, 1f);

            GUIStyle lblStyle = GetStyle(9, flashing ? ColCrimsonBright : ColPaperWhite, true, TextAnchor.MiddleLeft);
            lblStyle.wordWrap = false;
            GUI.Label(new Rect(r.x + 6f, r.y, 74f, r.height), flashing ? BureauLoc.T("desk_integrity_minus") : BureauLoc.T("desk_integrity"), lblStyle);

            Color segCol = integrity >= 7 ? ColGreen : (integrity >= 4 ? ColOchre : ColCrimsonBright);
            float sx = r.x + 82f;
            float segW = 7f;
            for (int i = 0; i < 10; i++)
            {
                Rect seg = new Rect(sx + i * 9f, r.y + 7f, segW, r.height - 14f);
                Fill(seg, i < integrity ? segCol : new Color(0.24f, 0.26f, 0.29f, 1f));
            }
            GUIStyle numStyle = GetStyle(9, ColPaperWhite, true, TextAnchor.MiddleRight);
            numStyle.wordWrap = false;
            GUI.Label(new Rect(r.xMax - 38f, r.y, 33f, r.height), integrity + "/10", numStyle);
        }

        private static void DrawDashedBorder(Rect r, Color col, float thickness)
        {
            float dash = 6f;
            float gap = 4f;
            for (float x = r.x; x < r.xMax; x += dash + gap)
            {
                float w = Mathf.Min(dash, r.xMax - x);
                Fill(new Rect(x, r.y, w, thickness), col);
                Fill(new Rect(x, r.yMax - thickness, w, thickness), col);
            }
            for (float y = r.y; y < r.yMax; y += dash + gap)
            {
                float h = Mathf.Min(dash, r.yMax - y);
                Fill(new Rect(r.x, y, thickness, h), col);
                Fill(new Rect(r.xMax - thickness, y, thickness, h), col);
            }
        }

        private void DrawTutorialGuideBanner(bool hasActive, bool canTurnIn, bool canClockOut)
        {
            string stepText;
            int stepNum;
            string preview = !string.IsNullOrEmpty(_heldHeading) ? _heldHeading : _hoveredStampHeading;
            bool hasConflict = hasActive && !string.IsNullOrEmpty(preview) && !_state.CanStampActiveDossier(preview);

            if (!hasActive && !canClockOut)
            {
                stepNum = 1;
                stepText = BureauLoc.T("tut_step1");
            }
            else if (hasConflict)
            {
                stepNum = 3;
                stepText = BureauLoc.Tf("tut_step_conflict", BureauLoc.HeadingLabel(preview));
            }
            else if (hasActive && !_tutorialOpenedRules)
            {
                stepNum = 2;
                stepText = BureauLoc.T("tut_step2");
            }
            else if (hasActive && string.IsNullOrEmpty(_state.Data.activeStamp) && string.IsNullOrEmpty(_heldHeading))
            {
                stepNum = 3;
                stepText = BureauLoc.T("tut_step3");
            }
            else if (hasActive && string.IsNullOrEmpty(_state.Data.activeStamp) && !string.IsNullOrEmpty(_heldHeading))
            {
                stepNum = 4;
                stepText = BureauLoc.Tf("tut_step4", BureauLoc.HeadingLabel(_heldHeading));
            }
            else if (canTurnIn)
            {
                stepNum = 5;
                stepText = BureauLoc.T("tut_step5");
            }
            else
            {
                stepNum = 6;
                stepText = BureauLoc.T("tut_step6");
            }

            Rect callout = new Rect(10f, 38f, 204f, 118f);
            DrawPixelPanel(callout, ColInk, hasConflict ? ColCrimsonBright : ColOchre, 2f);
            GUI.Label(new Rect(callout.x + 8f, callout.y + 5f, callout.width - 16f, 18f), BureauLoc.Tf("tut_header", stepNum), GetStyle(10, ColOchre, true, TextAnchor.MiddleLeft));
            GUI.Label(new Rect(callout.x + 8f, callout.y + 24f, callout.width - 16f, 88f), stepText, GetStyle(10, ColPaperWhite, false, TextAnchor.UpperLeft));
        }

        private void DrawStandardDossierOnDesk(DossierData d)
        {
            Rect sheet = new Rect(222f, 68f, 476f, 494f);
            Fill(new Rect(sheet.x + 6f, sheet.y + 6f, sheet.width, sheet.height), new Color(0f, 0f, 0f, 0.35f));
            DrawPixelPanel(sheet, ColWashi, ColInk, 2f);

            // Header bar
            Fill(new Rect(sheet.x + 2f, sheet.y + 2f, sheet.width - 4f, 30f), d.isFollowUp ? ColCrimson : ColIndigo);
            string tag = d.isFollowUp ? BureauLoc.T("dossier_followup") : BureauLoc.Tf("dossier_casefile", d.date);
            GUI.Label(new Rect(sheet.x + 10f, sheet.y + 2f, sheet.width - 120f, 30f), tag, GetStyle(11, ColPaperWhite, true, TextAnchor.MiddleLeft));

            // Optional Main / Field Note tab + Sumi Brush quick toggle
            float hdrRight = sheet.xMax - 8f;
            if (d.hasExtraTab)
            {
                Rect tabBtn = new Rect(hdrRight - 96f, sheet.y + 4f, 96f, 24f);
                if (DrawPixelButton(tabBtn, _showingExtraTab ? BureauLoc.T("dossier_main_file") : BureauLoc.T("dossier_field_note"), ColWashi, ColInk, 10))
                    _pendingAction = () => { _showingExtraTab = !_showingExtraTab; _audio.Play("swipe", 0.05f, 0.55f); };
                hdrRight = tabBtn.x - 6f;
            }
            if (!_showingExtraTab)
            {
                Rect brushBtn = new Rect(hdrRight - 92f, sheet.y + 4f, 92f, 24f);
                if (DrawPixelButton(brushBtn, _deskBrushMode ? BureauLoc.T("dossier_brush_on") : BureauLoc.T("dossier_sumi_brush"), _deskBrushMode ? ColCrimson : ColInk, ColPaperWhite, 10))
                    _pendingAction = () => { _deskBrushMode = !_deskBrushMode; if (_deskBrushMode) SetHeldStamp(""); _audio.Play("brush", 0.04f, 0.7f); };
            }

            // Title & metadata
            GUI.Label(new Rect(sheet.x + 14f, sheet.y + 38f, sheet.width - 28f, 28f), d.title, GetStyle(18, ColInk, true, TextAnchor.MiddleLeft));
            GUI.Label(new Rect(sheet.x + 14f, sheet.y + 66f, sheet.width - 28f, 20f), d.place + "  ·  " + d.sender, GetStyle(11, ColInkSoft, false, TextAnchor.MiddleLeft));
            Fill(new Rect(sheet.x + 14f, sheet.y + 88f, sheet.width - 28f, 1f), ColBookStitch);

            // Pinned Museum Print & Historian's Note (unified single inspect action)
            string activeArtId = (_showingExtraTab && !string.IsNullOrEmpty(d.extraArt)) ? d.extraArt : d.art;
            string activeCite = (_showingExtraTab && !string.IsNullOrEmpty(d.extraSource)) ? d.extraSource : d.source;
            Rect pinRect = new Rect(sheet.xMax - 144f, sheet.y + 96f, 130f, 162f);
            DrawPixelPanel(pinRect, ColWashiWarm, ColInk, 2f);
            Texture2D pinTex = GetArtworkTexture(activeArtId);
            if (pinTex != null)
                GUI.DrawTexture(new Rect(pinRect.x + 4f, pinRect.y + 4f, pinRect.width - 8f, pinRect.height - 32f), pinTex, ScaleMode.ScaleToFit);
            if (string.IsNullOrEmpty(_heldHeading))
            {
                if (GUI.Button(new Rect(pinRect.x + 4f, pinRect.y + 4f, pinRect.width - 8f, pinRect.height - 32f), GUIContent.none, GUIStyle.none) ||
                    DrawPixelButton(new Rect(pinRect.x + 4f, pinRect.yMax - 25f, pinRect.width - 8f, 21f), BureauLoc.T("btn_inspect_note"), ColInk, ColPaperWhite, 10))
                    _pendingAction = () => OpenLightbox(activeArtId, d.title, d.documented, activeCite);
            }

            // Active stamp preview for real-time conflict highlighting (hover OR held)
            string previewHeading = !string.IsNullOrEmpty(_heldHeading) ? _heldHeading : _hoveredStampHeading;
            StampConflictRule previewRule = !string.IsNullOrEmpty(previewHeading) ? _db.GetConflictRule(previewHeading) : null;
            bool clickedRedactControl = false;

            // Scrollable Case Summary & Interactive Testimony Passages
            Rect proseArea = new Rect(sheet.x + 14f, sheet.y + 96f, sheet.width - 168f, 326f);
            float innerW = proseArea.width - 18f;
            GUIStyle bodyStyle = GetStyle(12, ColInk, false, TextAnchor.UpperLeft);

            if (_showingExtraTab)
            {
                string extraText = (d.extraLabel ?? BureauLoc.T("dossier_field_note")) + "\n\n" + (d.extraBody ?? "") + "\n\n" + BureauLoc.Tf("briefing_source", d.extraSource ?? d.source);
                float extraH = Mathf.Max(proseArea.height - 4f, bodyStyle.CalcHeight(new GUIContent(extraText), innerW) + 16f);
                _dossierScroll = GUI.BeginScrollView(proseArea, _dossierScroll, new Rect(0f, 0f, innerW, extraH));
                GUI.Label(new Rect(0f, 0f, innerW, extraH), extraText, bodyStyle);
                GUI.EndScrollView();
            }
            else
            {
                // Measure total scroll height dynamically across summary + passage cards
                string sumText = BureauLoc.T("dossier_report_summary") + "\n" + (d.summary ?? "");
                float sumH = bodyStyle.CalcHeight(new GUIContent(sumText), innerW) + 8f;
                float totalH = sumH + 26f;
                DossierPassageData[] passages = d.testimonyPassages;
                float[] cardHeights = passages != null ? new float[passages.Length] : new float[0];
                if (passages != null)
                {
                    for (int i = 0; i < passages.Length; i++)
                    {
                        DossierPassageData p = passages[i];
                        bool isRedacted = _state.IsDossierPassageRedacted(p.id);
                        bool isRestored = !isRedacted && _state.IsPassageRestored(p.id);
                        bool conflicts = !isRedacted && !string.IsNullOrEmpty(previewHeading) && p.ConflictsWith(previewHeading);
                        if (isRedacted)
                        {
                            cardHeights[i] = 44f;
                        }
                        else
                        {
                            float pTextH = bodyStyle.CalcHeight(new GUIContent(p.text ?? ""), innerW - 14f);
                            float extraTip = (conflicts ? 40f : 0f) + (isRestored ? 22f : 0f);
                            cardHeights[i] = pTextH + 34f + extraTip;
                        }
                        totalH += cardHeights[i] + 8f;
                    }
                }
                else
                {
                    totalH += bodyStyle.CalcHeight(new GUIContent(d.testimony ?? ""), innerW) + 20f;
                }
                totalH = Mathf.Max(proseArea.height - 4f, totalH + 10f);

                _dossierScroll = GUI.BeginScrollView(proseArea, _dossierScroll, new Rect(0f, 0f, innerW, totalH));
                float cy = 0f;
                GUI.Label(new Rect(0f, cy, innerW, sumH), sumText, bodyStyle);
                cy += sumH + 6f;

                GUI.Label(new Rect(0f, cy, innerW, 18f), BureauLoc.T("dossier_recorded_testimony"), GetStyle(10, ColCrimson, true, TextAnchor.MiddleLeft));
                cy += 20f;

                if (passages != null && passages.Length > 0)
                {
                    for (int i = 0; i < passages.Length; i++)
                    {
                        DossierPassageData p = passages[i];
                        bool isRedacted = _state.IsDossierPassageRedacted(p.id);
                        bool isRestored = !isRedacted && _state.IsPassageRestored(p.id);
                        bool conflicts = !isRedacted && !string.IsNullOrEmpty(previewHeading) && p.ConflictsWith(previewHeading);
                        Rect card = new Rect(0f, cy, innerW, cardHeights[i]);

                        if (isRedacted)
                        {
                            // Sunken grey ink block — permanently erased from the record
                            Fill(card, new Color32(60, 64, 69, 255));
                            Fill(new Rect(card.x, card.y, card.width, 3f), new Color32(28, 31, 35, 255));
                            Fill(new Rect(card.x, card.y, 3f, card.height), new Color32(28, 31, 35, 255));
                            Fill(new Rect(card.x, card.yMax - 2f, card.width, 2f), new Color32(106, 112, 118, 255));
                            Fill(new Rect(card.x + 8f, card.y + 8f, card.width - 16f, 8f), new Color32(34, 37, 41, 255));
                            Fill(new Rect(card.x + 8f, card.y + 20f, card.width - 36f, 8f), new Color32(34, 37, 41, 255));
                            GUI.Label(new Rect(card.x + 10f, card.y + 10f, card.width - 20f, 24f),
                                BureauLoc.T("dossier_removed_record"), GetKanjiStyle(10, new Color32(215, 212, 204, 255), TextAnchor.MiddleCenter));
                        }
                        else
                        {
                            Color catCol = conflicts ? BureauHeadings.InkColor(previewHeading) : (isRestored ? ColCrimsonBright : ColBookStitch);
                            Color bgCol = conflicts ? Color.Lerp(ColPaperWhite, catCol, 0.14f) : (isRestored ? new Color32(250, 238, 232, 255) : ColPaperWhite);
                            DrawPixelPanel(card, bgCol, catCol, (conflicts || isRestored) ? 2f : 1f);

                            // Passage top strip: status label + permanent sumi-brush Redact button
                            GUI.Label(new Rect(card.x + 6f, card.y + 3f, card.width - 96f, 18f),
                                conflicts ? (previewRule != null ? previewRule.shortTag : BureauLoc.T("desk_conflict_short")) : BureauLoc.Tf("dossier_passage_n", i + 1),
                                conflicts ? GetKanjiStyle(10, catCol, TextAnchor.MiddleLeft) : GetStyle(9, ColInkSoft, true, TextAnchor.MiddleLeft));

                            bool canCut = _state.RemainingRedactionsOnActiveDossier > 0;
                            Rect redBtn = new Rect(card.xMax - 82f, card.y + 3f, 76f, 19f);
                            bool btnClicked = DrawPixelButton(redBtn, canCut ? BureauLoc.T("dossier_redact") : BureauLoc.T("dossier_limit"), canCut ? (conflicts ? catCol : ColInk) : ColBookStitch, ColPaperWhite, 9);
                            bool brushCardClick = canCut && _deskBrushMode && Event.current.type == EventType.MouseDown && Event.current.button == 0 && card.Contains(Event.current.mousePosition);
                            if (btnClicked || brushCardClick)
                            {
                                clickedRedactControl = true;
                                string pid = p.id;
                                if (brushCardClick) Event.current.Use();
                                _pendingAction = () =>
                                {
                                    if (!canCut)
                                    {
                                        _audio.Play("punch", 0.05f, 0.7f);
                                        ShowToast(BureauLoc.Tf("toast_demotion_limit", _state.MaxRedactionsPerFile));
                                        return;
                                    }
                                    if (_state.RedactDossierPassage(pid))
                                    {
                                        _audio.Play("brush", 0.04f, 0.9f);
                                        _integrityFlashTimer = 0.9f;
                                        _stampBlockTimer = 0f;
                                        if (_state.Data.stage == "audit") SyncVisualMode();
                                        else ShowToast(BureauLoc.T("toast_passage_redacted"));
                                    }
                                };
                            }

                            float textTop = card.y + 24f;
                            if (isRestored)
                            {
                                Rect auditNote = new Rect(card.x + 6f, textTop, card.width - 12f, 18f);
                                Fill(auditNote, ColCrimsonBright);
                                string mTag = !string.IsNullOrEmpty(_state.Config.auditMarginTag) ? _state.Config.auditMarginTag : BureauLoc.T("dossier_restored_fallback");
                                GUI.Label(new Rect(auditNote.x + 5f, auditNote.y, auditNote.width - 10f, auditNote.height),
                                    mTag, GetKanjiStyle(9, ColPaperWhite, TextAnchor.MiddleLeft));
                                textTop = auditNote.yMax + 4f;
                            }
                            if (conflicts && previewRule != null)
                            {
                                Rect tipRect = new Rect(card.x + 6f, textTop, card.width - 12f, 34f);
                                Fill(tipRect, catCol);
                                GUI.Label(new Rect(tipRect.x + 5f, tipRect.y + 2f, tipRect.width - 10f, tipRect.height - 4f),
                                    previewRule.label, GetStyle(9, ColPaperWhite, false, TextAnchor.MiddleLeft));
                                textTop = tipRect.yMax + 4f;
                            }

                            GUI.Label(new Rect(card.x + 7f, textTop, card.width - 14f, card.yMax - textTop - 4f), p.text ?? "", bodyStyle);
                        }

                        cy += cardHeights[i] + 8f;
                    }
                }
                else
                {
                    GUI.Label(new Rect(0f, cy, innerW, totalH - cy), d.testimony ?? "", bodyStyle);
                }

                GUI.EndScrollView();
            }

            // Render all stamped ink seals on the paper surface
            DrawInkImprintsOnRect(sheet);

            // Bottom recommendation / conflict footer strip
            Rect footer = new Rect(sheet.x + 10f, sheet.yMax - 64f, sheet.width - 20f, 54f);
            bool heldBlocked = !string.IsNullOrEmpty(_heldHeading) && !_state.CanStampActiveDossier(_heldHeading);
            DrawPixelPanel(footer, (_stampBlockTimer > 0f || heldBlocked) ? new Color32(238, 214, 206, 255) : ColNewsPaper, (_stampBlockTimer > 0f || heldBlocked) ? ColCrimsonBright : ColInk, (_stampBlockTimer > 0f || heldBlocked) ? 2f : 1f);

            if (_stampBlockTimer > 0f && !string.IsNullOrEmpty(_stampBlockMessage))
            {
                GUI.Label(new Rect(footer.x + 8f, footer.y + 4f, footer.width - 16f, 46f),
                    _stampBlockMessage, GetKanjiStyle(11, ColCrimsonBright, TextAnchor.MiddleCenter));
            }
            else if (heldBlocked)
            {
                int nConf = _state.GetConflictingPassages(_heldHeading).Count;
                GUI.Label(new Rect(footer.x + 8f, footer.y + 4f, footer.width - 16f, 46f),
                    BureauLoc.Tf("dossier_conflict_footer", BureauLoc.HeadingLabel(_heldHeading), nConf),
                    GetKanjiStyle(10, ColCrimsonBright, TextAnchor.MiddleCenter));
            }
            else if (!string.IsNullOrEmpty(_state.Data.activeStamp))
            {
                OutcomeData o = d.GetOutcome(_state.Data.activeStamp);
                Fill(new Rect(footer.x + 6f, footer.y + 6f, 118f, 20f), BureauHeadings.InkColor(_state.Data.activeStamp));
                GUI.Label(new Rect(footer.x + 6f, footer.y + 6f, 118f, 20f), BureauLoc.HeadingBadge(_state.Data.activeStamp), GetKanjiStyle(10, ColPaperWhite, TextAnchor.MiddleCenter));
                GUI.Label(new Rect(footer.x + 6f, footer.y + 28f, footer.width - 140f, 22f), o != null ? o.action : "", GetStyle(10, ColInk, true, TextAnchor.MiddleLeft));
                Rect signFileBtn = new Rect(footer.xMax - 130f, footer.y + 8f, 122f, 38f);
                if (DrawPixelButton(signFileBtn, BureauLoc.T("dossier_sign_file"), ColCrimson, ColPaperWhite, 11))
                {
                    clickedRedactControl = true;
                    _pendingAction = () =>
                    {
                        SetHeldStamp("");
                        _audio.Play("brush", 0.04f, 0.85f);
                        _audio.Play("swipe", 0.06f, 0.9f);
                        TurnInResult res = _state.TurnInDossier();
                        if (res.ok)
                        {
                            _showingExtraTab = false;
                            _showBookletNote = false;
                            _dossierScroll = Vector2.zero;
                            if (_state.Data.stage == "petition") SyncVisualMode();
                            else ShowToast(BureauLoc.T("toast_signed_filed"));
                        }
                    };
                }
            }
            else
            {
                GUI.Label(new Rect(footer.x + 8f, footer.y + 4f, footer.width - 16f, 46f),
                    string.IsNullOrEmpty(_heldHeading)
                        ? BureauLoc.T("dossier_footer_idle")
                        : BureauLoc.Tf("dossier_footer_ready", BureauLoc.HeadingLabel(_heldHeading), BureauLoc.ShortActionHint(_heldHeading)),
                    GetStyle(11, ColInkSoft, false, TextAnchor.MiddleCenter));
            }

            // Clicking anywhere on the sheet while holding a stamp validates conflicts first
            if (!clickedRedactControl && !string.IsNullOrEmpty(_heldHeading) && Event.current.type == EventType.MouseDown && Event.current.button == 0 && sheet.Contains(Event.current.mousePosition))
            {
                Vector2 m = Event.current.mousePosition;
                float nx = Mathf.Clamp01((m.x - sheet.x) / sheet.width);
                float ny = Mathf.Clamp01((m.y - sheet.y) / sheet.height);
                string heading = _heldHeading;
                Event.current.Use();
                if (_state.CanStampActiveDossier(heading))
                {
                    _stampPressPos = m;
                    _stampPressTimer = 0.21f;
                    _pendingAction = () =>
                    {
                        if (_state.StampActiveDossier(heading, nx, ny))
                        {
                            _stampBlockTimer = 0f;
                            _audio.Play("stamp", 0.04f, 1f);
                        }
                    };
                }
                else
                {
                    _pendingAction = () =>
                    {
                        _audio.Play("punch", 0.05f, 0.7f);
                        _stampBlockMessage = BureauLoc.Tf("dossier_block_msg", BureauLoc.HeadingLabel(heading));
                        _stampBlockTimer = 3.2f;
                    };
                }
            }
        }

        private void DrawTwineBookletOnDesk(DossierData d)
        {
            Rect sheet = new Rect(222f, 68f, 476f, 494f);
            Fill(new Rect(sheet.x + 6f, sheet.y + 6f, sheet.width, sheet.height), new Color(0f, 0f, 0f, 0.35f));
            DrawPixelPanel(sheet, ColWashi, ColInk, 2f);

            TwineData twine = _db != null ? _db.twine : null;
            TwineNodeData node = twine != null ? twine.GetNode(_state.Data.booklet.nodeId) : null;
            bool isEpilogue = _state.Data.booklet.nodeId == "epilogue";

            Fill(new Rect(sheet.x + 2f, sheet.y + 2f, sheet.width - 4f, 30f), ColCrimson);
            GUI.Label(new Rect(sheet.x + 10f, sheet.y + 2f, sheet.width - 120f, 30f), BureauLoc.Tf("booklet_header", node != null ? node.scene : BureauLoc.T("booklet_default_scene")), GetStyle(11, ColPaperWhite, true, TextAnchor.MiddleLeft));

            if (isEpilogue && string.IsNullOrEmpty(_heldHeading))
            {
                if (DrawPixelButton(new Rect(sheet.xMax - 118f, sheet.y + 5f, 110f, 24f), BureauLoc.T("booklet_replay"), ColWashi, ColInk, 10))
                    _pendingAction = () => { _state.ReplayBooklet(); _dossierScroll = Vector2.zero; _audio.Play("swipe"); };
            }

            GUI.Label(new Rect(sheet.x + 14f, sheet.y + 38f, sheet.width - 28f, 26f), node != null ? node.title : d.title, GetStyle(17, ColInk, true, TextAnchor.MiddleLeft));

            // Booklet illustration thumbnail
            string nodeArt = (node != null && !string.IsNullOrEmpty(node.art)) ? node.art : d.art;
            Rect artBox = new Rect(sheet.xMax - 134f, sheet.y + 70f, 120f, 128f);
            DrawPixelPanel(artBox, ColWashiWarm, ColInk, 2f);
            Texture2D tex = GetArtworkTexture(nodeArt);
            if (tex != null)
                GUI.DrawTexture(new Rect(artBox.x + 4f, artBox.y + 4f, artBox.width - 8f, artBox.height - 26f), tex, ScaleMode.ScaleToFit);
            if (string.IsNullOrEmpty(_heldHeading))
            {
                if (DrawPixelButton(new Rect(artBox.x + 4f, artBox.yMax - 20f, artBox.width - 8f, 16f), BureauLoc.T("booklet_inspect"), ColInk, ColPaperWhite, 9))
                    _pendingAction = () => OpenLightbox(nodeArt, node != null ? node.title : d.title, node != null ? node.note : d.documented, node != null ? node.source : d.source);
            }

            // Passage body
            string combined = "";
            if (node != null && node.body != null)
                combined = string.Join("\n\n", node.body);
            if (isEpilogue && twine != null && !string.IsNullOrEmpty(_state.Data.booklet.endingId))
            {
                string echo = twine.GetEcho(_state.Data.booklet.endingId);
                if (!string.IsNullOrEmpty(echo))
                    combined = combined + "\n\n" + BureauLoc.T("booklet_later_echo") + "\n" + echo;
            }
            if (_showBookletNote && node != null && !string.IsNullOrEmpty(node.note))
                combined = combined + "\n\n" + BureauLoc.T("booklet_hist_note_prefix") + node.note + " (" + node.source + ")";

            Rect proseArea = new Rect(sheet.x + 14f, sheet.y + 70f, sheet.width - 158f, 262f);
            GUIStyle bodyStyle = GetStyle(12, ColInk, false, TextAnchor.UpperLeft);
            float textH = Mathf.Max(proseArea.height - 4f, bodyStyle.CalcHeight(new GUIContent(combined), proseArea.width - 18f) + 12f);
            _dossierScroll = GUI.BeginScrollView(proseArea, _dossierScroll, new Rect(0f, 0f, proseArea.width - 18f, textH));
            GUI.Label(new Rect(0f, 0f, proseArea.width - 18f, textH), combined, bodyStyle);
            GUI.EndScrollView();

            if (string.IsNullOrEmpty(_heldHeading))
            {
                if (DrawPixelButton(new Rect(artBox.x, artBox.yMax + 8f, artBox.width, 24f), _showBookletNote ? BureauLoc.T("booklet_hide_note") : BureauLoc.T("booklet_source_note"), ColNewsPaper, ColInk, 10))
                    _pendingAction = () => { _showBookletNote = !_showBookletNote; };
            }

            DrawInkImprintsOnRect(sheet);

            // Choices (before epilogue) or Stamping strip (at epilogue)
            Rect lower = new Rect(sheet.x + 12f, sheet.y + 342f, sheet.width - 24f, 142f);
            if (!isEpilogue && node != null && node.choices != null)
            {
                float cy = lower.y;
                for (int i = 0; i < node.choices.Length; i++)
                {
                    TwineChoiceData choice = node.choices[i];
                    if (DrawPixelButton(new Rect(lower.x, cy, lower.width, 36f), "▸ " + choice.text, ColIndigo, ColPaperWhite, 12))
                    {
                        string nextId = choice.to;
                        _pendingAction = () =>
                        {
                            _state.AdvanceBooklet(nextId);
                            _dossierScroll = Vector2.zero;
                            _showBookletNote = false;
                            _audio.Play("swipe", 0.05f, 0.7f);
                        };
                    }
                    cy += 42f;
                }
            }
            else
            {
                DrawPixelPanel(new Rect(lower.x, lower.y + 44f, lower.width, 94f), ColNewsPaper, ColInk, 1f);
                if (!string.IsNullOrEmpty(_state.Data.activeStamp))
                {
                    OutcomeData o = d.GetOutcome(_state.Data.activeStamp);
                    GUI.Label(new Rect(lower.x + 10f, lower.y + 52f, lower.width - 20f, 22f),
                        BureauLoc.Tf("booklet_stamped", BureauLoc.HeadingBadge(_state.Data.activeStamp)),
                        GetKanjiStyle(12, BureauHeadings.InkColor(_state.Data.activeStamp), TextAnchor.MiddleLeft));
                    GUI.Label(new Rect(lower.x + 10f, lower.y + 76f, lower.width - 20f, 54f), o != null ? o.action : "", GetStyle(12, ColInk, false, TextAnchor.UpperLeft));
                }
                else
                {
                    GUI.Label(new Rect(lower.x + 10f, lower.y + 54f, lower.width - 20f, 74f),
                        BureauLoc.T("booklet_epilogue_prompt"),
                        GetStyle(12, ColCrimson, true, TextAnchor.MiddleCenter));
                }

                // Allow stamping once epilogue is reached
                if (!string.IsNullOrEmpty(_heldHeading) && Event.current.type == EventType.MouseDown && Event.current.button == 0 && sheet.Contains(Event.current.mousePosition))
                {
                    Vector2 m = Event.current.mousePosition;
                    float nx = Mathf.Clamp01((m.x - sheet.x) / sheet.width);
                    float ny = Mathf.Clamp01((m.y - sheet.y) / sheet.height);
                    string heading = _heldHeading;
                    _stampPressPos = m;
                    _stampPressTimer = 0.21f;
                    Event.current.Use();
                    _pendingAction = () =>
                    {
                        if (_state.StampActiveDossier(heading, nx, ny))
                            _audio.Play("stamp", 0.04f, 1f);
                    };
                }
            }
        }

        private void DrawInkImprintsOnRect(Rect sheet)
        {
            if (_state.Data.imprints == null || _state.Data.imprints.Count == 0) return;
            for (int i = 0; i < _state.Data.imprints.Count; i++)
            {
                StampImprint mark = _state.Data.imprints[i];
                Texture2D seal = _visuals.GetTexture("ink-" + mark.heading);
                float cx = sheet.x + mark.x * sheet.width;
                float cy = sheet.y + mark.y * sheet.height;
                Rect r = new Rect(cx - 48f, cy - 33f, 96f, 66f);
                if (seal != null)
                {
                    Color prev = GUI.color;
                    GUI.color = new Color(1f, 1f, 1f, 0.90f);
                    GUI.DrawTexture(r, seal, ScaleMode.ScaleToFit);
                    GUI.color = prev;
                }
                else
                {
                    DrawPixelBorder(r, BureauHeadings.InkColor(mark.heading), 2f);
                    GUI.Label(r, BureauHeadings.Kanji(mark.heading), GetKanjiStyle(18, BureauHeadings.InkColor(mark.heading), TextAnchor.MiddleCenter));
                }
            }
        }

        private void DrawSlideOutRulesSheet(ChapterData ch)
        {
            float sheetW = 324f;
            float tabW = 40f;
            float travel = sheetW - tabW; // 284px horizontal travel
            float x = BureauSceneVisuals.VirtualWidth - tabW - travel * _rulesSlide;
            Rect panel = new Rect(x, 348f, sheetW, 224f);

            Fill(new Rect(panel.x - 4f, panel.y + 4f, panel.width + 4f, panel.height), new Color(0f, 0f, 0f, 0.35f));
            DrawPixelPanel(panel, ColRulesBg, ColInk, 2f);

            // Exposed left pull-tab
            Rect tab = new Rect(panel.x, panel.y, tabW, panel.height);
            Fill(tab, ColRulesDark);
            Fill(new Rect(tab.xMax - 2f, tab.y, 2f, tab.height), ColInk);
            GUI.Label(tab, _rulesOpen ? BureauLoc.T("rules_tab_open") : BureauLoc.T("rules_tab_closed"), GetStyle(12, ColInk, true, TextAnchor.MiddleCenter));
            if (GUI.Button(tab, GUIContent.none, GUIStyle.none))
            {
                _pendingAction = () =>
                {
                    _rulesOpen = !_rulesOpen;
                    if (_rulesOpen) _tutorialOpenedRules = true;
                    _audio.Play("swipe", 0.05f, 0.7f);
                };
            }

            if (_rulesSlide > 0.08f)
            {
                Rect content = new Rect(panel.x + tabW + 8f, panel.y + 8f, panel.width - tabW - 14f, panel.height - 16f);
                GUI.Label(new Rect(content.x, content.y, content.width, 22f), BureauLoc.Tf("rules_directives", ch.eraLabel.ToUpperInvariant(), ch.years), GetStyle(11, ColCrimson, true, TextAnchor.MiddleLeft));
                Fill(new Rect(content.x, content.y + 23f, content.width, 1f), ColInk);

                string rulesText = "";
                if (ch.rules != null)
                {
                    for (int i = 0; i < ch.rules.Length; i++)
                        rulesText += (i + 1) + ". " + ch.rules[i] + "\n\n";
                }

                GUIStyle rs = GetStyle(11, ColInk, false, TextAnchor.UpperLeft);
                Rect listRect = new Rect(content.x, content.y + 28f, content.width, content.height - 28f);
                float h = Mathf.Max(listRect.height - 4f, rs.CalcHeight(new GUIContent(rulesText), listRect.width - 16f) + 8f);
                _rulesScroll = GUI.BeginScrollView(listRect, _rulesScroll, new Rect(0f, 0f, listRect.width - 16f, h));
                GUI.Label(new Rect(0f, 0f, listRect.width - 16f, h), rulesText, rs);
                GUI.EndScrollView();
            }
        }

        private void DrawHeldStampCursor()
        {
            Texture2D tex = _visuals.GetTexture("stamp-" + _heldHeading);
            Vector2 pos = Event.current.mousePosition;

            // 210ms press-down & rebound animation matching Censor's Desk style ledger
            float pressOffset = 0f;
            float shadowAlpha = 0.36f;
            if (_stampPressTimer > 0f)
            {
                float norm = 1f - (_stampPressTimer / 0.21f); // 0 -> 1
                float depth = norm < 0.57f ? (norm / 0.57f) : (1f - (norm - 0.57f) / 0.43f);
                pressOffset = depth * 16f;
                shadowAlpha = Mathf.Lerp(0.36f, 0.12f, depth);
                pos = Vector2.Lerp(pos, _stampPressPos, depth * 0.65f);
            }

            float size = 68f;
            Rect shadowRect = new Rect(pos.x - size * 0.5f + 12f, pos.y - size * 0.5f + 22f, size, size);
            Rect stampRect = new Rect(pos.x - size * 0.5f, pos.y - size * 0.5f + pressOffset - 8f, size, size);

            if (tex != null)
            {
                bool blocked = !_state.CanStampActiveDossier(_heldHeading);
                Color prev = GUI.color;
                GUI.color = new Color(0f, 0f, 0f, blocked ? shadowAlpha * 0.45f : shadowAlpha);
                GUI.DrawTexture(shadowRect, tex, ScaleMode.ScaleToFit);
                GUI.color = blocked ? new Color(1f, 0.92f, 0.92f, 0.46f) : Color.white;
                GUI.DrawTexture(stampRect, tex, ScaleMode.ScaleToFit);
                GUI.color = prev;
                if (blocked)
                {
                    DrawDashedBorder(stampRect, ColCrimsonBright, 2f);
                    Rect bTag = new Rect(stampRect.x - 10f, stampRect.yMax + 2f, stampRect.width + 20f, 16f);
                    Fill(bTag, new Color(0.62f, 0.20f, 0.17f, 0.92f));
                    GUI.Label(bTag, BureauLoc.T("desk_conflict_badge"), GetKanjiStyle(9, ColPaperWhite, TextAnchor.MiddleCenter));
                }
            }
        }

        // =====================================================================
        // SCREEN 4: EVENING RETURNS / CONSEQUENCES
        // =====================================================================

        private void DrawConsequencesScreen()
        {
            ChapterRecord rec = _state.CurrentRecord;
            ChapterData ch = _state.CurrentChapter;
            if (rec == null || ch == null || rec.dossiers == null || rec.dossiers.Count == 0)
            {
                _pendingAction = () => { _state.ProceedFromConsequences(); SyncVisualMode(); };
                return;
            }

            DrawLanguageSwitcher(new Rect(804f, 10f, 144f, 26f));

            _consequenceIdx = Mathf.Clamp(_consequenceIdx, 0, rec.dossiers.Count - 1);
            FiledDossierRecord filed = rec.dossiers[_consequenceIdx];
            DossierData dossier = _db.GetDossier(filed.id);
            OutcomeData outcome = dossier != null ? dossier.GetOutcome(filed.heading) : null;

            Rect card = new Rect(140f, 52f, 680f, 496f);
            Fill(new Rect(card.x + 8f, card.y + 8f, card.width, card.height), new Color(0f, 0f, 0f, 0.5f));
            DrawPixelPanel(card, ColNewsPaper, ColInk, 3f);

            Rect hdr = new Rect(card.x + 16f, card.y + 16f, card.width - 32f, 38f);
            DrawPixelPanel(hdr, ColIndigo, ColInk, 2f);
            GUI.Label(hdr, BureauLoc.Tf("returns_header", ch.eraLabel.ToUpperInvariant(), _consequenceIdx + 1, rec.dossiers.Count), GetStyle(14, ColPaperWhite, true, TextAnchor.MiddleCenter));

            GUI.Label(new Rect(card.x + 22f, hdr.yMax + 14f, card.width - 170f, 28f), dossier != null ? dossier.title : filed.id, GetStyle(20, ColInk, true, TextAnchor.MiddleLeft));

            // Stamp pill
            Rect pill = new Rect(card.xMax - 146f, hdr.yMax + 14f, 124f, 28f);
            DrawPixelPanel(pill, BureauHeadings.InkColor(filed.heading), ColInk, 2f);
            GUI.Label(pill, BureauLoc.HeadingBadge(filed.heading), GetKanjiStyle(11, ColPaperWhite, TextAnchor.MiddleCenter));

            Rect bodyView = new Rect(card.x + 22f, hdr.yMax + 52f, card.width - 44f, 326f);
            string fullText = BureauLoc.T("returns_sec_action") + "\n" + (outcome != null ? outcome.action : "")
                + "\n\n" + BureauLoc.T("returns_sec_conseq") + "\n" + (outcome != null ? outcome.consequence : "")
                + "\n\n" + BureauLoc.T("returns_sec_omitted") + "\n" + (outcome != null ? outcome.localOmission : "");

            if (_consequenceNoteOpen && dossier != null)
            {
                fullText += "\n\n" + BureauLoc.T("returns_sec_note") + "\n" + dossier.documented + "\n\n" + BureauLoc.Tf("briefing_source", outcome != null && !string.IsNullOrEmpty(outcome.source) ? outcome.source : dossier.source);
            }

            GUIStyle st = GetStyle(13, ColInk, false, TextAnchor.UpperLeft);
            float th = Mathf.Max(bodyView.height - 4f, st.CalcHeight(new GUIContent(fullText), bodyView.width - 18f) + 12f);
            _consequenceScroll = GUI.BeginScrollView(bodyView, _consequenceScroll, new Rect(0f, 0f, bodyView.width - 18f, th));
            GUI.Label(new Rect(0f, 0f, bodyView.width - 18f, th), fullText, st);
            GUI.EndScrollView();

            if (DrawPixelButton(new Rect(card.x + 22f, card.yMax - 52f, 168f, 36f), _consequenceNoteOpen ? BureauLoc.T("returns_hide_note") : BureauLoc.T("returns_show_note"), ColWashi, ColInk, 12))
                _pendingAction = () => { _consequenceNoteOpen = !_consequenceNoteOpen; };

            bool isLast = _consequenceIdx >= rec.dossiers.Count - 1;
            string nextLabel = isLast ? BureauLoc.T("returns_proceed") : BureauLoc.T("returns_next");
            if (DrawPixelButton(new Rect(card.xMax - 208f, card.yMax - 52f, 186f, 36f), nextLabel, ColCrimson, ColPaperWhite, 13))
            {
                _pendingAction = () =>
                {
                    _audio.Play("swipe");
                    _consequenceNoteOpen = false;
                    _consequenceScroll = Vector2.zero;
                    if (!isLast)
                    {
                        _consequenceIdx++;
                    }
                    else
                    {
                        _state.ProceedFromConsequences();
                        SyncVisualMode();
                    }
                };
            }
        }

        // =====================================================================
        // SCREEN 5: BOMBSHELL DISPATCH (Re-work Shift vs Stand by Record)
        // =====================================================================

        private void DrawBombshellScreen()
        {
            DrawLanguageSwitcher(new Rect(804f, 10f, 144f, 26f));

            List<BombshellItem> items = _state.GetBombshellItems();
            Rect card = new Rect(130f, 64f, 700f, 472f);
            Fill(new Rect(card.x + 10f, card.y + 10f, card.width, card.height), new Color(0f, 0f, 0f, 0.6f));
            DrawPixelPanel(card, ColNewsPaper, ColCrimsonBright, 4f);

            Rect hdr = new Rect(card.x + 16f, card.y + 16f, card.width - 32f, 48f);
            DrawPixelPanel(hdr, ColCrimsonBright, ColInk, 2f);
            GUI.Label(hdr, BureauLoc.T("bombshell_header"), GetStyle(16, ColPaperWhite, true, TextAnchor.MiddleCenter));

            float y = hdr.yMax + 18f;
            GUI.Label(new Rect(card.x + 24f, y, card.width - 48f, 32f), BureauLoc.T("bombshell_intro"), GetStyle(13, ColCrimson, true, TextAnchor.UpperLeft));
            y += 34f;

            for (int i = 0; i < items.Count; i++)
            {
                BombshellItem b = items[i];
                Rect row = new Rect(card.x + 24f, y, card.width - 48f, 108f);
                DrawPixelPanel(row, ColWashi, ColInk, 2f);
                GUI.Label(new Rect(row.x + 12f, row.y + 8f, row.width - 24f, 24f),
                    (i + 1) + ". " + b.headline + "  [" + BureauLoc.HeadingLabel(b.heading) + "]",
                    GetStyle(14, ColCrimsonBright, true, TextAnchor.MiddleLeft));
                GUI.Label(new Rect(row.x + 12f, row.y + 34f, row.width - 24f, 68f), b.body, GetStyle(12, ColInk, false, TextAnchor.UpperLeft));
                y += 116f;
            }

            if (DrawPixelButton(new Rect(card.x + 24f, card.yMax - 58f, 260f, 40f), BureauLoc.T("bombshell_rework"), ColWashi, ColInk, 13))
            {
                _pendingAction = () =>
                {
                    _audio.Play("swipe");
                    _state.ResolveBombshell("rework");
                    SyncVisualMode();
                };
            }

            if (DrawPixelButton(new Rect(card.xMax - 314f, card.yMax - 58f, 290f, 40f), BureauLoc.T("bombshell_stand"), ColCrimsonBright, ColPaperWhite, 13))
            {
                _pendingAction = () =>
                {
                    _audio.Play("stamp");
                    _state.ResolveBombshell("stand");
                    SyncVisualMode();
                };
            }
        }

        // =====================================================================
        // SCREEN 6: MODE B WITNESS HEARING (Animated Pixel Character + Sumi Brush)
        // =====================================================================

        private void DrawHearingModeB()
        {
            HearingData h = _db.GetHearing(_state.Data.activeHearingId);
            if (h == null) return;

            // Left 32% top banner (speaker nameplate + Menu + Historian's Note)
            if (DrawPixelButton(new Rect(10f, 10f, 64f, 26f), BureauLoc.T("btn_menu"), ColWashi, ColInk, 11))
                _pendingAction = ActionReturnToTitle;

            Rect nameplate = new Rect(80f, 10f, 220f, 42f);
            DrawPixelPanel(nameplate, ColInk, ColOchre, 2f);
            GUI.Label(new Rect(nameplate.x + 8f, nameplate.y + 3f, nameplate.width - 16f, 19f), h.speakerName, GetStyle(13, ColPaperWhite, true, TextAnchor.MiddleLeft));
            GUI.Label(new Rect(nameplate.x + 8f, nameplate.y + 21f, nameplate.width - 16f, 17f), h.speakerRole, GetStyle(10, ColOchre, false, TextAnchor.MiddleLeft));

            // Live language switcher above Sign Card (empty slate area, outside brush paint zones)
            DrawLanguageSwitcher(new Rect(320f, 10f, 148f, 26f));

            if (DrawPixelButton(new Rect(10f, 412f, 134f, 26f), BureauLoc.T("hearing_hist_note"), ColWashi, ColInk, 10))
                _pendingAction = () => OpenLightbox("", h.documentTitle, h.documented, h.source);

            // Bottom Dialogue Box (typewriter speech from character across counter)
            Rect dlg = new Rect(10f, 446f, 458f, 142f);
            DrawPixelPanel(dlg, ColInk, ColWashi, 2f);
            GUI.Label(new Rect(dlg.x + 12f, dlg.y + 8f, dlg.width - 24f, 20f), h.speakerName.ToUpperInvariant(), GetStyle(11, ColOchre, true, TextAnchor.MiddleLeft));
            GUI.Label(new Rect(dlg.x + 12f, dlg.y + 30f, dlg.width - 24f, 96f), VisibleTypeText(), GetStyle(13, ColPaperWhite, false, TextAnchor.UpperLeft));

            if (Event.current.type == EventType.MouseDown && dlg.Contains(Event.current.mousePosition) && !IsTypewriterComplete())
            {
                FinishTypewriter();
                Event.current.Use();
            }

            // Right 68% Dark Slate Mat Workspace:
            // 1) Sign-Off Card (visual ritual only — signing commits immediately, zero disposition buttons)
            Rect signCard = new Rect(320f, 72f, 148f, 362f);
            DrawPixelPanel(signCard, ColWashi, ColInk, 2f);
            Fill(new Rect(signCard.x + 2f, signCard.y + 2f, signCard.width - 4f, 26f), ColCrimson);
            GUI.Label(new Rect(signCard.x + 4f, signCard.y + 2f, signCard.width - 8f, 26f), BureauLoc.T("hearing_sign_card"), GetKanjiStyle(11, ColPaperWhite, TextAnchor.MiddleCenter));
            GUI.Label(new Rect(signCard.x + 8f, signCard.y + 36f, signCard.width - 16f, 52f),
                BureauLoc.T("hearing_sign_warn"), GetKanjiStyle(10, ColCrimson, TextAnchor.UpperCenter));

            _signBoxRect = new Rect(signCard.x + 10f, signCard.y + 96f, signCard.width - 20f, 108f);
            DrawPixelPanel(_signBoxRect, ColPaperWhite, _state.Data.signed ? ColGreen : ColInk, 2f);
            Fill(new Rect(_signBoxRect.x + 12f, _signBoxRect.yMax - 22f, _signBoxRect.width - 24f, 1f), ColBookStitch);
            GUI.Label(_signBoxRect, _state.Data.signed ? BureauLoc.T("hearing_signed_stamp") : BureauLoc.T("hearing_brush_prompt"), GetKanjiStyle(11, _state.Data.signed ? ColGreen : ColInkSoft, TextAnchor.MiddleCenter));

            float dy = _signBoxRect.yMax + 18f;
            if (_inHearingClosing)
            {
                GUI.Label(new Rect(signCard.x + 8f, dy, signCard.width - 16f, 44f),
                    BureauLoc.T("hearing_sealed_note"), GetStyle(10, ColGreen, true, TextAnchor.MiddleCenter));
                if (DrawPixelButton(new Rect(signCard.x + 8f, dy + 54f, signCard.width - 16f, 44f), BureauLoc.T("hearing_continue"), ColCrimson, ColPaperWhite, 13))
                {
                    _pendingAction = () =>
                    {
                        _audio.Play("swipe");
                        _state.SubmitHearing();
                        SyncVisualMode();
                    };
                }
            }
            else
            {
                if (DrawPixelButton(new Rect(signCard.x + 10f, dy, signCard.width - 20f, 34f), BureauLoc.T("hearing_sign_commit"), ColCrimson, ColPaperWhite, 11))
                {
                    _pendingAction = () => CommitHearingBySignature(h);
                }
                GUI.Label(new Rect(signCard.x + 8f, dy + 44f, signCard.width - 16f, 76f),
                    BureauLoc.T("hearing_sign_hint"), GetStyle(10, ColInkSoft, false, TextAnchor.UpperCenter));
            }

            // 2) Petition Sheet (x 480..856, y 30..572)
            _petitionWorkRect = new Rect(480f, 30f, 376f, 542f);
            Fill(new Rect(_petitionWorkRect.x + 6f, _petitionWorkRect.y + 6f, _petitionWorkRect.width, _petitionWorkRect.height), new Color(0f, 0f, 0f, 0.42f));
            DrawPixelPanel(_petitionWorkRect, ColNewsPaper, ColInk, 2f);

            Fill(new Rect(_petitionWorkRect.x + 2f, _petitionWorkRect.y + 2f, _petitionWorkRect.width - 4f, 30f), ColInk);
            GUI.Label(new Rect(_petitionWorkRect.x + 10f, _petitionWorkRect.y + 2f, _petitionWorkRect.width - 20f, 30f), (h.documentTitle ?? BureauLoc.T("hearing_default_title")).ToUpperInvariant(), GetStyle(12, ColPaperWhite, true, TextAnchor.MiddleCenter));
            GUI.Label(new Rect(_petitionWorkRect.x + 14f, _petitionWorkRect.y + 38f, _petitionWorkRect.width - 28f, 20f), h.documentHeader ?? "", GetStyle(11, ColCrimson, false, TextAnchor.MiddleCenter));
            Fill(new Rect(_petitionWorkRect.x + 14f, _petitionWorkRect.y + 60f, _petitionWorkRect.width - 28f, 1f), ColBookStitch);

            GUI.Label(new Rect(_petitionWorkRect.x + 14f, _petitionWorkRect.y + 66f, _petitionWorkRect.width - 28f, 28f),
                BureauLoc.T("hearing_instruction"),
                GetStyle(10, ColInkSoft, false, TextAnchor.MiddleCenter));

            // Render target passages with unified Admit vs permanent Sunken Ink Redaction
            float py = _petitionWorkRect.y + 102f;
            if (h.passages != null)
            {
                for (int i = 0; i < h.passages.Length; i++)
                {
                    HearingPassageData p = h.passages[i];
                    bool isRedacted = _state.Data.redactedIds.Contains(p.id);
                    bool isAdmitted = _state.Data.admittedIds != null && _state.Data.admittedIds.Contains(p.id);

                    Rect pBox = new Rect(_petitionWorkRect.x + 16f, py, _petitionWorkRect.width - 32f, 118f);
                    _passageRects[p.id] = new Rect(pBox.x + 8f, pBox.y + 26f, pBox.width - 16f, 84f);

                    if (isRedacted)
                    {
                        // Sunken grey ink block — permanently removed from record
                        Fill(pBox, new Color32(60, 64, 69, 255));
                        Fill(new Rect(pBox.x, pBox.y, pBox.width, 3f), new Color32(28, 31, 35, 255));
                        Fill(new Rect(pBox.x, pBox.y, 3f, pBox.height), new Color32(28, 31, 35, 255));
                        Fill(new Rect(pBox.x, pBox.yMax - 2f, pBox.width, 2f), new Color32(106, 112, 118, 255));
                        Fill(new Rect(pBox.x + 12f, pBox.y + 34f, pBox.width - 24f, 12f), new Color32(34, 37, 41, 255));
                        Fill(new Rect(pBox.x + 12f, pBox.y + 54f, pBox.width - 42f, 12f), new Color32(34, 37, 41, 255));
                        Fill(new Rect(pBox.x + 12f, pBox.y + 74f, pBox.width - 66f, 12f), new Color32(34, 37, 41, 255));
                        GUI.Label(new Rect(pBox.x + 8f, pBox.y + 4f, pBox.width - 16f, 20f),
                            BureauLoc.Tf("hearing_passage_removed", i + 1),
                            GetKanjiStyle(10, new Color32(226, 218, 206, 255), TextAnchor.MiddleLeft));
                    }
                    else
                    {
                        bool isRestored = _state.IsPassageRestored(p.id);
                        Color pBg = isRestored ? new Color32(250, 238, 232, 255) : (isAdmitted ? new Color32(220, 234, 224, 255) : ColWashi);
                        Color pBorder = isRestored ? ColCrimsonBright : (isAdmitted ? ColGreen : ColBookStitch);
                        DrawPixelPanel(pBox, pBg, pBorder, (isAdmitted || isRestored) ? 2f : 1f);
                        string statusLabel = isRestored
                            ? BureauLoc.Tf("hearing_passage_restored", i + 1)
                            : (isAdmitted ? BureauLoc.Tf("hearing_passage_admitted", i + 1) : BureauLoc.Tf("hearing_passage_pending", i + 1));
                        GUI.Label(new Rect(pBox.x + 8f, pBox.y + 4f, 190f, 20f),
                            statusLabel,
                            GetKanjiStyle(10, isRestored ? ColCrimsonBright : (isAdmitted ? ColGreen : ColInkSoft), TextAnchor.MiddleLeft));

                        if (!_inHearingClosing)
                        {
                            Rect admitBtn = new Rect(pBox.xMax - 146f, pBox.y + 3f, 68f, 20f);
                            if (DrawPixelButton(admitBtn, isAdmitted ? BureauLoc.T("hearing_admitted_btn") : BureauLoc.T("hearing_admit_btn"), isAdmitted ? ColGreen : ColIndigo, ColPaperWhite, 9))
                            {
                                HearingPassageData pCap = p;
                                _pendingAction = () =>
                                {
                                    if (_state.AdmitHearingPassage(pCap.id))
                                    {
                                        _audio.Play("swipe", 0.04f, 0.7f);
                                        _visuals.TriggerHearingExpression("pleased", 1.5f);
                                        StartTypewriter(BureauLoc.T("hearing_admit_react"));
                                    }
                                };
                            }

                            Rect redBtn = new Rect(pBox.xMax - 74f, pBox.y + 3f, 68f, 20f);
                            if (DrawPixelButton(redBtn, BureauLoc.T("hearing_redact_btn"), ColCrimson, ColPaperWhite, 9))
                            {
                                HearingPassageData pCap = p;
                                _pendingAction = () => ToggleManualPassage(pCap);
                            }
                        }

                        Rect textRect = _passageRects[p.id];
                        GUI.Label(textRect, p.text, GetStyle(12, ColInk, false, TextAnchor.UpperLeft));
                    }

                    py += 132f;
                }
            }

            // 3) Right-side Brush & Undo Props (over world-space prop-brush & prop-undo)
            Rect brushHit = new Rect(868f, 166f, 80f, 94f);
            Rect brushTag = new Rect(brushHit.x, brushHit.yMax - 20f, brushHit.width, 20f);
            DrawPixelPanel(brushTag, _brushActive ? ColCrimson : ColInk, _brushActive ? ColOchre : ColBookStitch, 1f);
            GUI.Label(brushTag, _brushActive ? BureauLoc.T("hearing_brush_on") : BureauLoc.T("hearing_brush_off"), GetKanjiStyle(10, ColPaperWhite, TextAnchor.MiddleCenter));
            if (GUI.Button(brushHit, GUIContent.none, GUIStyle.none))
            {
                _pendingAction = () =>
                {
                    _brushActive = !_brushActive;
                    _visuals.SetHearingToolHighlight(_brushActive);
                    _audio.Play("pickup", 0.05f, 0.7f);
                };
            }

            Rect undoHit = new Rect(868f, 288f, 80f, 106f);
            Rect undoTag = new Rect(undoHit.x, undoHit.yMax - 20f, undoHit.width, 20f);
            DrawPixelPanel(undoTag, ColInk, ColWashi, 1f);
            GUI.Label(undoTag, BureauLoc.T("hearing_undo"), GetKanjiStyle(10, ColPaperWhite, TextAnchor.MiddleCenter));
            if (GUI.Button(undoHit, GUIContent.none, GUIStyle.none))
            {
                _pendingAction = () =>
                {
                    if (_visuals.UndoLastStroke())
                    {
                        _audio.Play("swipe", 0.06f, 0.7f);
                        RecomputeHearingBrushState(h, false);
                    }
                };
            }

            // Handle Freehand Sumi-Brush Mouse Dragging (spawns real Unity LineRenderers!)
            if (_brushActive && !_inHearingClosing && !_lightboxOpen)
                HandleHearingBrushInput(h);

            // Mirror opaque sumi-ink strokes over the OnGUI petition & sign card so ink visually covers text
            DrawHearingInkStrokesOverlay();
        }

        private void HandleHearingBrushInput(HearingData h)
        {
            Event ev = Event.current;
            if (ev == null) return;
            Vector2 pos = ev.mousePosition;

            bool insidePaintZone = _petitionWorkRect.Contains(pos) || _signBoxRect.Contains(pos);

            if (ev.type == EventType.MouseDown && ev.button == 0 && insidePaintZone)
            {
                _isDrawingStroke = true;
                _currentStroke = _visuals.BeginBrushStroke(pos);
                _audio.Play("brush", 0.08f, 0.65f);
                ev.Use();
            }
            else if (ev.type == EventType.MouseDrag && _isDrawingStroke && _currentStroke != null)
            {
                if (insidePaintZone)
                {
                    _visuals.AppendBrushPoint(_currentStroke, pos);
                    RecomputeHearingBrushState(h, true);
                }
                ev.Use();
            }
            else if (ev.type == EventType.MouseUp && _isDrawingStroke)
            {
                _isDrawingStroke = false;
                _currentStroke = null;
                RecomputeHearingBrushState(h, true);
                ev.Use();
            }
        }

        private void ToggleManualPassage(HearingPassageData p)
        {
            HearingData h = _db.GetHearing(_state.Data.activeHearingId);
            if (h == null || p == null || _state.Data.redactedIds.Contains(p.id)) return;

            if (_state.RedactHearingPassagePermanent(p.id))
            {
                _manualRedactedIds.Add(p.id);
                _audio.Play("brush", 0.06f, 0.9f);
                _integrityFlashTimer = 0.9f;
                if (_state.Data.stage == "audit")
                {
                    SyncVisualMode();
                }
                else
                {
                    TriggerPassageReaction(p);
                    RecomputeHearingBrushState(h, false);
                }
            }
        }

        private void RecomputeHearingBrushState(HearingData h, bool triggerNewReactions)
        {
            if (h == null) return;
            HashSet<string> prevRedacted = new HashSet<string>(_state.Data.redactedIds);
            List<string> nextRedacted = new List<string>();

            if (h.passages != null)
            {
                for (int i = 0; i < h.passages.Length; i++)
                {
                    HearingPassageData p = h.passages[i];
                    bool covered = _manualRedactedIds.Contains(p.id);
                    if (!covered && _passageRects.TryGetValue(p.id, out Rect pRect))
                    {
                        float cov = _visuals.ComputeHorizontalCoverage(pRect);
                        if (cov >= 0.25f) covered = true;
                    }
                    if (covered)
                    {
                        nextRedacted.Add(p.id);
                        if (triggerNewReactions && !prevRedacted.Contains(p.id))
                            TriggerPassageReaction(p);
                    }
                }
            }

            _state.SetHearingRedactions(nextRedacted);
            if (_state.Data.stage == "audit")
            {
                SyncVisualMode();
                return;
            }

            float sigLen = _visuals.ComputeStrokeLengthInside(_signBoxRect);
            bool nowSigned = _manualSigned || sigLen >= 24f;
            if (nowSigned && !_inHearingClosing)
                CommitHearingBySignature(h);
        }

        private void CommitHearingBySignature(HearingData h)
        {
            if (h == null || _inHearingClosing) return;
            _manualSigned = true;
            _state.SetHearingSignature(true);
            _inHearingClosing = true;
            int cut = _state.Data.redactedIds != null ? _state.Data.redactedIds.Count : 0;
            _visuals.TriggerHearingExpression(cut > 0 ? "shocked" : "pleased", 2.4f);
            string closing = cut > 0
                ? (!string.IsNullOrEmpty(h.closingRedacted) ? h.closingRedacted : BureauLoc.T("hearing_closing_redacted_fallback"))
                : (!string.IsNullOrEmpty(h.closingUnredacted) ? h.closingUnredacted : BureauLoc.T("hearing_closing_unredacted_fallback"));
            StartTypewriter(closing);
            _audio.Play("stamp", 0.04f, 0.9f);
        }

        private void TriggerPassageReaction(HearingPassageData p)
        {
            if (p == null) return;
            string expr = !string.IsNullOrEmpty(p.reactExpr) ? p.reactExpr : (p.sensitive ? "shocked" : "talk");
            _visuals.TriggerHearingExpression(expr, 1.9f);
            if (!string.IsNullOrEmpty(p.reactLine))
                StartTypewriter(p.reactLine);
        }

        private void DrawHearingInkStrokesOverlay()
        {
            IList<BrushStrokeData> strokes = _visuals.ActiveStrokes;
            if (strokes == null || strokes.Count == 0) return;

            for (int s = 0; s < strokes.Count; s++)
            {
                List<Vector2> pts = strokes[s].virtualPoints;
                if (pts.Count == 0) continue;

                for (int i = 0; i < pts.Count; i++)
                {
                    Vector2 a = pts[i];
                    Vector2 b = (i + 1 < pts.Count) ? pts[i + 1] : a;
                    float dist = Vector2.Distance(a, b);
                    int steps = Mathf.Max(1, Mathf.CeilToInt(dist / 3f));
                    for (int k = 0; k <= steps; k++)
                    {
                        Vector2 p = Vector2.Lerp(a, b, (float)k / steps);
                        float brushSize = _signBoxRect.Contains(p) ? 4f : 8f;
                        Fill(new Rect(p.x - brushSize * 0.5f, p.y - brushSize * 0.5f, brushSize, brushSize), ColInk);
                    }
                }
            }
        }

        // =====================================================================
        // SCREEN 7: CHAPTER DONE INTERSTITIAL
        // =====================================================================

        private void DrawChapterDoneScreen()
        {
            ChapterData ch = _state.CurrentChapter;
            ChapterRecord rec = _state.CurrentRecord;
            if (ch == null) return;

            DrawLanguageSwitcher(new Rect(804f, 10f, 144f, 26f));

            EndingResult standing = _state.ComputeEnding();
            _state.GetChapterAxes(ch.id, out int eraO, out int eraS, out int eraA);

            Rect card = new Rect(130f, 44f, 700f, 512f);
            Fill(new Rect(card.x + 8f, card.y + 8f, card.width, card.height), new Color(0f, 0f, 0f, 0.55f));
            DrawPixelPanel(card, ColNewsPaper, ColInk, 3f);

            Rect hdr = new Rect(card.x + 16f, card.y + 16f, card.width - 32f, 42f);
            DrawPixelPanel(hdr, ColGreen, ColInk, 2f);
            GUI.Label(hdr, BureauLoc.Tf("done_header", ch.eraLabel.ToUpperInvariant(), ch.years), GetStyle(16, ColPaperWhite, true, TextAnchor.MiddleCenter));

            int docCount = rec != null && rec.dossiers != null ? rec.dossiers.Count : 0;
            int hearCount = rec != null && rec.hearings != null ? rec.hearings.Count : 0;
            string summary = BureauLoc.Tf("done_summary", docCount, hearCount, ch.eraLabel, ch.years);
            GUI.Label(new Rect(card.x + 24f, hdr.yMax + 14f, card.width - 48f, 34f), summary, GetStyle(13, ColInk, false, TextAnchor.UpperLeft));

            // Condition bars panel showing immediate impact of this era's decisions
            Rect meterBox = new Rect(card.x + 20f, hdr.yMax + 52f, card.width - 40f, 266f);
            DrawPixelPanel(meterBox, ColWashi, ColInk, 2f);
            GUI.Label(new Rect(meterBox.x + 14f, meterBox.y + 10f, meterBox.width - 28f, 22f),
                BureauLoc.Tf("done_standing_after", ch.eraLabel.ToUpperInvariant()), GetStyle(12, ColCrimson, true, TextAnchor.MiddleLeft));
            Fill(new Rect(meterBox.x + 14f, meterBox.y + 34f, meterBox.width - 28f, 2f), ColBookStitch);

            int scaleMax = Mathf.Max(12, Mathf.Max(Mathf.Abs(standing.obedience), Mathf.Max(Mathf.Abs(standing.sympathy), Mathf.Abs(standing.archive))));
            float rowY = meterBox.y + 44f;
            DrawConditionBar(new Rect(meterBox.x + 14f, rowY, meterBox.width - 28f, 56f),
                BureauLoc.T("axis_obedience"), BureauLoc.T("axis_obedience_sub"),
                standing.obedience, eraO, scaleMax, ColCrimsonBright);
            rowY += 64f;
            DrawConditionBar(new Rect(meterBox.x + 14f, rowY, meterBox.width - 28f, 56f),
                BureauLoc.T("axis_sympathy"), BureauLoc.T("axis_sympathy_sub"),
                standing.sympathy, eraS, scaleMax, ColIndigo);
            rowY += 64f;
            DrawConditionBar(new Rect(meterBox.x + 14f, rowY, meterBox.width - 28f, 56f),
                BureauLoc.T("axis_archive"), BureauLoc.T("axis_archive_sub"),
                standing.archive, eraA, scaleMax, ColGreen);

            // Current ending trajectory callout
            Rect trajBox = new Rect(card.x + 20f, meterBox.yMax + 12f, card.width - 40f, 56f);
            DrawPixelPanel(trajBox, ColPaperWhite, ColInk, 1f);
            GUI.Label(new Rect(trajBox.x + 12f, trajBox.y + 6f, trajBox.width - 24f, 20f),
                BureauLoc.Tf("done_trajectory", standing.title.ToUpperInvariant()), GetStyle(12, ColCrimson, true, TextAnchor.MiddleLeft));
            GUI.Label(new Rect(trajBox.x + 12f, trajBox.y + 28f, trajBox.width - 24f, 24f),
                ch.nextChapterId != null && ch.nextChapterId.Length > 0
                    ? BureauLoc.T("done_next_hint")
                    : BureauLoc.T("done_final_hint"),
                GetStyle(11, ColInkSoft, false, TextAnchor.MiddleLeft));

            if (DrawPixelButton(new Rect(card.x + 20f, card.yMax - 54f, 150f, 38f), BureauLoc.T("btn_title_screen"), ColWashi, ColInk, 13))
                _pendingAction = ActionReturnToTitle;

            ChapterData nextCh = _db.GetChapter(ch.nextChapterId);
            string nextLabel = nextCh != null ? BureauLoc.Tf("done_proceed_to", nextCh.eraLabel) : BureauLoc.T("done_view_ending");
            if (DrawPixelButton(new Rect(card.xMax - 278f, card.yMax - 54f, 258f, 38f), nextLabel, ColCrimson, ColPaperWhite, 13))
            {
                _pendingAction = () =>
                {
                    if (nextCh != null) ActionStartChapter(nextCh.id);
                    else { _state.Data.stage = "ending"; _state.Save(); SyncVisualMode(); }
                };
            }
        }

        private void DrawConditionBar(Rect r, string label, string subtitle, int total, int eraDelta, int scaleMax, Color fillCol)
        {
            GUI.Label(new Rect(r.x, r.y, r.width * 0.62f, 18f), label, GetStyle(12, ColInk, true, TextAnchor.MiddleLeft));

            string deltaStr = eraDelta > 0
                ? BureauLoc.Tf("axis_delta_pos", eraDelta)
                : (eraDelta < 0 ? BureauLoc.Tf("axis_delta_neg", eraDelta) : BureauLoc.T("axis_delta_zero"));
            Color deltaCol = eraDelta > 0 ? fillCol : (eraDelta < 0 ? ColCrimsonBright : ColInkSoft);
            GUI.Label(new Rect(r.x + r.width * 0.56f, r.y, r.width * 0.44f, 18f),
                BureauLoc.Tf("axis_total_fmt", total, deltaStr), GetStyle(11, deltaCol, true, TextAnchor.MiddleRight));

            GUI.Label(new Rect(r.x, r.y + 18f, r.width, 16f), subtitle, GetStyle(10, ColInkSoft, false, TextAnchor.MiddleLeft));

            Rect track = new Rect(r.x, r.y + 36f, r.width, 16f);
            DrawPixelPanel(track, ColPaperWhite, ColInk, 2f);

            float frac = scaleMax > 0 ? Mathf.Clamp01((float)Mathf.Max(0, total) / scaleMax) : 0f;
            float innerW = (track.width - 4f) * frac;
            if (innerW > 0.5f)
            {
                Fill(new Rect(track.x + 2f, track.y + 2f, innerW, track.height - 4f), fillCol);
                Fill(new Rect(track.x + 2f, track.y + 2f, innerW, 3f), Color.Lerp(fillCol, ColPaperWhite, 0.28f));
            }
            // Subtle quarter tick dividers
            for (int t = 1; t < 4; t++)
            {
                float tx = track.x + 2f + (track.width - 4f) * (t * 0.25f);
                Fill(new Rect(tx, track.y + 2f, 1f, track.height - 4f), new Color(0.09f, 0.11f, 0.13f, 0.28f));
            }
        }

        private void DrawCompactBar(Rect r, string label, int value, int scaleMax, Color fillCol)
        {
            GUI.Label(new Rect(r.x, r.y, r.width, 14f), label, GetStyle(10, ColInk, true, TextAnchor.MiddleLeft));
            Rect track = new Rect(r.x, r.y + 15f, r.width, 11f);
            DrawPixelPanel(track, ColPaperWhite, ColInk, 1f);
            float frac = scaleMax > 0 ? Mathf.Clamp01((float)Mathf.Max(0, value) / scaleMax) : 0f;
            float w = (track.width - 2f) * frac;
            if (w > 0.5f) Fill(new Rect(track.x + 1f, track.y + 1f, w, track.height - 2f), fillCol);
        }

        // =====================================================================
        // PUNISHMENT LAYER SCREENS: PERFORMANCE REVIEW, PETITION AT DOOR, AUDIT
        // =====================================================================

        private void DrawPerformanceReviewScreen()
        {
            DrawLanguageSwitcher(new Rect(804f, 10f, 144f, 26f));

            PunishmentConfig cfg = _state.Config;
            PerformanceReviewInfo info = _state.Data.activeReview ?? new PerformanceReviewInfo();
            bool isDemotion = info.strikeNumber >= 2;

            Rect card = new Rect(110f, 64f, 740f, 472f);
            Fill(new Rect(card.x + 8f, card.y + 8f, card.width, card.height), new Color(0f, 0f, 0f, 0.62f));
            DrawPixelPanel(card, ColNewsPaper, ColCrimsonBright, 3f);

            Rect hdr = new Rect(card.x + 16f, card.y + 16f, card.width - 32f, 46f);
            DrawPixelPanel(hdr, isDemotion ? ColCrimsonBright : ColCrimson, ColInk, 2f);
            string title = isDemotion
                ? (!string.IsNullOrEmpty(cfg.demotionTitle) ? cfg.demotionTitle : BureauLoc.T("review_demotion_fallback"))
                : (!string.IsNullOrEmpty(cfg.reprimandTitle) ? cfg.reprimandTitle : BureauLoc.T("review_reprimand_fallback"));
            GUI.Label(hdr, title, GetKanjiStyle(15, ColPaperWhite, TextAnchor.MiddleCenter));

            Rect badgeRow = new Rect(card.x + 24f, hdr.yMax + 14f, card.width - 48f, 30f);
            DrawPixelPanel(badgeRow, ColWashi, ColInk, 1f);
            GUI.Label(new Rect(badgeRow.x + 10f, badgeRow.y, badgeRow.width - 20f, badgeRow.height),
                BureauLoc.Tf("review_strike_badge", info.strikeNumber, info.obedienceRatioPercent, Mathf.RoundToInt(cfg.obedienceThreshold * 100f)),
                GetStyle(11, ColCrimsonBright, true, TextAnchor.MiddleCenter));

            // Resolve live localized dossier title & stamp labels if language switched while viewing review
            string liveDossierTitle = info.mismatchDossierTitle ?? BureauLoc.T("review_recent_fallback");
            string liveChosenStamp = info.chosenStamp ?? BureauLoc.HeadingLabel("folklore");
            string liveExpectedStamp = info.expectedStamp ?? BureauLoc.HeadingLabel("state");
            if (!string.IsNullOrEmpty(info.mismatchDossierId) && _db != null)
            {
                DossierData liveDos = _db.GetDossier(info.mismatchDossierId);
                if (liveDos != null)
                {
                    liveDossierTitle = liveDos.title;
                    string exp = !string.IsNullOrEmpty(liveDos.expectedStamp) ? liveDos.expectedStamp : "state";
                    liveExpectedStamp = BureauLoc.HeadingLabel(exp);
                }
                FiledDossierRecord liveFiled = _state.FindFiledDossier(info.mismatchDossierId);
                if (liveFiled != null && !string.IsNullOrEmpty(liveFiled.heading))
                    liveChosenStamp = BureauLoc.HeadingLabel(liveFiled.heading);
            }

            string template = isDemotion
                ? (!string.IsNullOrEmpty(cfg.demotionBody) ? cfg.demotionBody : BureauLoc.T("review_demotion_body_fallback"))
                : (!string.IsNullOrEmpty(cfg.reprimandBody) ? cfg.reprimandBody : BureauLoc.T("review_reprimand_body_fallback"));
            string body = template
                .Replace("{dossierTitle}", liveDossierTitle)
                .Replace("{chosenStamp}", liveChosenStamp)
                .Replace("{expectedStamp}", liveExpectedStamp);

            Rect letterBox = new Rect(card.x + 24f, badgeRow.yMax + 14f, card.width - 48f, 186f);
            DrawPixelPanel(letterBox, ColPaperWhite, ColInk, 1f);
            GUI.Label(new Rect(letterBox.x + 18f, letterBox.y + 14f, letterBox.width - 36f, 22f),
                BureauLoc.T("review_memo_header"), GetStyle(10, ColInkSoft, true, TextAnchor.MiddleLeft));
            Fill(new Rect(letterBox.x + 18f, letterBox.y + 38f, letterBox.width - 36f, 1f), ColBookStitch);
            GUI.Label(new Rect(letterBox.x + 18f, letterBox.y + 48f, letterBox.width - 36f, 126f),
                body, GetStyle(13, ColInk, false, TextAnchor.UpperLeft));

            Rect flavorBox = new Rect(card.x + 24f, letterBox.yMax + 14f, card.width - 48f, 66f);
            DrawPixelPanel(flavorBox, new Color32(238, 214, 206, 255), ColCrimsonBright, 2f);
            string flavor = isDemotion
                ? (!string.IsNullOrEmpty(cfg.demotionFlavor) ? cfg.demotionFlavor : BureauLoc.T("review_demotion_flavor_fallback"))
                : (!string.IsNullOrEmpty(cfg.reprimandFlavor) ? cfg.reprimandFlavor : BureauLoc.T("review_reprimand_flavor_fallback"));
            GUI.Label(new Rect(flavorBox.x + 14f, flavorBox.y + 8f, flavorBox.width - 28f, flavorBox.height - 16f),
                flavor, GetKanjiStyle(13, ColCrimson, TextAnchor.MiddleCenter));

            if (DrawPixelButton(new Rect(card.xMax - 258f, card.yMax - 54f, 234f, 38f), BureauLoc.T("review_ack_btn"), ColInk, ColPaperWhite, 12))
            {
                _pendingAction = () =>
                {
                    _audio.Play("punch");
                    _state.ProceedFromReview();
                    SyncVisualMode();
                };
            }
        }

        private void DrawPetitionDoorScreen()
        {
            DrawLanguageSwitcher(new Rect(804f, 8f, 144f, 24f));

            PunishmentConfig cfg = _state.Config;
            Rect card = new Rect(76f, 38f, 808f, 524f);
            Fill(new Rect(card.x + 8f, card.y + 8f, card.width, card.height), new Color(0f, 0f, 0f, 0.65f));
            DrawPixelPanel(card, ColNewsPaper, ColCrimsonBright, 3f);

            Rect hdr = new Rect(card.x + 16f, card.y + 16f, card.width - 32f, 46f);
            DrawPixelPanel(hdr, ColCrimsonBright, ColInk, 2f);
            string title = !string.IsNullOrEmpty(cfg.petitionTitle) ? cfg.petitionTitle : BureauLoc.T("petition_title_fallback");
            GUI.Label(hdr, title, GetKanjiStyle(16, ColPaperWhite, TextAnchor.MiddleCenter));

            // Crowd strip showing villagers gathered at the wooden gate holding tablets & redacted copies
            Rect crowdStrip = new Rect(card.x + 20f, hdr.yMax + 12f, card.width - 40f, 114f);
            DrawPixelPanel(crowdStrip, new Color32(42, 46, 52, 255), ColInk, 2f);
            string[] villagers = { "char-kiyo", "char-genji", "char-oharu" };
            for (int i = 0; i < villagers.Length; i++)
            {
                Texture2D vt = Resources.Load<Texture2D>("Sprites/" + villagers[i]);
                if (vt != null)
                {
                    float vx = crowdStrip.x + 70f + i * 240f;
                    GUI.DrawTextureWithTexCoords(new Rect(vx, crowdStrip.y + 10f, 96f, 96f), vt, new Rect(4f / 6f, 0f, 1f / 6f, 1f));
                }
            }
            GUI.Label(new Rect(crowdStrip.x + 10f, crowdStrip.yMax - 22f, crowdStrip.width - 20f, 18f),
                BureauLoc.Tf("petition_crowd_banner", _state.Data.grievanceCounter, cfg.grievanceThreshold),
                GetStyle(10, ColOchre, true, TextAnchor.MiddleCenter));

            Rect bodyBox = new Rect(card.x + 20f, crowdStrip.yMax + 12f, card.width - 40f, 128f);
            DrawPixelPanel(bodyBox, ColPaperWhite, ColInk, 1f);
            string body = !string.IsNullOrEmpty(cfg.petitionBody) ? cfg.petitionBody : BureauLoc.T("petition_body_fallback");
            GUI.Label(new Rect(bodyBox.x + 16f, bodyBox.y + 12f, bodyBox.width - 32f, bodyBox.height - 24f),
                body, GetStyle(13, ColInk, false, TextAnchor.UpperLeft));

            // Forced binary choice cards
            float halfW = (card.width - 56f) * 0.5f;
            float choiceY = bodyBox.yMax + 14f;
            Rect capBox = new Rect(card.x + 20f, choiceY, halfW, 174f);
            DrawPixelPanel(capBox, ColWashi, ColIndigo, 2f);
            GUI.Label(new Rect(capBox.x + 12f, capBox.y + 10f, capBox.width - 24f, 24f),
                !string.IsNullOrEmpty(cfg.petitionCapitulateLabel) ? cfg.petitionCapitulateLabel : BureauLoc.T("petition_cap_label_fallback"),
                GetStyle(13, ColIndigo, true, TextAnchor.MiddleLeft));
            GUI.Label(new Rect(capBox.x + 12f, capBox.y + 38f, capBox.width - 24f, 80f),
                !string.IsNullOrEmpty(cfg.petitionCapitulateEffect) ? cfg.petitionCapitulateEffect : BureauLoc.T("petition_cap_effect_fallback"),
                GetStyle(11, ColInk, false, TextAnchor.UpperLeft));
            if (DrawPixelButton(new Rect(capBox.x + 12f, capBox.yMax - 44f, capBox.width - 24f, 34f), BureauLoc.T("petition_capitulate_btn"), ColIndigo, ColPaperWhite, 12))
            {
                _pendingAction = () =>
                {
                    _audio.Play("swipe");
                    _state.ResolvePetition("capitulate");
                    SyncVisualMode();
                    ShowToast(BureauLoc.Tf("toast_capitulate", cfg.capitulateObediencePenalty));
                };
            }

            Rect holdBox = new Rect(capBox.xMax + 16f, choiceY, halfW, 174f);
            DrawPixelPanel(holdBox, new Color32(238, 214, 206, 255), ColCrimsonBright, 2f);
            GUI.Label(new Rect(holdBox.x + 12f, holdBox.y + 10f, holdBox.width - 24f, 24f),
                !string.IsNullOrEmpty(cfg.petitionHoldFirmLabel) ? cfg.petitionHoldFirmLabel : BureauLoc.T("petition_hold_label_fallback"),
                GetStyle(13, ColCrimsonBright, true, TextAnchor.MiddleLeft));
            GUI.Label(new Rect(holdBox.x + 12f, holdBox.y + 38f, holdBox.width - 24f, 80f),
                !string.IsNullOrEmpty(cfg.petitionHoldFirmEffect) ? cfg.petitionHoldFirmEffect : BureauLoc.T("petition_hold_effect_fallback"),
                GetStyle(11, ColInk, false, TextAnchor.UpperLeft));
            if (DrawPixelButton(new Rect(holdBox.x + 12f, holdBox.yMax - 44f, holdBox.width - 24f, 34f), BureauLoc.T("petition_hold_btn"), ColCrimsonBright, ColPaperWhite, 12))
            {
                _pendingAction = () =>
                {
                    _audio.Play("punch");
                    _state.ResolvePetition("hold-firm");
                    SyncVisualMode();
                    ShowToast(BureauLoc.T("toast_hold_firm"));
                };
            }
        }

        private void DrawAuditScreen()
        {
            DrawLanguageSwitcher(new Rect(804f, 10f, 144f, 26f));

            PunishmentConfig cfg = _state.Config;
            Rect card = new Rect(120f, 72f, 720f, 456f);
            Fill(new Rect(card.x + 8f, card.y + 8f, card.width, card.height), new Color(0f, 0f, 0f, 0.62f));
            DrawPixelPanel(card, ColNewsPaper, ColCrimsonBright, 3f);

            Rect hdr = new Rect(card.x + 16f, card.y + 16f, card.width - 32f, 46f);
            DrawPixelPanel(hdr, ColCrimsonBright, ColInk, 2f);
            string title = !string.IsNullOrEmpty(cfg.auditTitle) ? cfg.auditTitle : BureauLoc.T("audit_title_fallback");
            GUI.Label(hdr, title, GetKanjiStyle(16, ColPaperWhite, TextAnchor.MiddleCenter));

            Rect bodyBox = new Rect(card.x + 24f, hdr.yMax + 16f, card.width - 48f, 134f);
            DrawPixelPanel(bodyBox, ColPaperWhite, ColInk, 1f);
            string body = !string.IsNullOrEmpty(cfg.auditBody) ? cfg.auditBody : BureauLoc.T("audit_body_fallback");
            GUI.Label(new Rect(bodyBox.x + 16f, bodyBox.y + 12f, bodyBox.width - 32f, bodyBox.height - 24f),
                body, GetStyle(13, ColInk, false, TextAnchor.UpperLeft));

            Rect restoredBox = new Rect(card.x + 24f, bodyBox.yMax + 14f, card.width - 48f, 162f);
            DrawPixelPanel(restoredBox, new Color32(250, 238, 232, 255), ColCrimsonBright, 2f);
            GUI.Label(new Rect(restoredBox.x + 14f, restoredBox.y + 10f, restoredBox.width - 28f, 22f),
                BureauLoc.Tf("audit_restored_hdr", cfg.auditObediencePenalty),
                GetKanjiStyle(11, ColCrimsonBright, TextAnchor.MiddleLeft));
            Fill(new Rect(restoredBox.x + 14f, restoredBox.y + 34f, restoredBox.width - 28f, 1f), ColCrimsonBright);

            string list = "";
            if (_state.Data.lastAuditRestoredIds != null && _state.Data.lastAuditRestoredIds.Count > 0)
            {
                for (int i = 0; i < _state.Data.lastAuditRestoredIds.Count; i++)
                    list += BureauLoc.Tf("audit_item_fmt", _state.Data.lastAuditRestoredIds[i]);
            }
            else
            {
                list = BureauLoc.T("audit_item_fallback");
            }
            GUI.Label(new Rect(restoredBox.x + 14f, restoredBox.y + 44f, restoredBox.width - 28f, 108f),
                list, GetKanjiStyle(12, ColInk, TextAnchor.UpperLeft));

            if (DrawPixelButton(new Rect(card.xMax - 248f, card.yMax - 54f, 224f, 38f), BureauLoc.T("audit_return_btn"), ColCrimson, ColPaperWhite, 12))
            {
                _pendingAction = () =>
                {
                    _audio.Play("swipe");
                    _state.DismissAudit();
                    SyncVisualMode();
                };
            }
        }

        // =====================================================================
        // SCREEN 8: 1912 EPILOGUE & NARRATIVE ENDING (4 ENDINGS INCL. DISMISSAL)
        // =====================================================================

        private string GetEndingEpilogue(string endingId)
        {
            if (endingId == "dismissal")
            {
                return !string.IsNullOrEmpty(_state.Config.dismissalEpilogue)
                    ? _state.Config.dismissalEpilogue
                    : BureauLoc.T("ending_dismissal_epilogue");
            }
            switch (endingId)
            {
                case "obedient":
                    return BureauLoc.T("epilogue_obedient");
                case "sympathetic":
                    return BureauLoc.T("epilogue_sympathetic");
                default:
                    return BureauLoc.T("epilogue_folklore");
            }
        }

        private void DrawEndingScreen()
        {
            DrawLanguageSwitcher(new Rect(804f, 6f, 144f, 24f));

            EndingResult ending = _state.ComputeEnding();

            Rect card = new Rect(68f, 34f, 824f, 532f);
            Fill(new Rect(card.x + 8f, card.y + 8f, card.width, card.height), new Color(0f, 0f, 0f, 0.58f));
            DrawPixelPanel(card, ColNewsPaper, ColInk, 3f);

            bool isDismissal = ending.endingId == "dismissal";
            Color bannerCol = isDismissal ? ColCrimsonBright : (ending.endingId == "obedient" ? ColCrimson : (ending.endingId == "sympathetic" ? ColIndigo : ColGreen));
            Rect hdr = new Rect(card.x + 16f, card.y + 16f, card.width - 32f, 48f);
            DrawPixelPanel(hdr, bannerCol, ColInk, 2f);
            string hdrText = isDismissal
                ? BureauLoc.Tf("ending_early_term", !string.IsNullOrEmpty(_state.Config.dismissalSubtitle) ? _state.Config.dismissalSubtitle : BureauLoc.T("ending_dismissal_subtitle"))
                : BureauLoc.Tf("ending_1912_hdr", ending.title.ToUpperInvariant());
            GUI.Label(hdr, hdrText, GetKanjiStyle(17, ColPaperWhite, TextAnchor.MiddleCenter));

            // Left column: Clerk (or Successor Clerk) portrait + Final standing summary
            Rect leftCol = new Rect(card.x + 16f, hdr.yMax + 14f, 224f, 384f);
            DrawPixelPanel(leftCol, ColWashi, ColInk, 2f);

            Texture2D clerkTex = Resources.Load<Texture2D>(isDismissal ? "Sprites/char-nakamura" : "Sprites/char-clerk");
            if (clerkTex != null)
            {
                Rect portraitBox = new Rect(leftCol.x + 48f, leftCol.y + 16f, 128f, 128f);
                DrawPixelPanel(portraitBox, isDismissal ? new Color32(58, 44, 44, 255) : ColNewsPaper, ColInk, 2f);
                GUI.DrawTextureWithTexCoords(
                    new Rect(portraitBox.x + 4f, portraitBox.y + 4f, portraitBox.width - 8f, portraitBox.height - 8f),
                    clerkTex, new Rect(0f, 0f, 1f / 6f, 1f));
            }
            string careerStatus = isDismissal
                ? BureauLoc.T("ending_status_dismissed")
                : (ending.completeCareer ? BureauLoc.T("ending_status_full") : BureauLoc.T("ending_status_partial"));
            GUI.Label(new Rect(leftCol.x + 10f, leftCol.y + 150f, leftCol.width - 20f, 22f),
                careerStatus, GetStyle(10, ColCrimson, true, TextAnchor.MiddleCenter));
            Fill(new Rect(leftCol.x + 14f, leftCol.y + 178f, leftCol.width - 28f, 1f), ColBookStitch);

            int maxFinal = Mathf.Max(12, Mathf.Max(Mathf.Abs(ending.obedience), Mathf.Max(Mathf.Abs(ending.sympathy), Mathf.Abs(ending.archive))));
            DrawCompactBar(new Rect(leftCol.x + 14f, leftCol.y + 190f, leftCol.width - 28f, 32f), BureauLoc.Tf("axis_short_obedience", ending.obedience), ending.obedience, maxFinal, ColCrimsonBright);
            DrawCompactBar(new Rect(leftCol.x + 14f, leftCol.y + 234f, leftCol.width - 28f, 32f), BureauLoc.Tf("axis_short_sympathy", ending.sympathy), ending.sympathy, maxFinal, ColIndigo);
            DrawCompactBar(new Rect(leftCol.x + 14f, leftCol.y + 278f, leftCol.width - 28f, 32f), BureauLoc.Tf("axis_short_archive", ending.archive), ending.archive, maxFinal, ColGreen);

            GUI.Label(new Rect(leftCol.x + 14f, leftCol.y + 324f, leftCol.width - 28f, 48f),
                BureauLoc.T("ending_footer_note"), GetStyle(9, ColInkSoft, false, TextAnchor.UpperCenter));

            // Right column: Epilogue narrative box
            Rect rightCol = new Rect(leftCol.xMax + 16f, hdr.yMax + 14f, card.width - leftCol.width - 48f, 384f);
            DrawPixelPanel(rightCol, ColPaperWhite, ColInk, 2f);
            GUI.Label(new Rect(rightCol.x + 18f, rightCol.y + 14f, rightCol.width - 36f, 26f),
                BureauLoc.Tf("ending_label", ending.title), GetStyle(16, bannerCol, true, TextAnchor.MiddleLeft));
            Fill(new Rect(rightCol.x + 18f, rightCol.y + 44f, rightCol.width - 36f, 2f), bannerCol);

            string epilogueText = VisibleTypeText();
            if (string.IsNullOrEmpty(epilogueText)) epilogueText = GetEndingEpilogue(ending.endingId);
            GUI.Label(new Rect(rightCol.x + 18f, rightCol.y + 56f, rightCol.width - 36f, rightCol.height - 72f),
                epilogueText, GetStyle(13, ColInk, false, TextAnchor.UpperLeft));

            // Footer buttons
            if (DrawPixelButton(new Rect(card.x + 16f, card.yMax - 52f, 150f, 38f), BureauLoc.T("btn_title_screen"), ColWashi, ColInk, 12))
                _pendingAction = ActionReturnToTitle;

            if (DrawPixelButton(new Rect(card.xMax - 486f, card.yMax - 52f, 224f, 38f), BureauLoc.T("btn_ledger"), ColIndigo, ColPaperWhite, 12))
                _pendingAction = () => { _state.Data.stage = "ledger"; _state.Save(); SyncVisualMode(); };

            if (DrawPixelButton(new Rect(card.xMax - 250f, card.yMax - 52f, 234f, 38f), BureauLoc.T("btn_credits"), ColCrimson, ColPaperWhite, 12))
                _pendingAction = () => { _state.Data.stage = "credits"; _state.Save(); SyncVisualMode(); };
        }

        // =====================================================================
        // SCREEN 9: 1912 ARCHIVE LEDGER & 3 NARRATIVE ENDINGS
        // =====================================================================

        private void DrawLedgerScreen()
        {
            DrawLanguageSwitcher(new Rect(768f, 2f, 144f, 20f));

            EndingResult ending = _state.ComputeEnding();

            Rect card = new Rect(46f, 24f, 868f, 552f);
            Fill(new Rect(card.x + 8f, card.y + 8f, card.width, card.height), new Color(0f, 0f, 0f, 0.55f));
            DrawPixelPanel(card, ColNewsPaper, ColInk, 3f);

            Rect hdr = new Rect(card.x + 14f, card.y + 14f, card.width - 28f, 44f);
            DrawPixelPanel(hdr, ColCrimson, ColInk, 2f);
            GUI.Label(hdr, BureauLoc.Tf("ledger_header", ending.title.ToUpperInvariant()), GetStyle(17, ColPaperWhite, true, TextAnchor.MiddleCenter));

            // Ending narrative plaque + compact final condition bars
            Rect endBox = new Rect(card.x + 16f, hdr.yMax + 8f, card.width - 32f, 96f);
            DrawPixelPanel(endBox, ColWashi, ColInk, 1f);
            string badge = _state.Data.dismissed
                ? BureauLoc.T("ledger_badge_dismissed")
                : (ending.completeCareer ? BureauLoc.T("ledger_badge_full") : BureauLoc.T("ledger_badge_partial"));
            GUI.Label(new Rect(endBox.x + 12f, endBox.y + 4f, endBox.width - 24f, 18f), BureauLoc.Tf("ledger_badge_line", badge, ending.title), GetKanjiStyle(11, ColCrimson, TextAnchor.MiddleLeft));
            GUI.Label(new Rect(endBox.x + 12f, endBox.y + 22f, endBox.width - 24f, 36f), ending.summary, GetStyle(11, ColInk, false, TextAnchor.UpperLeft));

            // Compact 3-bar condition strip along bottom of ending plaque
            int maxFinal = Mathf.Max(12, Mathf.Max(Mathf.Abs(ending.obedience), Mathf.Max(Mathf.Abs(ending.sympathy), Mathf.Abs(ending.archive))));
            float segW = (endBox.width - 40f) / 3f;
            DrawCompactBar(new Rect(endBox.x + 12f, endBox.y + 62f, segW, 28f), BureauLoc.Tf("axis_short_obedience", ending.obedience), ending.obedience, maxFinal, ColCrimsonBright);
            DrawCompactBar(new Rect(endBox.x + 20f + segW, endBox.y + 62f, segW, 28f), BureauLoc.Tf("axis_short_sympathy", ending.sympathy), ending.sympathy, maxFinal, ColIndigo);
            DrawCompactBar(new Rect(endBox.x + 28f + segW * 2f, endBox.y + 62f, segW, 28f), BureauLoc.Tf("axis_short_archive", ending.archive), ending.archive, maxFinal, ColGreen);

            // Side-by-side table header
            float colY = endBox.yMax + 8f;
            float leftW = (card.width - 48f) * 0.49f;
            Fill(new Rect(card.x + 16f, colY, leftW, 24f), ColIndigo);
            GUI.Label(new Rect(card.x + 22f, colY, leftW - 12f, 24f), BureauLoc.T("ledger_col_left"), GetStyle(10, ColPaperWhite, true, TextAnchor.MiddleLeft));
            Fill(new Rect(card.x + 24f + leftW, colY, leftW, 24f), ColInk);
            GUI.Label(new Rect(card.x + 30f + leftW, colY, leftW - 12f, 24f), BureauLoc.T("ledger_col_right"), GetStyle(10, ColPaperWhite, true, TextAnchor.MiddleLeft));

            // Scrollable side-by-side records
            Rect listView = new Rect(card.x + 16f, colY + 28f, card.width - 32f, 302f);
            List<KeyValuePair<string, string>> rows = BuildLedgerRows();
            float rowH = 82f;
            float totalH = Mathf.Max(listView.height - 4f, rows.Count * (rowH + 6f) + 8f);

            _ledgerScroll = GUI.BeginScrollView(listView, _ledgerScroll, new Rect(0f, 0f, listView.width - 18f, totalH));
            float ry = 2f;
            float halfW = (listView.width - 26f) * 0.5f;
            for (int i = 0; i < rows.Count; i++)
            {
                Rect lRect = new Rect(0f, ry, halfW - 3f, rowH);
                Rect rRect = new Rect(halfW + 3f, ry, halfW - 3f, rowH);
                DrawPixelPanel(lRect, ColWashi, ColBookStitch, 1f);
                DrawPixelPanel(rRect, ColPaperWhite, ColBookStitch, 1f);
                GUI.Label(new Rect(lRect.x + 8f, lRect.y + 4f, lRect.width - 16f, lRect.height - 8f), rows[i].Key, GetStyle(10, ColInk, false, TextAnchor.UpperLeft));
                GUI.Label(new Rect(rRect.x + 8f, rRect.y + 4f, rRect.width - 16f, rRect.height - 8f), rows[i].Value, GetKanjiStyle(10, ColInk, TextAnchor.UpperLeft));
                ry += rowH + 6f;
            }
            GUI.EndScrollView();

            // Footer buttons
            if (DrawPixelButton(new Rect(card.x + 16f, card.yMax - 46f, 136f, 34f), BureauLoc.T("btn_title_screen"), ColWashi, ColInk, 12))
                _pendingAction = ActionReturnToTitle;

            if (DrawPixelButton(new Rect(card.x + 162f, card.yMax - 46f, 154f, 34f), BureauLoc.T("btn_back_epilogue"), ColIndigo, ColPaperWhite, 12))
                _pendingAction = () => { _state.Data.stage = "ending"; _state.Save(); SyncVisualMode(); };

            if (DrawPixelButton(new Rect(card.xMax - 404f, card.yMax - 46f, 160f, 34f), BureauLoc.T("btn_new_career"), ColWashi, ColInk, 12))
                _pendingAction = ActionStartStory;

            if (DrawPixelButton(new Rect(card.xMax - 234f, card.yMax - 46f, 218f, 34f), BureauLoc.T("btn_credits"), ColCrimson, ColPaperWhite, 12))
                _pendingAction = () => { _state.Data.stage = "credits"; _state.Save(); SyncVisualMode(); };
        }

        // =====================================================================
        // SCREEN 10: ACKNOWLEDGEMENTS & CREDITS
        // =====================================================================

        private void DrawCreditsScreen()
        {
            DrawLanguageSwitcher(new Rect(804f, 8f, 144f, 24f));

            Rect card = new Rect(104f, 38f, 752f, 524f);
            Fill(new Rect(card.x + 8f, card.y + 8f, card.width, card.height), new Color(0f, 0f, 0f, 0.58f));
            DrawPixelPanel(card, ColNewsPaper, ColInk, 3f);

            Rect hdr = new Rect(card.x + 16f, card.y + 16f, card.width - 32f, 46f);
            DrawPixelPanel(hdr, ColCrimson, ColInk, 2f);
            GUI.Label(hdr, BureauLoc.T("credits_header"), GetStyle(17, ColPaperWhite, true, TextAnchor.MiddleCenter));

            // Designer & Institutional Acknowledgements plaque
            Rect ackBox = new Rect(card.x + 22f, hdr.yMax + 16f, card.width - 44f, 174f);
            DrawPixelPanel(ackBox, ColWashi, ColInk, 2f);
            GUI.Label(new Rect(ackBox.x + 16f, ackBox.y + 12f, ackBox.width - 32f, 24f),
                BureauLoc.T("credits_designer"), GetStyle(16, ColCrimson, true, TextAnchor.MiddleCenter));
            Fill(new Rect(ackBox.x + 60f, ackBox.y + 42f, ackBox.width - 120f, 2f), ColOchre);

            GUI.Label(new Rect(ackBox.x + 22f, ackBox.y + 52f, ackBox.width - 44f, 114f),
                BureauLoc.T("credits_inst_body"), GetStyle(13, ColInk, false, TextAnchor.UpperCenter));

            // Design references & archival sources plaque
            Rect refBox = new Rect(card.x + 22f, ackBox.yMax + 14f, card.width - 44f, 198f);
            DrawPixelPanel(refBox, ColPaperWhite, ColInk, 1f);
            GUI.Label(new Rect(refBox.x + 16f, refBox.y + 10f, refBox.width - 32f, 22f),
                BureauLoc.T("credits_refs_hdr"), GetStyle(12, ColIndigo, true, TextAnchor.MiddleLeft));
            Fill(new Rect(refBox.x + 16f, refBox.y + 34f, refBox.width - 32f, 1f), ColBookStitch);

            GUI.Label(new Rect(refBox.x + 16f, refBox.y + 42f, refBox.width - 32f, 148f),
                BureauLoc.T("credits_refs_body"), GetStyle(11, ColInk, false, TextAnchor.UpperLeft));

            // Footer buttons
            if (DrawPixelButton(new Rect(card.x + 22f, card.yMax - 52f, 194f, 38f), BureauLoc.T("btn_back_ledger"), ColIndigo, ColPaperWhite, 12))
                _pendingAction = () => { _state.Data.stage = "ledger"; _state.Save(); SyncVisualMode(); };

            if (DrawPixelButton(new Rect(card.xMax - 368f, card.yMax - 52f, 160f, 38f), BureauLoc.T("btn_title_screen"), ColWashi, ColInk, 12))
                _pendingAction = ActionReturnToTitle;

            if (DrawPixelButton(new Rect(card.xMax - 196f, card.yMax - 52f, 174f, 38f), BureauLoc.T("btn_new_career"), ColCrimson, ColPaperWhite, 12))
                _pendingAction = ActionStartStory;
        }

        private List<KeyValuePair<string, string>> BuildLedgerRows()
        {
            List<KeyValuePair<string, string>> rows = new List<KeyValuePair<string, string>>();
            if (_db == null || _db.chapters == null) return rows;

            for (int c = 0; c < _db.chapters.Length; c++)
            {
                ChapterData ch = _db.chapters[c];
                ChapterRecord rec = _state.GetRecord(ch.id);
                if (rec == null) continue;

                if (rec.dossiers != null)
                {
                    for (int d = 0; d < rec.dossiers.Count; d++)
                    {
                        FiledDossierRecord f = rec.dossiers[d];
                        DossierData dos = _db.GetDossier(f.id);
                        OutcomeData o = dos != null ? dos.GetOutcome(f.heading) : null;
                        string left = "[" + ch.eraLabel + "] " + (dos != null ? dos.title : f.id) + "\n" + (dos != null ? dos.summary : "");
                        int cutCount = f.redactedPassageIds != null ? f.redactedPassageIds.Count : 0;
                        string right = BureauLoc.Tf("ledger_stamped", BureauLoc.HeadingLabel(f.heading))
                            + (cutCount > 0 ? BureauLoc.Tf("ledger_erased", cutCount) : BureauLoc.T("ledger_unredacted"))
                            + BureauLoc.Tf("ledger_action_line", o != null ? o.action : "")
                            + BureauLoc.Tf("ledger_omitted_line", o != null ? o.localOmission : "");
                        rows.Add(new KeyValuePair<string, string>(left, right));
                    }
                }

                if (rec.hearings != null)
                {
                    for (int h = 0; h < rec.hearings.Count; h++)
                    {
                        FiledHearingRecord hr = rec.hearings[h];
                        HearingData hd = _db.GetHearing(hr.id);
                        int total = hd != null && hd.passages != null ? hd.passages.Length : 0;
                        int cut = hr.redactedIds != null ? hr.redactedIds.Count : 0;
                        int kept = Mathf.Max(0, total - cut);
                        string left = BureauLoc.Tf("ledger_hearing_left", hd != null ? hd.speakerName : hr.id, hd != null ? hd.documentTitle : "");
                        string right = BureauLoc.Tf("ledger_hearing_right", cut, total, kept);
                        rows.Add(new KeyValuePair<string, string>(left, right));
                    }
                }
            }
            return rows;
        }

        // =====================================================================
        // MODAL: FULL-RES ARTWORK LIGHTBOX & HISTORIAN'S NOTE
        // =====================================================================

        private void DrawLightboxModal()
        {
            Fill(new Rect(0f, 0f, BureauSceneVisuals.VirtualWidth, BureauSceneVisuals.VirtualHeight), new Color(0f, 0f, 0f, 0.78f));

            Rect box = new Rect(78f, 36f, 804f, 528f);
            DrawPixelPanel(box, ColNewsPaper, ColInk, 3f);

            Rect hdr = new Rect(box.x + 14f, box.y + 14f, box.width - 110f, 34f);
            DrawPixelPanel(hdr, ColInk, ColInk, 1f);
            GUI.Label(new Rect(hdr.x + 10f, hdr.y, hdr.width - 20f, hdr.height), BureauLoc.T("lightbox_header"), GetStyle(13, ColPaperWhite, true, TextAnchor.MiddleLeft));

            if (DrawPixelButton(new Rect(box.xMax - 90f, box.y + 14f, 76f, 34f), BureauLoc.T("lightbox_close"), ColCrimson, ColPaperWhite, 12))
                _pendingAction = CloseLightbox;

            Texture2D tex = GetArtworkTexture(_lightboxArtId);
            ArtworkData art = _db != null ? _db.GetArtwork(_lightboxArtId) : null;

            float textX = box.x + 18f;
            float textW = box.width - 36f;

            if (tex != null)
            {
                Rect imgBox = new Rect(box.x + 18f, hdr.yMax + 14f, 368f, 444f);
                DrawPixelPanel(imgBox, ColInk, ColInk, 2f);
                GUI.DrawTexture(new Rect(imgBox.x + 6f, imgBox.y + 6f, imgBox.width - 12f, imgBox.height - 12f), tex, ScaleMode.ScaleToFit);
                textX = imgBox.xMax + 16f;
                textW = box.xMax - textX - 18f;
            }

            string info = _lightboxTitle + "\n\n";
            if (art != null)
            {
                info += BureauLoc.T("lightbox_print_record") + "\n"
                    + art.title + " (" + art.date + ")\n"
                    + BureauLoc.Tf("lightbox_artist", art.artist) + "\n"
                    + BureauLoc.Tf("lightbox_institution", art.institution) + "\n"
                    + (!string.IsNullOrEmpty(art.accession) ? BureauLoc.Tf("lightbox_accession", art.accession) + "\n" : "")
                    + (!string.IsNullOrEmpty(art.license) ? BureauLoc.Tf("lightbox_license", art.license) + "\n" : "")
                    + (!string.IsNullOrEmpty(art.context) ? "\n" + art.context + "\n" : "")
                    + "\n";
            }
            if (!string.IsNullOrEmpty(_lightboxDocumented))
                info += BureauLoc.T("lightbox_hist_note") + "\n" + _lightboxDocumented + "\n\n";
            if (!string.IsNullOrEmpty(_lightboxSource))
                info += BureauLoc.T("lightbox_citation") + "\n" + _lightboxSource;

            Rect scrollView = new Rect(textX, hdr.yMax + 14f, textW, 444f);
            GUIStyle st = GetTimesStyle(15, ColInk, TextAnchor.UpperLeft);
            float h = Mathf.Max(scrollView.height - 4f, st.CalcHeight(new GUIContent(info), scrollView.width - 18f) + 12f);
            _lightboxScroll = GUI.BeginScrollView(scrollView, _lightboxScroll, new Rect(0f, 0f, scrollView.width - 18f, h));
            GUI.Label(new Rect(0f, 0f, scrollView.width - 18f, h), info, st);
            GUI.EndScrollView();
        }

        // =====================================================================
        // PIXEL UI HELPERS (Zero external GUI dependencies)
        // =====================================================================

        private const bool EnableLanguageSwitcher = true;

        private void DrawStampHoverTooltip(string heading, float alpha)
        {
            StampTooltipData tip = _db != null ? _db.GetStampTooltip(heading) : null;
            if (tip == null || string.IsNullOrEmpty(tip.tooltip)) return;

            int idx = System.Array.IndexOf(BureauHeadings.Ordered, heading);
            if (idx < 0) return;
            Rect sr = BureauSceneVisuals.GetStampRackVirtualRect(idx);

            // Place strictly to the left of the stamp rack hitbox (sr.x - 16) with 12px margin — zero hitbox overlap
            float tipW = 388f;
            float tipH = 36f;
            float tipX = Mathf.Max(16f, sr.x - 16f - 12f - tipW);
            float tipY = Mathf.Clamp(sr.y + (sr.height - tipH) * 0.5f, 48f, 540f);
            Rect card = new Rect(tipX, tipY, tipW, tipH);

            Color prev = GUI.color;
            GUI.color = new Color(1f, 1f, 1f, Mathf.Clamp01(alpha));
            // Drop shadow + paper-texture tooltip card
            Fill(new Rect(card.x + 3f, card.y + 3f, card.width, card.height), new Color(0f, 0f, 0f, 0.35f));
            DrawPixelPanel(card, ColNewsPaper, BureauHeadings.InkColor(heading), 2f);
            // Subtle paper grain rules
            for (float gy = card.y + 6f; gy < card.yMax - 4f; gy += 6f)
                Fill(new Rect(card.x + 3f, gy, card.width - 6f, 1f), new Color(0.68f, 0.62f, 0.52f, 0.18f));
            // Left color bar + single-line destiny description
            Fill(new Rect(card.x + 2f, card.y + 2f, 5f, card.height - 4f), BureauHeadings.InkColor(heading));
            GUIStyle st = GetStyle(10, ColInk, true, TextAnchor.MiddleLeft);
            st.wordWrap = false;
            GUI.Label(new Rect(card.x + 12f, card.y + 2f, card.width - 18f, card.height - 4f), tip.tooltip, st);
            GUI.color = prev;
        }

        private void DrawManualOverlay()
        {
            Fill(new Rect(0f, 0f, BureauSceneVisuals.VirtualWidth, BureauSceneVisuals.VirtualHeight), new Color(0f, 0f, 0f, 0.74f));

            // Keep top-left Manual button clickable to close with the same button
            if (DrawPixelButton(new Rect(72f, 10f, 74f, 26f), BureauLoc.T("btn_close"), ColCrimson, ColPaperWhite, 11))
                _pendingAction = () => { _manualOpen = false; _audio.Play("swipe", 0.04f, 0.7f); };

            Rect box = new Rect(64f, 44f, 832f, 520f);
            Fill(new Rect(box.x + 6f, box.y + 6f, box.width, box.height), new Color(0f, 0f, 0f, 0.45f));
            DrawPixelPanel(box, ColNewsPaper, ColInk, 3f);

            Rect hdr = new Rect(box.x + 14f, box.y + 12f, box.width - 122f, 34f);
            DrawPixelPanel(hdr, ColInk, ColInk, 1f);
            GUI.Label(new Rect(hdr.x + 10f, hdr.y, hdr.width - 20f, hdr.height),
                BureauLoc.T("manual_header"), GetKanjiStyle(13, ColPaperWhite, TextAnchor.MiddleLeft));

            if (DrawPixelButton(new Rect(box.xMax - 100f, box.y + 12f, 86f, 34f), BureauLoc.T("btn_close_esc"), ColCrimson, ColPaperWhite, 11))
                _pendingAction = () => { _manualOpen = false; _audio.Play("swipe", 0.04f, 0.7f); };

            // Dynamic Era Directive Card (single source of truth reused from Chapter Intro, with #9E2B25 highlights)
            ChapterData ch = _state != null ? _state.CurrentChapter : null;
            Rect eraCard = new Rect(box.x + 16f, hdr.yMax + 10f, box.width - 32f, 94f);
            DrawPixelPanel(eraCard, new Color32(239, 233, 220, 255), ColInk, 2f);
            string dirTitle = ch != null && !string.IsNullOrEmpty(ch.eraDirectiveTitle)
                ? ch.eraDirectiveTitle
                : BureauLoc.T("manual_era_fallback");
            string dirRich = ch != null ? FormatDirectiveBulletsRich(ch) : "";
            GUI.Label(new Rect(eraCard.x + 12f, eraCard.y + 5f, eraCard.width - 24f, 18f), dirTitle, GetStyle(11, ColCrimson, true, TextAnchor.MiddleLeft));
            GUI.Label(new Rect(eraCard.x + 12f, eraCard.y + 24f, eraCard.width - 24f, 64f), dirRich, GetRichStyle(10, ColInk, TextAnchor.UpperLeft));

            // Four Stamp Manual Entries in a crisp 2x2 grid (loaded from BureauData.json stampTooltips[])
            float gridTop = eraCard.yMax + 10f;
            float cellW = (box.width - 44f) * 0.5f;
            float cellH = 166f;
            for (int i = 0; i < 4; i++)
            {
                string heading = BureauHeadings.Ordered[i];
                StampTooltipData entry = _db != null ? _db.GetStampTooltip(heading) : null;
                int col = i % 2;
                int row = i / 2;
                Rect cell = new Rect(box.x + 16f + col * (cellW + 12f), gridTop + row * (cellH + 10f), cellW, cellH);
                Color accent = BureauHeadings.InkColor(heading);
                DrawPixelPanel(cell, ColPaperWhite, accent, 2f);

                Rect cellHdr = new Rect(cell.x + 2f, cell.y + 2f, cell.width - 4f, 28f);
                Fill(cellHdr, accent);
                string mTitle = entry != null && !string.IsNullOrEmpty(entry.manualTitle)
                    ? entry.manualTitle
                    : (BureauHeadings.Label(heading).ToUpperInvariant() + " (" + BureauHeadings.Kanji(heading) + ")");
                GUI.Label(new Rect(cellHdr.x + 8f, cellHdr.y, cellHdr.width - 16f, cellHdr.height), mTitle, GetKanjiStyle(11, ColPaperWhite, TextAnchor.MiddleLeft));

                string mBody = entry != null && !string.IsNullOrEmpty(entry.manualBody) ? entry.manualBody : "";
                GUI.Label(new Rect(cell.x + 10f, cellHdr.yMax + 8f, cell.width - 20f, cell.height - 42f), mBody, GetStyle(11, ColInk, false, TextAnchor.UpperLeft));
            }
        }

        private void DrawLanguageSwitcher(Rect r)
        {
            if (!EnableLanguageSwitcher) return;
            string[] codes = { "en", "zh", "ja" };
            string[] labels = { "EN", "中文", "日本語" };
            float gap = 3f;
            float btnW = (r.width - gap * 2f) / 3f;
            Vector2 mouse = Event.current.mousePosition;

            for (int i = 0; i < 3; i++)
            {
                Rect br = new Rect(r.x + i * (btnW + gap), r.y, btnW, r.height);
                bool active = BureauLoc.Current == codes[i];
                bool hover = br.Contains(mouse);
                Color bg = active ? ColCrimson : (hover ? Color.Lerp(ColInk, ColBookTan, 0.25f) : ColInk);
                Color border = active ? ColOchre : (hover ? ColWashi : ColBookStitch);
                Color fg = active ? ColPaperWhite : ColWashi;

                DrawPixelPanel(br, bg, border, active ? 2f : 1f);
                GUIStyle st = GetKanjiStyle(10, fg, TextAnchor.MiddleCenter);
                st.wordWrap = false;
                GUI.Label(br, labels[i], st);

                if (GUI.Button(br, GUIContent.none, GUIStyle.none))
                {
                    string targetCode = codes[i];
                    _pendingAction = () => SwitchLanguage(targetCode);
                }
            }
        }

        private GUIStyle GetTimesStyle(int size, Color color, TextAnchor align)
        {
            bool cjk = BureauLoc.IsCjk;
            int tunedSize = cjk ? Mathf.Max(12, size) : size;
            string key = (cjk ? "TIMES_CJK|" : "TIMES|") + tunedSize + "|" + ColorUtility.ToHtmlStringRGBA(color) + "|" + (int)align;
            if (!_styleCache.TryGetValue(key, out GUIStyle style))
            {
                Font f = cjk
                    ? (_cjkReadableFont != null ? _cjkReadableFont : _kanjiFont)
                    : (_timesFont != null ? _timesFont : _serifFont);
                style = new GUIStyle
                {
                    font = f,
                    fontSize = tunedSize,
                    fontStyle = FontStyle.Normal,
                    wordWrap = true,
                    richText = false,
                    alignment = align
                };
                style.normal.textColor = color;
                _styleCache[key] = style;
            }
            return style;
        }

        private GUIStyle GetKanjiStyle(int size, Color color, TextAnchor align)
        {
            int tunedSize = Mathf.Max(11, size);
            string key = "CJK|" + tunedSize + "|" + ColorUtility.ToHtmlStringRGBA(color) + "|" + (int)align;
            if (!_styleCache.TryGetValue(key, out GUIStyle style))
            {
                style = new GUIStyle
                {
                    font = _kanjiFont != null ? _kanjiFont : _sansFont,
                    fontSize = tunedSize,
                    fontStyle = FontStyle.Normal,
                    wordWrap = true,
                    richText = false,
                    alignment = align
                };
                style.normal.textColor = color;
                _styleCache[key] = style;
            }
            return style;
        }

        private GUIStyle GetStyle(int size, Color color, bool serif, TextAnchor align)
        {
            if (BureauLoc.IsCjk)
            {
                int cjkSize = Mathf.Max(11, size + 1);
                string cjkKey = "CJK_UI|" + cjkSize + "|" + ColorUtility.ToHtmlStringRGBA(color) + "|" + (int)align;
                if (!_styleCache.TryGetValue(cjkKey, out GUIStyle cjkStyle))
                {
                    cjkStyle = new GUIStyle
                    {
                        font = _kanjiFont != null ? _kanjiFont : _sansFont,
                        fontSize = cjkSize,
                        fontStyle = FontStyle.Normal,
                        wordWrap = true,
                        richText = false,
                        alignment = align
                    };
                    cjkStyle.normal.textColor = color;
                    _styleCache[cjkKey] = cjkStyle;
                }
                return cjkStyle;
            }

            int tunedSize = size <= 10 ? 13 : (size <= 14 ? size + 3 : size + 2);
            string key = tunedSize + "|" + ColorUtility.ToHtmlStringRGBA(color) + "|PX|" + (int)align;
            if (!_styleCache.TryGetValue(key, out GUIStyle style))
            {
                style = new GUIStyle
                {
                    font = serif ? (_serifFont != null ? _serifFont : _sansFont) : (_sansFont != null ? _sansFont : _serifFont),
                    fontSize = tunedSize,
                    fontStyle = FontStyle.Normal,
                    wordWrap = true,
                    richText = false,
                    alignment = align
                };
                style.normal.textColor = color;
                _styleCache[key] = style;
            }
            return style;
        }

        private static void Fill(Rect r, Color c)
        {
            Color old = GUI.color;
            GUI.color = c;
            GUI.DrawTexture(r, Texture2D.whiteTexture);
            GUI.color = old;
        }

        private static void DrawPixelBorder(Rect r, Color c, float t)
        {
            Fill(new Rect(r.x, r.y, r.width, t), c);
            Fill(new Rect(r.x, r.yMax - t, r.width, t), c);
            Fill(new Rect(r.x, r.y, t, r.height), c);
            Fill(new Rect(r.xMax - t, r.y, t, r.height), c);
        }

        private static void DrawPixelPanel(Rect r, Color bg, Color border, float borderPx)
        {
            Fill(r, bg);
            DrawPixelBorder(r, border, borderPx);
        }

        private bool DrawPixelButton(Rect r, string label, Color bg, Color fg, int fontSize = 13)
        {
            bool hover = r.Contains(Event.current.mousePosition);
            Color fillCol = hover ? Color.Lerp(bg, Color.white, 0.14f) : bg;
            DrawPixelPanel(r, fillCol, hover ? ColOchre : ColInk, 2f);
            GUI.Label(r, label, GetStyle(fontSize, fg, true, TextAnchor.MiddleCenter));
            return GUI.Button(r, GUIContent.none, GUIStyle.none);
        }

        private void DrawSectionHeading(ref float y, float w, string text)
        {
            GUI.Label(new Rect(0f, y, w, 24f), text.ToUpperInvariant(), GetStyle(13, ColCrimson, true, TextAnchor.MiddleLeft));
            Fill(new Rect(0f, y + 24f, w, 1f), ColBookStitch);
            y += 30f;
        }

        private void DrawParagraph(ref float y, float w, string text, int size = 12)
        {
            GUIStyle st = GetStyle(size, ColInk, false, TextAnchor.UpperLeft);
            float h = st.CalcHeight(new GUIContent(text), w) + 6f;
            GUI.Label(new Rect(0f, y, w, h), text, st);
            y += h + 6f;
        }
    }
}
