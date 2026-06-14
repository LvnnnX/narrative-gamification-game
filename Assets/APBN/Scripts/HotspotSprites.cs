using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace APBN
{
    /// <summary>
    /// Loads the interactive-hotspot indicator sprites (vault UI §17) and the
    /// gesture-cue overlay (§18.2) from Resources/APBN/UI/.
    ///
    /// Frame sets (4-frame loops unless noted):
    ///   hotspot_ring_f1..4   — §17.1 pulsing ring, always-on loop on any clickable.
    ///   hotspot_tap_f1..4    — §17.3 hand/tap icon, fades in after dwell.
    ///   gesture_cue_f1..4    — §18.2 dotted "look where I point" trail over an NPC.
    ///
    /// All pictorial (no 9-slice), loaded FullRect / centre pivot. Each set
    /// degrades gracefully: if no PNG is present, Frames() returns an empty
    /// array and callers fall back to a procedural tint/scale pulse.
    /// </summary>
    public static class HotspotSprites
    {
        private static bool _attemptedLoad;
        private static Sprite[] _ring;
        private static Sprite[] _tap;
        private static Sprite[] _cue;

        public static Sprite[] Ring       { get { EnsureLoaded(); return _ring; } }
        public static Sprite[] Tap        { get { EnsureLoaded(); return _tap; } }
        public static Sprite[] GestureCue { get { EnsureLoaded(); return _cue; } }

        public static bool RingAvailable { get { EnsureLoaded(); return _ring.Length > 0; } }
        public static bool TapAvailable  { get { EnsureLoaded(); return _tap.Length > 0; } }
        public static bool CueAvailable  { get { EnsureLoaded(); return _cue.Length > 0; } }

        private static void EnsureLoaded()
        {
            if (_attemptedLoad) return;
            _attemptedLoad = true;
            _ring = LoadFrames("APBN/UI/hotspot_ring_f", 4);
            _tap = LoadFrames("APBN/UI/hotspot_tap_f", 4);
            _cue = LoadFrames("APBN/UI/gesture_cue_f", 4);
        }

        private static Sprite[] LoadFrames(string prefix, int count)
        {
            var frames = new List<Sprite>(count);
            for (int i = 1; i <= count; i++)
            {
                var sp = Load($"{prefix}{i}");
                if (sp != null) frames.Add(sp);
            }
            return frames.ToArray();
        }

        private static Sprite Load(string resourcePath)
        {
            var tex = Resources.Load<Texture2D>(resourcePath);
            if (tex == null) return Resources.Load<Sprite>(resourcePath);
            return Sprite.Create(
                tex,
                new Rect(0, 0, tex.width, tex.height),
                new Vector2(0.5f, 0.5f),
                100f,
                0,
                SpriteMeshType.FullRect);
        }
    }
}
