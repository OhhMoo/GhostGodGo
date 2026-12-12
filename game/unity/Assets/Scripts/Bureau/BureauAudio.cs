using System.Collections.Generic;
using UnityEngine;

namespace GhostGodGo.Bureau
{
    public class BureauAudio : MonoBehaviour
    {
        private const string PrefPrefix = "GhostGodGo.BureauDesk.Audio.";

        private AudioSource _musicSource;
        private AudioSource _sfxSource;
        private readonly Dictionary<string, AudioClip> _clips = new Dictionary<string, AudioClip>();

        private bool _muted;
        private float _volume = 0.55f;
        private bool _focused = true;
        private bool _musicStarted;
        private bool _ducked;

        public bool Muted
        {
            get { return _muted; }
            set
            {
                _muted = value;
                PlayerPrefs.SetInt(PrefPrefix + "muted", _muted ? 1 : 0);
                PlayerPrefs.Save();
                ApplyMix();
            }
        }

        public float Volume
        {
            get { return _volume; }
            set
            {
                _volume = Mathf.Clamp01(value);
                PlayerPrefs.SetFloat(PrefPrefix + "volume", _volume);
                PlayerPrefs.Save();
                ApplyMix();
            }
        }

        public void Initialize()
        {
            if (GetComponent<AudioListener>() == null)
                gameObject.AddComponent<AudioListener>();

            _musicSource = gameObject.AddComponent<AudioSource>();
            _musicSource.loop = true;
            _musicSource.playOnAwake = false;
            _musicSource.clip = Resources.Load<AudioClip>("Sound/evening-register");

            _sfxSource = gameObject.AddComponent<AudioSource>();
            _sfxSource.loop = false;
            _sfxSource.playOnAwake = false;

            _muted = PlayerPrefs.GetInt(PrefPrefix + "muted", 0) == 1;
            _volume = Mathf.Clamp01(PlayerPrefs.GetFloat(PrefPrefix + "volume", 0.55f));

            LoadOrSynthesize("stamp", new[] { "Sound/bureau-stamp", "Sound/stamp" }, SynthStamp);
            LoadOrSynthesize("swipe", new[] { "Sound/bureau-paper", "Sound/bureau-swipe", "Sound/page" }, SynthSwipe);
            LoadOrSynthesize("brush", new[] { "Sound/bureau-brush" }, SynthBrush);
            LoadOrSynthesize("punch", new[] { "Sound/bureau-punch", "Sound/die" }, SynthPunch);
            LoadOrSynthesize("bombshell", new[] { "Sound/bureau-bombshell" }, SynthBombshell);
            LoadOrSynthesize("tick", new[] { "Sound/bureau-tick" }, SynthTick);
            LoadOrSynthesize("pickup", new[] { "Sound/bureau-pickup" }, SynthPickup);
            LoadOrSynthesize("hover", new[] { "Sound/bureau-hover" }, SynthHover);

            ApplyMix();
        }

        private void LoadOrSynthesize(string key, string[] resourcePaths, System.Func<AudioClip> synthFallback)
        {
            AudioClip clip = null;
            for (int i = 0; i < resourcePaths.Length; i++)
            {
                clip = Resources.Load<AudioClip>(resourcePaths[i]);
                if (clip != null) break;
            }
            if (clip == null && synthFallback != null)
                clip = synthFallback();

            if (clip != null)
                _clips[key] = clip;
        }

        public void EnsureMusicPlaying()
        {
            if (_musicStarted || _musicSource == null || _musicSource.clip == null) return;
            _musicStarted = true;
            _musicSource.Play();
            ApplyMix();
        }

        public void SetDucked(bool ducked)
        {
            if (_ducked == ducked) return;
            _ducked = ducked;
            ApplyMix();
        }

        public void Play(string key, float pitchJitter = 0.04f, float gain = 1f)
        {
            EnsureMusicPlaying();
            if (_muted || !_focused || _sfxSource == null) return;
            if (_clips.TryGetValue(key, out AudioClip clip) && clip != null)
            {
                _sfxSource.pitch = 1f + Random.Range(-pitchJitter, pitchJitter);
                _sfxSource.PlayOneShot(clip, Mathf.Clamp01(gain));
            }
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            _focused = hasFocus;
            ApplyMix();
        }

        private void ApplyMix()
        {
            if (_musicSource != null)
                _musicSource.volume = _volume * (_ducked ? 0.28f : 0.56f);
            if (_sfxSource != null)
                _sfxSource.volume = _volume;
            AudioListener.pause = !_focused || _muted;
        }

        // --- Procedural Offline Fallbacks (Zero external asset dependency) ---

        private static AudioClip CreateClip(string name, float duration, System.Func<float, float, float> generator)
        {
            const int sampleRate = 22050;
            int length = Mathf.Max(1, Mathf.CeilToInt(duration * sampleRate));
            float[] data = new float[length];
            for (int i = 0; i < length; i++)
            {
                float t = (float)i / sampleRate;
                data[i] = Mathf.Clamp(generator(t, duration), -1f, 1f);
            }
            AudioClip clip = AudioClip.Create(name, length, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip SynthStamp()
        {
            float phase = 0f;
            return CreateClip("proc-stamp", 0.13f, (t, dur) =>
            {
                float freq = Mathf.Lerp(155f, 48f, t / dur);
                phase += freq / 22050f;
                float tri = 4f * Mathf.Abs((phase % 1f) - 0.5f) - 1f;
                float env = t < 0.006f ? (t / 0.006f) : Mathf.Pow(0.001f, (t - 0.006f) / (dur - 0.006f));
                float impact = t < 0.015f ? (Mathf.Sin(t * 1400f) * 0.35f) : 0f;
                return (tri * 0.72f + impact) * env;
            });
        }

        private static AudioClip SynthSwipe()
        {
            System.Random rng = new System.Random(16901);
            float lp = 0f;
            return CreateClip("proc-swipe", 0.16f, (t, dur) =>
            {
                float n = (float)(rng.NextDouble() * 2.0 - 1.0);
                lp = 0.68f * lp + 0.32f * n;
                float env = Mathf.Sin(Mathf.Clamp01(t / dur) * Mathf.PI);
                return lp * env * 0.55f;
            });
        }

        private static AudioClip SynthBrush()
        {
            System.Random rng = new System.Random(16902);
            float lp = 0f;
            return CreateClip("proc-brush", 0.09f, (t, dur) =>
            {
                float n = (float)(rng.NextDouble() * 2.0 - 1.0);
                lp = 0.80f * lp + 0.20f * n;
                float env = Mathf.Sin(Mathf.Clamp01(t / dur) * Mathf.PI);
                return lp * env * 0.36f;
            });
        }

        private static AudioClip SynthPunch()
        {
            float p1 = 0f;
            return CreateClip("proc-punch", 0.18f, (t, dur) =>
            {
                float f = t < 0.06f ? 320f : 190f;
                p1 += f / 22050f;
                float sq = (p1 % 1f) < 0.5f ? 0.55f : -0.55f;
                float env = t < 0.005f ? t / 0.005f : Mathf.Exp(-t * 22f);
                return sq * env * 0.7f;
            });
        }

        private static AudioClip SynthBombshell()
        {
            return CreateClip("proc-bombshell", 0.68f, (t, dur) =>
            {
                float s1 = Mathf.Sin(2f * Mathf.PI * 110f * t);
                float s2 = Mathf.Sin(2f * Mathf.PI * 155.56f * t) * 0.65f;
                float s3 = Mathf.Sin(2f * Mathf.PI * 220f * t) * 0.35f;
                float env = t < 0.015f ? t / 0.015f : Mathf.Pow(0.008f, (t - 0.015f) / (dur - 0.015f));
                return (s1 + s2 + s3) * 0.42f * env;
            });
        }

        private static AudioClip SynthTick()
        {
            return CreateClip("proc-tick", 0.025f, (t, dur) =>
            {
                float s = Mathf.Sin(2f * Mathf.PI * 960f * t);
                float env = Mathf.Exp(-t * 140f);
                return s * env * 0.22f;
            });
        }

        private static AudioClip SynthPickup()
        {
            return CreateClip("proc-pickup", 0.06f, (t, dur) =>
            {
                float f = Mathf.Lerp(260f, 440f, t / dur);
                float s = Mathf.Sin(2f * Mathf.PI * f * t);
                float env = Mathf.Exp(-t * 42f);
                return s * env * 0.34f;
            });
        }

        private static AudioClip SynthHover()
        {
            return CreateClip("proc-hover", 0.035f, (t, dur) =>
            {
                float f = Mathf.Lerp(540f, 680f, t / dur);
                float s = Mathf.Sin(2f * Mathf.PI * f * t);
                float env = Mathf.Exp(-t * 85f);
                return s * env * 0.16f;
            });
        }
    }
}
