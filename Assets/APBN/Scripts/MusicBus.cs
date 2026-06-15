using System;
using System.Collections;
using UnityEngine;

namespace APBN
{
    /// <summary>
    /// Manages background music, crossfade transitions, and ducking.
    /// Singleton (like SfxBus) — placed in scene once, referenced globally.
    /// Music tracks follow the vault prompt-ai-music-game-apbn.md spec:
    /// T01–T10 background tracks + SFX01/SFX02 stingers.
    /// </summary>
    public class MusicBus : MonoBehaviour
    {
        public static MusicBus Instance { get; private set; }

        [Header("Audio Sources")]
        [SerializeField] private AudioSource sourceA;
        [SerializeField] private AudioSource sourceB;
        private AudioSource _active;
        private AudioSource _inactive;

        [Header("Music Tracks (T01–T10)")]
        [SerializeField] private AudioClip T01_mainTheme;
        [SerializeField] private AudioClip T02_suratTerakhirAyah;
        [SerializeField] private AudioClip T03_desaPagi;
        [SerializeField] private AudioClip T04_paonHangat;
        [SerializeField] private AudioClip T05_natahSore;
        [SerializeField] private AudioClip T06_pasarDesa;
        [SerializeField] private AudioClip T07_kamarAyah;
        [SerializeField] private AudioClip T08_puzzleLoop;
        [SerializeField] private AudioClip T09_rekonsiliasi;
        [SerializeField] private AudioClip T10_epilog;

        [Header("SFX Stingers")]
        [SerializeField] private AudioClip SFX01_success;
        [SerializeField] private AudioClip SFX02_wrong;

        [Header("Settings")]
        [SerializeField] private float defaultFadeDuration = 0.5f;
        [SerializeField] private float puzzleFadeDuration = 0.25f;
        [SerializeField] private float moodFadeDuration = 2.0f;
        [SerializeField] private float musicVolume = 0.8f;
        [SerializeField] private float duckAmountVO = 0.25f;   // -6dB ≈ 0.5 linear, use 0.25 for softer feel
        [SerializeField] private float duckAmountFigureOut = 0.7f; // -3dB ≈ 0.71 linear

        private const string MuteKey = "apbn_music_muted";
        private const string VolumeKey = "apbn_music_volume";

        private bool _muted;
        private float _volume = 1f;
        private string _currentTrackId;
        private Coroutine _crossfadeRoutine;

        public bool Muted => _muted;
        public float Volume => _volume;
        public string CurrentTrackId => _currentTrackId;

        private void Awake()
        {
            if (Instance != null)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            if (sourceA == null) sourceA = gameObject.AddComponent<AudioSource>();
            if (sourceB == null) sourceB = gameObject.AddComponent<AudioSource>();

            sourceA.loop = true;
            sourceB.loop = true;
            sourceA.playOnAwake = false;
            sourceB.playOnAwake = false;

            _active = sourceA;
            _inactive = sourceB;

            _muted = PlayerPrefs.GetInt(MuteKey, 0) == 1;
            _volume = PlayerPrefs.GetFloat(VolumeKey, 1f);
            ApplyVolume();
        }

        // ── public API ──────────────────────────────────────────────

        /// <summary>Play a music track with crossfade. trackId = "T01"–"T10".</summary>
        public void PlayTrack(string trackId, float fadeDuration = -1f)
        {
            if (trackId == _currentTrackId && _active.isPlaying) return;

            AudioClip clip = ResolveClip(trackId);
            if (clip == null)
            {
                Debug.LogWarning($"MusicBus: no clip for track '{trackId}'");
                return;
            }

            if (_crossfadeRoutine != null)
            {
                StopCoroutine(_crossfadeRoutine);
                _crossfadeRoutine = null;
            }

            float duration = fadeDuration >= 0f ? fadeDuration : defaultFadeDuration;
            _crossfadeRoutine = StartCoroutine(CrossfadeTo(clip, trackId, duration));
        }

        /// <summary>Duck music bus by a linear multiplier (e.g. 0.25 = soft for VO, 0.7 = Figure Out).</summary>
        public void SetDuck(float linearMultiplier)
        {
            float target = _muted ? 0f : _volume * linearMultiplier;
            if (_active != null) _active.volume = target;
        }

        /// <summary>Reset duck — return music to full volume.</summary>
        public void ClearDuck()
        {
            float target = _muted ? 0f : _volume;
            if (_active != null) _active.volume = target;
        }

        /// <summary>Fade music out and pause (for conflict silence — Ch9).</summary>
        public void FadeOutAndPause(float fadeDuration = 1.0f)
        {
            if (_crossfadeRoutine != null)
            {
                StopCoroutine(_crossfadeRoutine);
                _crossfadeRoutine = null;
            }
            _crossfadeRoutine = StartCoroutine(FadeToPause(fadeDuration));
        }

        /// <summary>Resume music after pause.</summary>
        public void Resume(float fadeInDuration = 1.0f)
        {
            if (_active != null && _active.clip != null)
            {
                _active.UnPause();
                if (_crossfadeRoutine != null)
                    StopCoroutine(_crossfadeRoutine);
                _crossfadeRoutine = StartCoroutine(FadeActive(0f, GetTargetVolume(), fadeInDuration));
            }
        }

        /// <summary>Play a one-shot SFX stinger (SFX01 success or SFX02 wrong).</summary>
        public void PlayStinger(string sfxId)
        {
            var clip = sfxId == "SFX01" ? SFX01_success :
                       sfxId == "SFX02" ? SFX02_wrong : null;
            if (clip == null) return;
            if (_muted) return;
            // Use the inactive source so it doesn't interrupt the active music
            _inactive.PlayOneShot(clip, _volume);
        }

        /// <summary>Play a subtle music cue on top of current track
        /// (LOVE+ chiptune bell, rindik accent, kendang entry, gong).</summary>
        public void PlayCue(AudioClip cue, float volumeScale = 1f)
        {
            if (cue == null || _muted) return;
            _inactive.PlayOneShot(cue, _volume * volumeScale);
        }

        /// <summary>Pause current music track.</summary>
        public void Pause()
        {
            if (_active != null && _active.isPlaying)
                _active.Pause();
        }

        /// <summary>Resume current music track without fade.</summary>
        public void ResumeImmediate()
        {
            if (_active != null && _active.clip != null)
                _active.UnPause();
        }

        /// <summary>Stop all music.</summary>
        public void Stop()
        {
            if (_crossfadeRoutine != null)
            {
                StopCoroutine(_crossfadeRoutine);
                _crossfadeRoutine = null;
            }
            sourceA.Stop();
            sourceB.Stop();
            _currentTrackId = null;
        }

        public void SetMuted(bool value)
        {
            _muted = value;
            PlayerPrefs.SetInt(MuteKey, value ? 1 : 0);
            PlayerPrefs.Save();
            ApplyVolume();
        }

        public void ToggleMuted() => SetMuted(!_muted);

        public void SetVolume(float value)
        {
            _volume = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(VolumeKey, _volume);
            PlayerPrefs.Save();
            ApplyVolume();
        }

        // ── internal ────────────────────────────────────────────────

        private AudioClip ResolveClip(string trackId)
        {
            switch (trackId)
            {
                case "T01": return T01_mainTheme;
                case "T02": return T02_suratTerakhirAyah;
                case "T03": return T03_desaPagi;
                case "T04": return T04_paonHangat;
                case "T05": return T05_natahSore;
                case "T06": return T06_pasarDesa;
                case "T07": return T07_kamarAyah;
                case "T08": return T08_puzzleLoop;
                case "T09": return T09_rekonsiliasi;
                case "T10": return T10_epilog;
                default: return null;
            }
        }

        private float GetTargetVolume() => _muted ? 0f : _volume * musicVolume;

        private void ApplyVolume()
        {
            float target = GetTargetVolume();
            if (_active != null) _active.volume = target;
            if (_inactive != null) _inactive.volume = 0f;
        }

        private IEnumerator CrossfadeTo(AudioClip newClip, string trackId, float duration)
        {
            var newSource = _inactive;
            newSource.clip = newClip;
            newSource.time = 0f;
            newSource.Play();

            float targetVol = GetTargetVolume();
            float elapsed = 0f;
            float oldStartVol = _active.volume;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = elapsed / duration;
                _active.volume = Mathf.Lerp(oldStartVol, 0f, t);
                newSource.volume = Mathf.Lerp(0f, targetVol, t);
                yield return null;
            }

            _active.volume = 0f;
            _active.Stop();
            newSource.volume = targetVol;

            // Swap active/inactive
            var temp = _active;
            _active = newSource;
            _inactive = temp;

            _currentTrackId = trackId;
            _crossfadeRoutine = null;
        }

        private IEnumerator FadeToPause(float duration)
        {
            float elapsed = 0f;
            float startVol = _active != null ? _active.volume : 0f;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = elapsed / duration;
                if (_active != null)
                    _active.volume = Mathf.Lerp(startVol, 0f, t);
                yield return null;
            }

            if (_active != null)
            {
                _active.volume = 0f;
                _active.Pause();
            }
            _crossfadeRoutine = null;
        }

        private IEnumerator FadeActive(float from, float to, float duration)
        {
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = elapsed / duration;
                if (_active != null)
                    _active.volume = Mathf.Lerp(from, to, t);
                yield return null;
            }
            if (_active != null) _active.volume = to;
            _crossfadeRoutine = null;
        }
    }
}
