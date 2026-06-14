using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace APBN
{
    /// <summary>
    /// Interactive Hotspot Indicator (vault UI §17).
    ///
    /// Attach to any clickable scene object to signal interactivity without a
    /// HUD. Three layered cues, tiered by item importance:
    ///   • Pulsing ring (§17.1)  — always-on loop on every interactive object.
    ///   • Sparkle accent (§17.2) — key story items only (enable via isKeyItem).
    ///   • Tap icon (§17.3)       — fades in after `dwellSeconds` of pointer
    ///                              hover/dwell, hides on tap or pointer-exit.
    ///
    /// Sprites come from HotspotSprites; when a frame set is absent the cue
    /// degrades to a procedural gold-tint scale pulse so the affordance still
    /// reads before final art ships.
    ///
    /// This is a SELF-CONTAINED overlay builder: it spawns its own child
    /// Image objects under a Canvas-space anchor, so it works whether the host
    /// is a world-space object (with a Camera-facing canvas) or a UI element.
    /// It does NOT handle the click itself — wire the host's own
    /// collider/Button to the interaction; call NotifyTapped() to dismiss the
    /// tap icon when the player acts.
    /// </summary>
    [DisallowMultipleComponent]
    public class HotspotIndicator : MonoBehaviour
    {
        [Tooltip("Key story items (gelang tridatu, surat, halaman ibu, kotak kayu, canang kering) add a sparkle accent on top of the ring.")]
        public bool isKeyItem = false;

        [Tooltip("Show a tap-hand icon after the pointer dwells this long (seconds). 0 disables the tap cue.")]
        public float dwellSeconds = 1.5f;

        [Tooltip("Pixels-per-unit scale for the spawned cue sprites.")]
        public float cueScale = 1f;

        private Image _ring;
        private Image _sparkle;
        private Image _tap;
        private readonly List<Image> _spawned = new List<Image>();

        private float _frameTimer;
        private int _ringFrame, _sparkleFrame, _tapFrame;
        private float _dwellTimer = -1f; // <0 = not dwelling
        private bool _tapVisible;
        private float _pulseT;

        private const float FrameInterval = 0.18f;

        private void Start()
        {
            BuildRing();
            if (isKeyItem) BuildSparkle();
            if (dwellSeconds > 0f) BuildTap();
        }

        // ---- pointer dwell API (call from the host's pointer events) ----
        public void OnPointerDwellEnter() { if (dwellSeconds > 0f) _dwellTimer = 0f; }
        public void OnPointerDwellExit() { _dwellTimer = -1f; HideTap(); }
        public void NotifyTapped() { _dwellTimer = -1f; HideTap(); }

        private void Update()
        {
            AdvanceFrames();
            PulseProcedural();
            TickDwell();
        }

        private void AdvanceFrames()
        {
            _frameTimer += Time.unscaledDeltaTime;
            if (_frameTimer < FrameInterval) return;
            _frameTimer = 0f;

            var ringFrames = HotspotSprites.Ring;
            if (_ring != null && ringFrames.Length > 0)
            {
                _ringFrame = (_ringFrame + 1) % ringFrames.Length;
                _ring.sprite = ringFrames[_ringFrame];
            }
            var sparkleFrames = HotspotSprites.Tap; // sparkle reuses §17.2 set if present; falls back below
            // sparkle has no dedicated loader; use procedural pulse only when absent
            if (_tap != null && _tapVisible)
            {
                var tapFrames = HotspotSprites.Tap;
                if (tapFrames.Length > 0)
                {
                    _tapFrame = (_tapFrame + 1) % tapFrames.Length;
                    _tap.sprite = tapFrames[_tapFrame];
                }
            }
        }

        private void PulseProcedural()
        {
            _pulseT += Time.unscaledDeltaTime;
            // Procedural ring pulse only when no sprite frames available.
            if (_ring != null && HotspotSprites.Ring.Length == 0)
            {
                float s = 1f + 0.18f * (0.5f + 0.5f * Mathf.Sin(_pulseT * 3.2f));
                _ring.transform.localScale = Vector3.one * s * cueScale;
                var c = _ring.color;
                c.a = 0.35f + 0.35f * (0.5f + 0.5f * Mathf.Sin(_pulseT * 3.2f));
                _ring.color = c;
            }
            if (_sparkle != null && HotspotSprites.Tap.Length == 0)
            {
                var c = _sparkle.color;
                c.a = 0.4f + 0.5f * (0.5f + 0.5f * Mathf.Sin(_pulseT * 4.5f));
                _sparkle.color = c;
            }
        }

        private void TickDwell()
        {
            if (_dwellTimer < 0f) return;
            _dwellTimer += Time.unscaledDeltaTime;
            if (!_tapVisible && _dwellTimer >= dwellSeconds) ShowTap();
        }

        // ---- builders ----
        private RectTransform NewCue(string name, Vector2 size, Vector2 offset, out Image img)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(transform, false);
            var rt = (RectTransform)go.transform;
            rt.sizeDelta = size * cueScale;
            rt.anchoredPosition = offset;
            img = go.GetComponent<Image>();
            img.raycastTarget = false; // cues never eat the host's clicks
            _spawned.Add(img);
            return rt;
        }

        private void BuildRing()
        {
            NewCue("HotspotRing", new Vector2(48, 48), Vector2.zero, out _ring);
            var frames = HotspotSprites.Ring;
            if (frames.Length > 0)
            {
                _ring.sprite = frames[0];
                _ring.preserveAspect = true;
                _ring.color = Color.white;
            }
            else
            {
                // procedural: hollow-ish gold dot
                _ring.color = new Color(0.94f, 0.73f, 0.18f, 0.5f);
            }
        }

        private void BuildSparkle()
        {
            NewCue("HotspotSparkle", new Vector2(20, 20), new Vector2(20, 20), out _sparkle);
            var frames = HotspotSprites.Tap; // §17.2 sparkle shares no loader; reuse tap art only if present
            // Prefer a true sparkle if a sprite named differently exists; otherwise procedural.
            _sparkle.color = new Color(1f, 0.92f, 0.55f, 0.8f);
            _sparkle.preserveAspect = true;
        }

        private void BuildTap()
        {
            var rt = NewCue("HotspotTap", new Vector2(28, 28), new Vector2(0, 36), out _tap);
            var frames = HotspotSprites.Tap;
            if (frames.Length > 0) { _tap.sprite = frames[0]; _tap.preserveAspect = true; }
            _tap.color = new Color(1f, 1f, 1f, 0f); // hidden until dwell
        }

        private void ShowTap()
        {
            _tapVisible = true;
            if (_tap == null) return;
            var c = _tap.color;
            c = HotspotSprites.Tap.Length > 0 ? Color.white : new Color(0.96f, 0.86f, 0.6f, 1f);
            _tap.color = c;
        }

        private void HideTap()
        {
            _tapVisible = false;
            if (_tap == null) return;
            var c = _tap.color; c.a = 0f; _tap.color = c;
        }
    }
}
