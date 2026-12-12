using System;
using System.Collections.Generic;
using UnityEngine;
using System.Runtime.InteropServices;

namespace GhostGodGo
{
    public partial class BookDesk : MonoBehaviour
    {
        const string Slot = "GhostGodGo.sogoro.unity.v1";
        const string Pref = "GhostGodGo.desk.";
        CaseFile file;
        DeskState desk, bookmark;
        string screen = "Cover", returnTo, plateKey;
        string[] draft = { "", "", "", "" };
        int seats = 2, focus = -1, practice;
        bool reduced, muted, active = true, musicStarted, wide;
        float volume, scale, width, height, contentHeight, stampTime = -5f;
        float rollStart = -5f;
        Vector2 scroll;
        AudioSource music, effects;
        Font face, serif;
        readonly Dictionary<string, Texture2D> pictures = new Dictionary<string, Texture2D>();
        readonly Dictionary<string, AudioClip> sounds = new Dictionary<string, AudioClip>();
        readonly List<Action> keys = new List<Action>();
        readonly List<float> keyY = new List<float>();
        readonly Dictionary<string, GUIStyle> styles = new Dictionary<string, GUIStyle>();
        Action pending;
        static readonly Color Ink = new Color32(25, 46, 55, 255);
        static readonly Color Indigo = new Color32(35, 59, 83, 255);
        static readonly Color Paper = new Color32(238, 234, 216, 255);
        static readonly Color Pale = new Color32(214, 215, 198, 255);
        static readonly Color Line = new Color32(147, 156, 149, 255);
        static readonly Color Red = new Color32(141, 53, 46, 255);
        static readonly Color Gold = new Color32(240, 187, 100, 255);
        static readonly Color[] SeatInk = { Indigo, Red, new Color32(49, 93, 77, 255), new Color32(109, 76, 96, 255) };
        static readonly string[] Marks = { "●", "◆", "▲", "■" };
        Station[] stations;
        int peekedStation;

        void Awake()
        {
            gameObject.name = "BookDesk";
            var camera = gameObject.AddComponent<Camera>();
            camera.orthographic = true;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Ink;
            gameObject.AddComponent<AudioListener>();
            music = gameObject.AddComponent<AudioSource>();
            effects = gameObject.AddComponent<AudioSource>();
            music.loop = true;
            music.clip = Resources.Load<AudioClip>("Sound/evening-register");
            foreach (string sound in new [] { "page", "die", "stamp" })
                sounds[sound] = Resources.Load<AudioClip>("Sound/" + sound);
            face = Resources.Load<Font>("Type/DeskSans");
            serif = Resources.Load<Font>("Type/DeskSerif");
            file = JsonUtility.FromJson<CaseFile>(Resources.Load<TextAsset>("Sogoro").text);
            stations = JsonUtility.FromJson<Foldout>(Resources.Load<TextAsset>("Board").text).tiles;
            foreach (Station station in stations) LoadPlate(station.art);
            LoadPlate("records-clerk");
            LoadPlate("artisans");
            muted = PlayerPrefs.GetInt(Pref + "muted", 0) == 1;
            reduced = PlayerPrefs.GetInt(Pref + "reduced", DefaultReduction()) == 1;
            volume = Mathf.Clamp01(PlayerPrefs.GetFloat(Pref + "volume", .45f));
            try {
                var saved = JsonUtility.FromJson<DeskState>(PlayerPrefs.GetString(Slot, "{}"));
                if (saved != null && saved.Usable(file)) bookmark = saved;
            } catch (ArgumentException) { bookmark = null; }
            Application.targetFrameRate = 60;
            Mix();
        }

        void LoadPlate(string key)
        {
            if (!pictures.ContainsKey(key)) pictures[key] = Resources.Load<Texture2D>("Art/" + key);
        }

#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")] static extern void BookEditName(int seat, string name);
        [DllImport("__Internal")] static extern int BookReducedMotion();
#endif
        int DefaultReduction()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            return BookReducedMotion();
#else
            return 0;
#endif
        }

        [Serializable] public class NameEntry { public int seat; public string name; }
        [UnityEngine.Scripting.Preserve]
        public void SignRosterName(string json)
        {
            NameEntry input = JsonUtility.FromJson<NameEntry>(json);
            if (screen == "Roster" && input != null && input.seat >= 0 && input.seat < seats)
                draft[input.seat] = input.name ?? "";
        }

        void EditName(int index)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            BookEditName(index, draft[index]);
#else
            GUI.FocusControl("name" + index);
#endif
        }

        void Mix()
        {
            music.volume = volume * (screen == "Evidence" || screen == "Reopen" ? .32f : .65f);
            effects.volume = volume;
            AudioListener.pause = !active || muted;
        }
        void OnApplicationFocus(bool hasFocus) { active = hasFocus; if (music != null) Mix(); }
        void StartMusic()
        {
            if (musicStarted) return;
            musicStarted = true;
            if (music.clip != null) music.Play();
        }
        void Cue(string key)
        {
            if (sounds.TryGetValue(key, out AudioClip clip) && clip != null) effects.PlayOneShot(clip);
        }
        void Save()
        {
            bookmark = desk;
            PlayerPrefs.SetString(Slot, JsonUtility.ToJson(desk));
            PlayerPrefs.Save();
        }
        void Go(string target)
        {
            screen = target; focus = -1; keys.Clear(); keyY.Clear();
            scroll = Vector2.zero; contentHeight = height; Mix();
        }
        void Persist(string next)
        {
            desk.phase = next; Save(); Go(next);
        }
        void StartDesk()
        {
            string[] names = new string[seats];
            for (int i = 0; i < seats; ++i)
                names[i] = String.IsNullOrWhiteSpace(draft[i]) ? "Clerk " + (i + 1) : draft[i].Trim();
            desk = new DeskState { names = names };
            StartMusic(); Cue("page"); Persist("Board");
        }
        void Roll()
        {
            if (desk.phase != "Board") return;
            desk.face = UnityEngine.Random.Range(1, 7);
            desk.position = desk.face;
            rollStart = Time.unscaledTime; Cue("die"); Persist("Landed");
        }
        void OpenEvidence(bool review)
        {
            desk.leaf = 0;
            if (review) desk.reopened = true;
            Cue("page"); Persist(review ? "Reopen" : "Evidence");
        }
        void Turn(int delta)
        {
            desk.leaf = Mathf.Clamp(desk.leaf + delta, 0, file.pages.Length - 1);
            Cue("page"); Persist(desk.phase);
        }
        void Sign(int choice)
        {
            if (desk.stamp >= 0) return;
            desk.stamp = choice; stampTime = Time.unscaledTime; Cue("stamp"); Persist("Report");
        }
        void PutAnnotation(int index)
        {
            if (desk.annotation >= 0 || !desk.reopened) return;
            desk.annotation = index; Cue("stamp"); Persist("Supplement");
        }
        void Bind(int index)
        {
            if (desk.supplement >= 0) return;
            desk.supplement = index; Cue("stamp"); Persist("Ledger");
        }
        void OpenSettings()
        {
            returnTo = screen; Go("Settings");
        }
        void Preferences()
        {
            PlayerPrefs.SetInt(Pref + "muted", muted ? 1 : 0);
            PlayerPrefs.SetInt(Pref + "reduced", reduced ? 1 : 0);
            PlayerPrefs.SetFloat(Pref + "volume", volume);
            PlayerPrefs.Save(); Mix();
        }
        void Keyboard()
        {
            Event ev = Event.current;
            if (ev.type != EventType.KeyDown) return;
            if (ev.keyCode == KeyCode.Tab && keys.Count > 0)
            {
                focus = focus < 0 ? (ev.shift ? keys.Count - 1 : 0) : (focus + (ev.shift ? -1 : 1) + keys.Count) % keys.Count;
                float y = keyY[focus];
                if (y < scroll.y + 20 || y > scroll.y + height - 80) scroll.y = Mathf.Max(0, y - 50);
                ev.Use(); return;
            }
            if (ev.keyCode == KeyCode.PageDown || ev.keyCode == KeyCode.PageUp)
            {
                scroll.y = Mathf.Clamp(scroll.y + (ev.keyCode == KeyCode.PageDown ? 1 : -1) * height * .76f, 0, Mathf.Max(0,contentHeight-height));
                ev.Use(); return;
            }
            if ((ev.keyCode == KeyCode.Return || ev.keyCode == KeyCode.KeypadEnter || ev.keyCode == KeyCode.Space)
                && keys.Count > 0 && String.IsNullOrEmpty(GUI.GetNameOfFocusedControl()))
            {
                pending = keys[focus >= 0 && focus < keys.Count ? focus : 0];
                ev.Use();
            }
        }
        GUIStyle Style(int size, Color color, bool heading = false, bool center = false)
        {
            string key = size + "/" + ColorUtility.ToHtmlStringRGBA(color) + "/" + heading + "/" + center;
            if (!styles.TryGetValue(key, out GUIStyle style))
            {
                style = new GUIStyle { font = heading ? serif : face, fontSize = size, wordWrap = true,
                    richText = false, alignment = center ? TextAnchor.MiddleCenter : TextAnchor.MiddleLeft };
                style.normal.textColor = color;
                styles[key] = style;
            }
            return style;
        }
        void Fill(Rect r, Color color)
        {
            Color old = GUI.color; GUI.color = color; GUI.DrawTexture(r, Texture2D.whiteTexture); GUI.color = old;
        }
        void Pic(Rect r, string key, bool fit = true)
        {
            if (pictures.TryGetValue(key, out Texture2D image) && image != null)
                GUI.DrawTexture(r, image, fit ? ScaleMode.ScaleToFit : ScaleMode.ScaleAndCrop);
        }
        void Label(Rect r, string text, int size, Color color, bool title = false, bool center = false)
        {
            GUI.Label(r, text, Style(size, color, title, center));
        }
        void LineOfText(ref float y, float x, float w, string text, int size, Color color, bool title = false)
        {
            float h = Mathf.Max(size + 6, Style(size, color, title).CalcHeight(new GUIContent(text), w) + 4);
            Label(new Rect(x,y,w,h),text,size,color,title);
            y += h + 9;
        }
        void Hit(Rect r, Action action)
        {
            int id = keys.Count;
            keys.Add(action); keyY.Add(r.y);
            if (focus == id)
            {
                Fill(new Rect(r.x,r.y,r.width,3),Gold); Fill(new Rect(r.x,r.yMax-3,r.width,3),Gold);
                Fill(new Rect(r.x,r.y,3,r.height),Gold); Fill(new Rect(r.xMax-3,r.y,3,r.height),Gold);
            }
            if (GUI.Button(r, GUIContent.none, GUIStyle.none)) pending = action;
        }
        void Button(ref float y, float x, float w, string text, Action action, bool primary = false)
        {
            float h = Mathf.Max(43, Style(17,Ink).CalcHeight(new GUIContent(text),w-24)+20);
            Rect r = new Rect(x,y,w,h);
            Fill(r,primary ? Indigo : Pale);
            Fill(new Rect(r.x,r.yMax-1,r.width,1),Line);
            Label(new Rect(x+10,y+3,w-20,h-6),text,17,primary ? Paper : Ink,false,true);
            Hit(r,action); y += h+8;
        }
        void OnGUI()
        {
            if (file == null) return;
            scale = Screen.width < 700 ? Mathf.Clamp(Screen.width / 390f, .72f, 1.25f) : Mathf.Clamp(Screen.width / 1050f, .82f, 1.65f);
            width = Screen.width/scale; height = Screen.height/scale;
            wide = width >= 720;
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale,scale,1));
            Keyboard();
            keys.Clear(); keyY.Clear();
            Pic(new Rect(0,0,width,height),"night-rain",false);
            Fill(new Rect(0,0,width,height),new Color(0.05f,.11f,.16f,.54f));
            float outer = wide ? 32 : 7;
            float cw = width-2*outer-16;
            scroll = GUI.BeginScrollView(new Rect(outer,outer,width-2*outer,height-2*outer),scroll,
                new Rect(0,0,cw,Mathf.Max(contentHeight,height-2*outer-2)),false,false);
            bool cover = screen == "Cover";
            float panelHeight=Mathf.Max(height-2*outer,contentHeight);
            Fill(new Rect(0,0,cw,panelHeight),cover ? Indigo : Paper);
            Fill(new Rect(cw-9,0,3,panelHeight),cover ? Pale : Line);
            float x = wide ? 35 : 16, w = cw - 2*x - 8, y = wide ? 25 : 16;
            switch (screen)
            {
                case "Cover": DrawCover(ref y,x,w,panelHeight); break;
                case "Appointment": case "Practice": case "Roster": case "Replace": DrawOpening(ref y,x,w); break;
                case "Station": DrawStation(ref y,x,w); break;
                case "Board": case "Landed": DrawBoard(ref y,x,w); break;
                case "Evidence": case "Reopen": DrawEvidence(ref y,x,w); break;
                case "Classify": case "Report": case "Review": case "Annotate": case "Supplement": case "Ledger":
                    DrawDesk(ref y,x,w); break;
                case "Plate": DrawPlate(ref y,x,w); break;
                case "Settings": case "Credits": DrawSettings(ref y,x,w); break;
            }
            contentHeight = Mathf.Max(height-2*outer-2,y+24);
            GUI.EndScrollView();
            if (pending != null)
            {
                Action action = pending; pending = null; action();
            }
        }
    }
}
