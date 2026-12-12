using System.Collections.Generic;
using UnityEngine;

namespace GhostGodGo.Bureau
{
    public enum BureauVisualMode
    {
        Menu,
        Briefing,
        OfficeDesk,
        HearingRoom,
        Ledger
    }

    public class BrushStrokeData
    {
        public GameObject hostObject;
        public LineRenderer lineRenderer;
        public readonly List<Vector2> virtualPoints = new List<Vector2>();
    }

    public class BureauSceneVisuals : MonoBehaviour
    {
        public const float VirtualWidth = 960f;
        public const float VirtualHeight = 600f;
        public const float NativeWidth = 480f;
        public const float NativeHeight = 300f;
        public const float PixelsPerUnit = 16f;
        public const float WorldWidth = NativeWidth / PixelsPerUnit;     // 30.0
        public const float WorldHeight = NativeHeight / PixelsPerUnit;   // 18.75
        public const float VirtualToWorldScale = WorldWidth / VirtualWidth; // 0.03125

        private static readonly Color ObsidianBar = new Color32(17, 21, 24, 255); // #111518
        private static readonly Color SumiInk = new Color32(23, 28, 34, 255);     // #171C22

        private Camera _backdropCamera;
        private Camera _mainCamera;
        private Material _lineMaterial;

        private readonly Dictionary<string, Texture2D> _textures = new Dictionary<string, Texture2D>();
        private readonly Dictionary<string, Sprite> _singleSprites = new Dictionary<string, Sprite>();
        private readonly Dictionary<string, Sprite[]> _charFrames = new Dictionary<string, Sprite[]>();
        private readonly Dictionary<string, Sprite[]> _weatherFrames = new Dictionary<string, Sprite[]>();

        // Scene mode roots
        private GameObject _menuRoot;
        private GameObject _briefingRoot;
        private GameObject _deskRoot;
        private GameObject _hearingRoot;
        private GameObject _strokesRoot;

        // Menu / Briefing renderers
        private SpriteRenderer _menuBg;

        // Office desk renderers (Mode A)
        private SpriteRenderer _traySr;
        private SpriteRenderer _stackSr;
        private SpriteRenderer _timecardSr;
        private readonly SpriteRenderer[] _stampRackSr = new SpriteRenderer[4];
        private SpriteRenderer _tutorialCharSr;

        // Hearing room renderers (Mode B)
        private SpriteRenderer _hearingOfficeSr;
        private SpriteRenderer _hearingCharSr;
        private SpriteRenderer _brushPropSr;

        // Active mode & animations
        private BureauVisualMode _mode = BureauVisualMode.Menu;
        private bool _reducedMotion;
        private float _animClock;

        // Hearing character state machine (6-frame horizontal strip: idle1, idle2, blink, talk, shocked, pleased)
        private string _activeCharId = "char-nakamura";
        private string _activeWeatherKey = "bg-hearing-office";
        private bool _hasRealHearingOfficeBg;
        private bool _isTalking;
        private int _overrideFrame = -1;
        private float _overrideTimer;
        private float _blinkCountdown = 3.4f;
        private float _blinkDuration;

        // Desk state feedback
        private int _stackRemaining;
        private bool _canTurnIn;
        private bool _canClockOut;
        private string _heldHeading = "";
        private bool _showTutorialGuide;
        private string _tutorialCharId = "char-nakamura";

        // Mode B strokes
        private readonly List<BrushStrokeData> _strokes = new List<BrushStrokeData>();

        public Rect ViewportScreenRect { get; private set; }
        public float ViewportScale { get; private set; }
        public IList<BrushStrokeData> ActiveStrokes { get { return _strokes; } }

        public bool ReducedMotion
        {
            get { return _reducedMotion; }
            set { _reducedMotion = value; }
        }

        public void Initialize()
        {
            SetupCameras();
            SetupMaterials();
            LoadAllSprites();
            BuildSceneRoots();
            UpdateViewport();
            SetMode(BureauVisualMode.Menu);
        }

        private void SetupCameras()
        {
            GameObject bgCamGo = new GameObject("BackdropCamera");
            bgCamGo.transform.SetParent(transform, false);
            _backdropCamera = bgCamGo.AddComponent<Camera>();
            _backdropCamera.orthographic = true;
            _backdropCamera.orthographicSize = 1f;
            _backdropCamera.clearFlags = CameraClearFlags.SolidColor;
            _backdropCamera.backgroundColor = ObsidianBar;
            _backdropCamera.cullingMask = 0;
            _backdropCamera.depth = -10;

            GameObject mainCamGo = new GameObject("BureauCamera");
            mainCamGo.transform.SetParent(transform, false);
            mainCamGo.transform.position = new Vector3(0f, 0f, -10f);
            _mainCamera = mainCamGo.AddComponent<Camera>();
            _mainCamera.orthographic = true;
            _mainCamera.orthographicSize = WorldHeight * 0.5f; // 9.375f -> 30 x 18.75 world units
            _mainCamera.clearFlags = CameraClearFlags.SolidColor;
            _mainCamera.backgroundColor = ObsidianBar;
            _mainCamera.nearClipPlane = 0.1f;
            _mainCamera.farClipPlane = 50f;
            _mainCamera.depth = 0;
        }

        private void SetupMaterials()
        {
            Shader spriteShader = Shader.Find("Sprites/Default");
            if (spriteShader == null) spriteShader = Shader.Find("Unlit/Color");
            _lineMaterial = new Material(spriteShader);
            _lineMaterial.color = SumiInk;
        }

        private void LoadAllSprites()
        {
            // Backgrounds
            LoadSingleSprite("bg-menu-dither", CreateFallbackMenuBg);
            LoadSingleSprite("bg-office-table", CreateFallbackOfficeTableBg);
            LoadSingleSprite("bg-hearing-mat", CreateFallbackHearingMatBg);

            // Hearing window / office left panel (2-frame weather strips)
            LoadWeatherStrip("bg-hearing-office", "rain");
            LoadWeatherStrip("bg-office-window", "rain");
            LoadWeatherStrip("bg-office-evening", "evening");
            LoadWeatherStrip("bg-office-overcast", "overcast");

            // Props & stamps
            LoadSingleSprite("prop-tray", CreateFallbackTray);
            LoadSingleSprite("prop-stack", CreateFallbackStack);
            LoadSingleSprite("prop-timecard", CreateFallbackTimecard);
            LoadSingleSprite("prop-brush", CreateFallbackBrush);
            LoadSingleSprite("prop-undo", CreateFallbackUndo);

            for (int i = 0; i < BureauHeadings.Ordered.Length; i++)
            {
                string h = BureauHeadings.Ordered[i];
                Color c = BureauHeadings.InkColor(h);
                LoadSingleSprite("stamp-" + h, () => CreateFallbackStamp(c));
                LoadSingleSprite("ink-" + h, () => CreateFallbackInkSeal(c));
            }

            // 6 animated pixel characters (384x64 -> 6 frames of 64x64)
            string[] charIds = { "char-nakamura", "char-clerk", "char-kiyo", "char-genji", "char-oharu", "char-bookseller" };
            for (int i = 0; i < charIds.Length; i++)
                LoadCharacterStrip(charIds[i]);
        }

        private Texture2D LoadPointTexture(string key)
        {
            if (_textures.TryGetValue(key, out Texture2D cached) && cached != null)
                return cached;

            Texture2D tex = Resources.Load<Texture2D>("Sprites/" + key);
            if (tex == null) tex = Resources.Load<Texture2D>("Art/" + key);
            if (tex != null)
            {
                tex.filterMode = FilterMode.Point;
                tex.wrapMode = TextureWrapMode.Clamp;
                _textures[key] = tex;
            }
            return tex;
        }

        private void LoadSingleSprite(string key, System.Func<Texture2D> fallbackFactory)
        {
            Texture2D tex = LoadPointTexture(key);
            if (tex == null && fallbackFactory != null)
            {
                tex = fallbackFactory();
                tex.filterMode = FilterMode.Point;
                tex.wrapMode = TextureWrapMode.Clamp;
                _textures[key] = tex;
            }
            if (tex != null)
            {
                Sprite sp = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), PixelsPerUnit, 0, SpriteMeshType.FullRect);
                _singleSprites[key] = sp;
            }
        }

        private void LoadWeatherStrip(string key, string weatherHint)
        {
            Texture2D tex = LoadPointTexture(key);
            if (key == "bg-hearing-office")
                _hasRealHearingOfficeBg = tex != null;
            if (tex == null && key == "bg-hearing-office")
            {
                tex = CreateFallbackHearingOfficeStrip(weatherHint);
                tex.filterMode = FilterMode.Point;
                tex.wrapMode = TextureWrapMode.Clamp;
                _textures[key] = tex;
            }
            if (tex == null) return;

            int frameCount = (tex.width > tex.height * 0.78f) ? 2 : 1;
            int fw = tex.width / frameCount;
            Sprite[] frames = new Sprite[frameCount];
            for (int f = 0; f < frameCount; f++)
            {
                frames[f] = Sprite.Create(
                    tex,
                    new Rect(f * fw, 0, fw, tex.height),
                    new Vector2(0.5f, 0.5f),
                    PixelsPerUnit,
                    0,
                    SpriteMeshType.FullRect);
            }
            _weatherFrames[key] = frames;
        }

        private void LoadCharacterStrip(string key)
        {
            Texture2D tex = LoadPointTexture(key);
            if (tex == null)
            {
                tex = CreateFallbackCharacterStrip(key);
                tex.filterMode = FilterMode.Point;
                tex.wrapMode = TextureWrapMode.Clamp;
                _textures[key] = tex;
            }

            int frameCount = Mathf.Max(1, tex.width / Mathf.Max(1, tex.height));
            int fw = tex.width / frameCount;
            Sprite[] frames = new Sprite[frameCount];
            for (int f = 0; f < frameCount; f++)
            {
                frames[f] = Sprite.Create(
                    tex,
                    new Rect(f * fw, 0, fw, tex.height),
                    new Vector2(0.5f, 0.5f),
                    PixelsPerUnit,
                    0,
                    SpriteMeshType.FullRect);
            }
            _charFrames[key] = frames;
        }

        public Texture2D GetTexture(string key)
        {
            return _textures.TryGetValue(key, out Texture2D tex) ? tex : null;
        }

        public Sprite GetSprite(string key)
        {
            return _singleSprites.TryGetValue(key, out Sprite sp) ? sp : null;
        }

        private SpriteRenderer CreateSpriteObject(string name, Transform parent, Sprite sprite, Rect virtualRect, int sortingOrder)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = sortingOrder;
            PlaceSpriteInVirtualRect(sr, virtualRect);
            return sr;
        }

        private void PlaceSpriteInVirtualRect(SpriteRenderer sr, Rect virtualRect)
        {
            if (sr == null) return;
            Vector3 center = VirtualToWorld(new Vector2(virtualRect.x + virtualRect.width * 0.5f, virtualRect.y + virtualRect.height * 0.5f), 0f);
            sr.transform.position = center;

            if (sr.sprite != null)
            {
                Vector2 nativeSize = sr.sprite.bounds.size;
                float targetW = virtualRect.width * VirtualToWorldScale;
                float targetH = virtualRect.height * VirtualToWorldScale;
                float sx = nativeSize.x > 0.0001f ? targetW / nativeSize.x : 1f;
                float sy = nativeSize.y > 0.0001f ? targetH / nativeSize.y : 1f;
                sr.transform.localScale = new Vector3(sx, sy, 1f);
            }
        }

        private void BuildSceneRoots()
        {
            Rect full = new Rect(0f, 0f, VirtualWidth, VirtualHeight);

            // 1. Menu Root
            _menuRoot = new GameObject("MenuSceneRoot");
            _menuRoot.transform.SetParent(transform, false);
            _menuBg = CreateSpriteObject("MenuBg", _menuRoot.transform, GetSprite("bg-menu-dither"), full, 0);

            // 2. Briefing Root
            _briefingRoot = new GameObject("BriefingSceneRoot");
            _briefingRoot.transform.SetParent(transform, false);
            SpriteRenderer briefingBg = CreateSpriteObject("BriefingBg", _briefingRoot.transform, GetSprite("bg-office-table"), full, 0);
            briefingBg.color = new Color(0.28f, 0.24f, 0.20f, 1f);

            // 3. Mode A Office Desk Root
            _deskRoot = new GameObject("OfficeDeskRoot");
            _deskRoot.transform.SetParent(transform, false);
            CreateSpriteObject("DeskBg", _deskRoot.transform, GetSprite("bg-office-table"), full, 0);
            _traySr = CreateSpriteObject("PropTray", _deskRoot.transform, GetSprite("prop-tray"), new Rect(384f, 4f, 192f, 54f), 5);
            _stackSr = CreateSpriteObject("PropStack", _deskRoot.transform, GetSprite("prop-stack"), new Rect(22f, 152f, 92f, 120f), 5);
            _timecardSr = CreateSpriteObject("PropTimecard", _deskRoot.transform, GetSprite("prop-timecard"), new Rect(28f, 418f, 80f, 102f), 5);

            for (int i = 0; i < 4; i++)
            {
                string h = BureauHeadings.Ordered[i];
                Rect r = GetStampRackVirtualRect(i);
                _stampRackSr[i] = CreateSpriteObject("StampRack_" + h, _deskRoot.transform, GetSprite("stamp-" + h), r, 8);
            }

            Sprite[] clerkFrames = GetCharFrames("char-clerk");
            _tutorialCharSr = CreateSpriteObject("TutorialGuideChar", _deskRoot.transform, clerkFrames != null ? clerkFrames[0] : null, new Rect(18f, 286f, 112f, 112f), 14);
            _tutorialCharSr.gameObject.SetActive(false);

            // 4. Mode B Hearing Room Root
            _hearingRoot = new GameObject("HearingRoomRoot");
            _hearingRoot.transform.SetParent(transform, false);
            float splitX = 308f; // 32.08% of 960
            Sprite[] officeFrames = GetWeatherFrames("bg-hearing-office");
            _hearingOfficeSr = CreateSpriteObject("HearingOffice", _hearingRoot.transform, officeFrames != null ? officeFrames[0] : null, new Rect(0f, 0f, splitX, VirtualHeight), 1);
            CreateSpriteObject("HearingMat", _hearingRoot.transform, GetSprite("bg-hearing-mat"), new Rect(splitX, 0f, VirtualWidth - splitX, VirtualHeight), 0);

            Sprite[] nakFrames = GetCharFrames("char-nakamura");
            _hearingCharSr = CreateSpriteObject("HearingCharacter", _hearingRoot.transform, nakFrames != null ? nakFrames[0] : null, new Rect(34f, 160f, 240f, 240f), 4);

            _brushPropSr = CreateSpriteObject("PropBrush", _hearingRoot.transform, GetSprite("prop-brush"), new Rect(876f, 174f, 64f, 64f), 6);
            CreateSpriteObject("PropUndo", _hearingRoot.transform, GetSprite("prop-undo"), new Rect(874f, 294f, 68f, 78f), 6);

            // 5. Strokes Root
            _strokesRoot = new GameObject("SumiBrushStrokes");
            _strokesRoot.transform.SetParent(transform, false);
        }

        public static Rect GetStampRackVirtualRect(int index)
        {
            return new Rect(856f, 74f + index * 64f, 64f, 64f);
        }

        public void SetMode(BureauVisualMode mode)
        {
            _mode = mode;
            if (_menuRoot != null) _menuRoot.SetActive(mode == BureauVisualMode.Menu || mode == BureauVisualMode.Ledger);
            if (_briefingRoot != null) _briefingRoot.SetActive(mode == BureauVisualMode.Briefing);
            if (_deskRoot != null) _deskRoot.SetActive(mode == BureauVisualMode.OfficeDesk);
            if (_hearingRoot != null) _hearingRoot.SetActive(mode == BureauVisualMode.HearingRoom);
            if (_strokesRoot != null) _strokesRoot.SetActive(mode == BureauVisualMode.HearingRoom);

            if (mode == BureauVisualMode.Ledger && _menuBg != null)
                _menuBg.color = new Color(0.55f, 0.52f, 0.50f, 1f);
            else if (mode == BureauVisualMode.Menu && _menuBg != null)
                _menuBg.color = Color.white;
        }

        public void SyncDeskProps(int stackCount, bool canTurnIn, bool canClockOut, string heldHeading, bool showTutorialGuide, string tutorialCharId)
        {
            _stackRemaining = stackCount;
            _canTurnIn = canTurnIn;
            _canClockOut = canClockOut;
            _heldHeading = heldHeading ?? "";
            _showTutorialGuide = showTutorialGuide;
            if (!string.IsNullOrEmpty(tutorialCharId)) _tutorialCharId = tutorialCharId;

            if (_stackSr != null) _stackSr.enabled = _stackRemaining > 0;
            for (int i = 0; i < 4; i++)
            {
                if (_stampRackSr[i] != null)
                    _stampRackSr[i].enabled = BureauHeadings.Ordered[i] != _heldHeading;
            }
            if (_tutorialCharSr != null)
                _tutorialCharSr.gameObject.SetActive(_showTutorialGuide);
        }

        public void ConfigureHearing(string charSpriteId, string weather)
        {
            _activeCharId = !string.IsNullOrEmpty(charSpriteId) ? charSpriteId : "char-nakamura";
            _overrideFrame = -1;
            _overrideTimer = 0f;
            _isTalking = false;

            // Choose weather-specific background if available, else dedicated bg-hearing-office
            string desiredWeather = "bg-hearing-office";
            if (_hasRealHearingOfficeBg)
            {
                desiredWeather = "bg-hearing-office";
            }
            else if (weather == "evening" && _weatherFrames.ContainsKey("bg-office-evening"))
                desiredWeather = "bg-office-evening";
            else if (weather == "overcast" && _weatherFrames.ContainsKey("bg-office-overcast"))
                desiredWeather = "bg-office-overcast";
            else if (_weatherFrames.ContainsKey("bg-office-window"))
                desiredWeather = "bg-office-window";

            _activeWeatherKey = desiredWeather;
            ApplyHearingFrames(0, 0);
        }

        public void SetHearingTalking(bool talking)
        {
            _isTalking = talking;
        }

        public void TriggerHearingExpression(string exprName, float duration = 1.6f)
        {
            int frame = 0;
            switch (exprName)
            {
                case "shocked": frame = 4; break;
                case "pleased": frame = 5; break;
                case "talk": frame = 3; break;
                case "blink": frame = 2; break;
                default: frame = 0; break;
            }
            _overrideFrame = frame;
            _overrideTimer = duration;
        }

        public void SetHearingToolHighlight(bool brushActive)
        {
            if (_brushPropSr != null)
                _brushPropSr.color = brushActive ? new Color(1.0f, 0.96f, 0.80f, 1f) : new Color(0.82f, 0.82f, 0.85f, 1f);
        }

        private Sprite[] GetCharFrames(string id)
        {
            if (_charFrames.TryGetValue(id, out Sprite[] frames) && frames != null && frames.Length > 0)
                return frames;
            if (_charFrames.TryGetValue("char-nakamura", out Sprite[] fb)) return fb;
            return null;
        }

        private Sprite[] GetWeatherFrames(string id)
        {
            if (_weatherFrames.TryGetValue(id, out Sprite[] frames) && frames != null && frames.Length > 0)
                return frames;
            if (_weatherFrames.TryGetValue("bg-hearing-office", out Sprite[] fb)) return fb;
            return null;
        }

        private void ApplyHearingFrames(int charFrameIdx, int weatherFrameIdx)
        {
            Sprite[] cFrames = GetCharFrames(_activeCharId);
            if (_hearingCharSr != null && cFrames != null && cFrames.Length > 0)
            {
                _hearingCharSr.sprite = cFrames[Mathf.Clamp(charFrameIdx, 0, cFrames.Length - 1)];
                PlaceSpriteInVirtualRect(_hearingCharSr, new Rect(34f, 160f, 240f, 240f));
            }

            Sprite[] wFrames = GetWeatherFrames(_activeWeatherKey);
            if (_hearingOfficeSr != null && wFrames != null && wFrames.Length > 0)
            {
                _hearingOfficeSr.sprite = wFrames[Mathf.Clamp(weatherFrameIdx, 0, wFrames.Length - 1)];
                PlaceSpriteInVirtualRect(_hearingOfficeSr, new Rect(0f, 0f, 308f, VirtualHeight));
            }
        }

        private void Update()
        {
            UpdateViewport();
            float dt = Time.unscaledDeltaTime;
            _animClock += dt;

            if (_mode == BureauVisualMode.OfficeDesk)
                UpdateDeskAnimations();
            else if (_mode == BureauVisualMode.HearingRoom)
                UpdateHearingAnimations(dt);
        }

        private void UpdateDeskAnimations()
        {
            float pulse = _reducedMotion ? 0f : Mathf.Sin(_animClock * 5f) * 0.5f + 0.5f;

            if (_traySr != null)
            {
                _traySr.color = _canTurnIn
                    ? Color.Lerp(Color.white, new Color(1.0f, 0.92f, 0.72f, 1f), pulse)
                    : Color.white;
            }

            if (_timecardSr != null)
            {
                float bob = (_canClockOut && !_reducedMotion) ? Mathf.Sin(_animClock * 6f) * 3f : 0f;
                PlaceSpriteInVirtualRect(_timecardSr, new Rect(28f, 418f + bob, 80f, 102f));
                _timecardSr.color = _canClockOut
                    ? Color.Lerp(Color.white, new Color(1.0f, 0.92f, 0.65f, 1f), pulse)
                    : Color.white;
            }

            if (_showTutorialGuide && _tutorialCharSr != null)
            {
                Sprite[] frames = GetCharFrames(_tutorialCharId);
                if (frames != null && frames.Length > 0)
                {
                    int idx = _reducedMotion ? 0 : (((int)(_animClock / 0.65f)) % 2);
                    _tutorialCharSr.sprite = frames[Mathf.Clamp(idx, 0, frames.Length - 1)];
                    PlaceSpriteInVirtualRect(_tutorialCharSr, new Rect(18f, 286f, 112f, 112f));
                }
            }
        }

        private void UpdateHearingAnimations(float dt)
        {
            int weatherIdx = _reducedMotion ? 0 : (((int)(_animClock / 0.55f)) % 2);
            int charIdx = 0;

            if (_overrideTimer > 0f)
            {
                _overrideTimer -= dt;
                charIdx = _overrideFrame >= 0 ? _overrideFrame : 0;
            }
            else if (_isTalking && !_reducedMotion)
            {
                charIdx = (((int)(_animClock * 9f)) % 2 == 0) ? 3 : 0;
            }
            else if (!_reducedMotion)
            {
                if (_blinkDuration > 0f)
                {
                    _blinkDuration -= dt;
                    charIdx = 2; // blink
                }
                else
                {
                    _blinkCountdown -= dt;
                    if (_blinkCountdown <= 0f)
                    {
                        _blinkDuration = 0.13f;
                        _blinkCountdown = Random.Range(3.1f, 5.2f);
                    }
                    charIdx = (((int)(_animClock / 0.68f)) % 2); // idle1 <-> idle2
                }
            }

            ApplyHearingFrames(charIdx, weatherIdx);
        }

        public void UpdateViewport()
        {
            float sw = Mathf.Max(1f, Screen.width);
            float sh = Mathf.Max(1f, Screen.height);
            float targetAspect = VirtualWidth / VirtualHeight; // 1.6 (16:10)
            float windowAspect = sw / sh;

            float vw;
            float vh;
            if (windowAspect >= targetAspect)
            {
                vh = sh;
                vw = sh * targetAspect;
            }
            else
            {
                vw = sw;
                vh = sw / targetAspect;
            }

            float vx = Mathf.Floor((sw - vw) * 0.5f);
            float vy = Mathf.Floor((sh - vh) * 0.5f);
            ViewportScreenRect = new Rect(vx, vy, vw, vh);
            ViewportScale = vw / VirtualWidth;

            if (_mainCamera != null)
            {
                // Camera.rect uses bottom-left origin; centered rect is symmetric vertically too.
                _mainCamera.rect = new Rect(vx / sw, (sh - vy - vh) / sh, vw / sw, vh / sh);
            }
        }

        public Vector3 VirtualToWorld(Vector2 virtualPos, float z = 0f)
        {
            float wx = (virtualPos.x / VirtualWidth - 0.5f) * WorldWidth;
            float wy = (0.5f - virtualPos.y / VirtualHeight) * WorldHeight;
            return new Vector3(wx, wy, z);
        }

        public Vector2 ScreenToVirtual(Vector2 guiMousePos)
        {
            float s = ViewportScale > 0.0001f ? ViewportScale : 1f;
            return new Vector2(
                (guiMousePos.x - ViewportScreenRect.x) / s,
                (guiMousePos.y - ViewportScreenRect.y) / s
            );
        }

        // --- Freehand Sumi-Brush LineRenderer API ---

        public BrushStrokeData BeginBrushStroke(Vector2 virtualPoint)
        {
            GameObject go = new GameObject("SumiStroke_" + _strokes.Count);
            go.transform.SetParent(_strokesRoot.transform, false);

            LineRenderer lr = go.AddComponent<LineRenderer>();
            lr.material = _lineMaterial;
            lr.startColor = SumiInk;
            lr.endColor = SumiInk;
            lr.startWidth = 0.24f;
            lr.endWidth = 0.24f;
            lr.numCapVertices = 4;
            lr.numCornerVertices = 3;
            lr.useWorldSpace = true;
            lr.sortingOrder = 45;
            lr.positionCount = 1;
            lr.SetPosition(0, VirtualToWorld(virtualPoint, -0.5f));

            BrushStrokeData stroke = new BrushStrokeData
            {
                hostObject = go,
                lineRenderer = lr
            };
            stroke.virtualPoints.Add(virtualPoint);
            _strokes.Add(stroke);
            return stroke;
        }

        public void AppendBrushPoint(BrushStrokeData stroke, Vector2 virtualPoint)
        {
            if (stroke == null || stroke.lineRenderer == null) return;
            int count = stroke.virtualPoints.Count;
            if (count > 0 && Vector2.Distance(stroke.virtualPoints[count - 1], virtualPoint) < 3f)
                return;

            stroke.virtualPoints.Add(virtualPoint);
            stroke.lineRenderer.positionCount = stroke.virtualPoints.Count;
            stroke.lineRenderer.SetPosition(stroke.virtualPoints.Count - 1, VirtualToWorld(virtualPoint, -0.5f));
        }

        public bool UndoLastStroke()
        {
            if (_strokes.Count == 0) return false;
            int last = _strokes.Count - 1;
            BrushStrokeData stroke = _strokes[last];
            _strokes.RemoveAt(last);
            if (stroke != null && stroke.hostObject != null)
                Destroy(stroke.hostObject);
            return true;
        }

        public void ClearAllStrokes()
        {
            for (int i = 0; i < _strokes.Count; i++)
            {
                if (_strokes[i] != null && _strokes[i].hostObject != null)
                    Destroy(_strokes[i].hostObject);
            }
            _strokes.Clear();
        }

        public float ComputeHorizontalCoverage(Rect passageRect)
        {
            const int bins = 20;
            if (passageRect.width <= 1f || passageRect.height <= 1f || _strokes.Count == 0)
                return 0f;

            bool[] covered = new bool[bins];
            int coveredCount = 0;

            for (int s = 0; s < _strokes.Count; s++)
            {
                List<Vector2> pts = _strokes[s].virtualPoints;
                if (pts.Count == 0) continue;

                for (int i = 0; i < pts.Count; i++)
                {
                    Vector2 a = pts[i];
                    Vector2 b = (i + 1 < pts.Count) ? pts[i + 1] : a;
                    int steps = Mathf.Max(1, Mathf.CeilToInt(Vector2.Distance(a, b) / 4f));
                    for (int k = 0; k <= steps; k++)
                    {
                        Vector2 p = Vector2.Lerp(a, b, (float)k / steps);
                        if (p.x >= passageRect.xMin && p.x <= passageRect.xMax &&
                            p.y >= passageRect.yMin - 4f && p.y <= passageRect.yMax + 4f)
                        {
                            int bin = Mathf.Clamp(Mathf.FloorToInt(((p.x - passageRect.xMin) / passageRect.width) * bins), 0, bins - 1);
                            if (!covered[bin])
                            {
                                covered[bin] = true;
                                coveredCount++;
                            }
                        }
                    }
                }
            }

            return (float)coveredCount / bins;
        }

        public float ComputeStrokeLengthInside(Rect boxRect)
        {
            float total = 0f;
            for (int s = 0; s < _strokes.Count; s++)
            {
                List<Vector2> pts = _strokes[s].virtualPoints;
                for (int i = 1; i < pts.Count; i++)
                {
                    Vector2 a = pts[i - 1];
                    Vector2 b = pts[i];
                    if (boxRect.Contains(a) || boxRect.Contains(b))
                        total += Vector2.Distance(a, b);
                }
            }
            return total;
        }

        // --- Crisp Pixel-Art Procedural Fallbacks (used only if a PNG sprite hasn't been synced yet) ---

        private static Texture2D MakeTex(int w, int h, Color32 fill)
        {
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            Color32[] px = new Color32[w * h];
            for (int i = 0; i < px.Length; i++) px[i] = fill;
            tex.SetPixels32(px);
            tex.Apply();
            return tex;
        }

        private static void FillRectPx(Texture2D tex, int x, int y, int w, int h, Color32 c)
        {
            int x0 = Mathf.Clamp(x, 0, tex.width);
            int y0 = Mathf.Clamp(y, 0, tex.height);
            int x1 = Mathf.Clamp(x + w, 0, tex.width);
            int y1 = Mathf.Clamp(y + h, 0, tex.height);
            for (int py = y0; py < y1; py++)
                for (int px = x0; px < x1; px++)
                    tex.SetPixel(px, py, c);
        }

        private static Texture2D CreateFallbackMenuBg()
        {
            Texture2D t = MakeTex(240, 150, new Color32(28, 39, 48, 255));
            Color32 d1 = new Color32(36, 51, 63, 255);
            Color32 d2 = new Color32(21, 30, 38, 255);
            for (int y = 0; y < t.height; y++)
            {
                for (int x = 0; x < t.width; x++)
                {
                    if ((x + y) % 4 == 0) t.SetPixel(x, y, d1);
                    else if ((x * 3 + y) % 7 == 0) t.SetPixel(x, y, d2);
                }
            }
            t.Apply();
            return t;
        }

        private static Texture2D CreateFallbackOfficeTableBg()
        {
            // Exact Censor's Desk colors: #66352E mahogany + #675F30 olive blotter mat
            Texture2D t = MakeTex(480, 300, new Color32(102, 53, 46, 255));
            Color32 grain = new Color32(84, 42, 36, 255);
            for (int y = 0; y < 300; y += 6)
                FillRectPx(t, 0, y, 480, 1, grain);
            FillRectPx(t, 44, 18, 386, 252, new Color32(23, 28, 34, 255));
            FillRectPx(t, 46, 20, 382, 248, new Color32(103, 95, 48, 255));
            FillRectPx(t, 48, 22, 378, 244, new Color32(94, 87, 44, 255));
            t.Apply();
            return t;
        }

        private static Texture2D CreateFallbackHearingMatBg()
        {
            // Dark slate mat #313A41
            Texture2D t = MakeTex(326, 300, new Color32(49, 58, 65, 255));
            FillRectPx(t, 0, 0, 4, 300, new Color32(23, 28, 34, 255));
            t.Apply();
            return t;
        }

        private static Texture2D CreateFallbackHearingOfficeStrip(string weather)
        {
            Texture2D t = MakeTex(308, 300, new Color32(72, 56, 46, 255));
            Color32 sky = weather == "evening" ? new Color32(58, 44, 62, 255) : new Color32(48, 64, 76, 255);
            for (int f = 0; f < 2; f++)
            {
                int ox = f * 154;
                // Window
                FillRectPx(t, ox + 20, 148, 114, 120, new Color32(23, 28, 34, 255));
                FillRectPx(t, ox + 24, 152, 106, 112, sky);
                // Rain streaks shifted per frame
                for (int r = 0; r < 8; r++)
                    FillRectPx(t, ox + 30 + r * 12, 160 + ((r * 13 + f * 9) % 88), 2, 10, new Color32(160, 185, 200, 255));
                // Wooden counter
                FillRectPx(t, ox, 0, 154, 104, new Color32(92, 56, 38, 255));
                FillRectPx(t, ox, 100, 154, 6, new Color32(128, 84, 56, 255));
            }
            t.Apply();
            return t;
        }

        private static Texture2D CreateFallbackCharacterStrip(string charId)
        {
            Texture2D t = MakeTex(384, 64, new Color32(0, 0, 0, 0));
            Color32 coat = new Color32(44, 58, 76, 255);
            if (charId.Contains("kiyo")) coat = new Color32(62, 54, 82, 255);
            else if (charId.Contains("genji")) coat = new Color32(84, 66, 48, 255);
            else if (charId.Contains("oharu")) coat = new Color32(118, 56, 66, 255);
            else if (charId.Contains("bookseller")) coat = new Color32(56, 78, 62, 255);

            Color32 skin = new Color32(232, 202, 174, 255);
            Color32 hair = new Color32(26, 28, 34, 255);
            for (int f = 0; f < 6; f++)
            {
                int ox = f * 64;
                int dy = (f == 1) ? 1 : 0;
                FillRectPx(t, ox + 16, 4 + dy, 32, 24, coat);
                FillRectPx(t, ox + 22, 28 + dy, 20, 22, skin);
                FillRectPx(t, ox + 20, 46 + dy, 24, 10, hair);
                if (f != 2) // not blinking
                {
                    FillRectPx(t, ox + 26, 38 + dy, 3, 3, hair);
                    FillRectPx(t, ox + 35, 38 + dy, 3, 3, hair);
                }
                if (f == 3) FillRectPx(t, ox + 29, 31 + dy, 6, 4, new Color32(140, 48, 48, 255));
                if (f == 4) FillRectPx(t, ox + 29, 30 + dy, 6, 6, new Color32(160, 42, 42, 255));
                if (f == 5) FillRectPx(t, ox + 28, 32 + dy, 8, 2, new Color32(140, 68, 58, 255));
            }
            t.Apply();
            return t;
        }

        private static Texture2D CreateFallbackTray()
        {
            Texture2D t = MakeTex(128, 36, new Color32(74, 44, 34, 255));
            FillRectPx(t, 4, 4, 120, 28, new Color32(110, 72, 48, 255));
            FillRectPx(t, 8, 8, 112, 20, new Color32(48, 30, 24, 255));
            t.Apply();
            return t;
        }

        private static Texture2D CreateFallbackStack()
        {
            Texture2D t = MakeTex(64, 84, new Color32(0, 0, 0, 0));
            FillRectPx(t, 4, 6, 56, 74, new Color32(23, 28, 34, 255));
            FillRectPx(t, 6, 8, 52, 70, new Color32(214, 198, 174, 255));
            FillRectPx(t, 10, 12, 46, 64, new Color32(229, 222, 201, 255));
            t.Apply();
            return t;
        }

        private static Texture2D CreateFallbackTimecard()
        {
            Texture2D t = MakeTex(56, 72, new Color32(23, 28, 34, 255));
            FillRectPx(t, 3, 3, 50, 66, new Color32(218, 204, 168, 255));
            FillRectPx(t, 8, 52, 40, 10, new Color32(158, 52, 43, 255));
            t.Apply();
            return t;
        }

        private static Texture2D CreateFallbackStamp(Color c)
        {
            Texture2D t = MakeTex(48, 48, new Color32(0, 0, 0, 0));
            FillRectPx(t, 10, 6, 28, 18, new Color32(146, 102, 64, 255));
            FillRectPx(t, 16, 24, 16, 18, new Color32(178, 130, 82, 255));
            FillRectPx(t, 10, 6, 28, 5, (Color32)c);
            t.Apply();
            return t;
        }

        private static Texture2D CreateFallbackInkSeal(Color c)
        {
            Color32 ink = (Color32)c;
            Texture2D t = MakeTex(64, 44, new Color32(0, 0, 0, 0));
            FillRectPx(t, 2, 2, 60, 40, ink);
            FillRectPx(t, 6, 6, 52, 32, new Color32(0, 0, 0, 0));
            FillRectPx(t, 10, 10, 44, 24, new Color32(ink.r, ink.g, ink.b, 85));
            t.Apply();
            return t;
        }

        private static Texture2D CreateFallbackBrush()
        {
            Texture2D t = MakeTex(40, 40, new Color32(0, 0, 0, 0));
            for (int i = 0; i < 28; i++)
                FillRectPx(t, 6 + i, 6 + i, 5, 5, i < 8 ? new Color32(23, 28, 34, 255) : new Color32(168, 126, 78, 255));
            t.Apply();
            return t;
        }

        private static Texture2D CreateFallbackUndo()
        {
            Texture2D t = MakeTex(48, 56, new Color32(23, 28, 34, 255));
            FillRectPx(t, 3, 3, 42, 50, new Color32(226, 214, 190, 255));
            FillRectPx(t, 10, 24, 28, 6, new Color32(158, 52, 43, 255));
            t.Apply();
            return t;
        }
    }
}
