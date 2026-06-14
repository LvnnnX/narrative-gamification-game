using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace APBN
{
    /// <summary>
    /// Loads and caches the UI14 Photo Album / Collage sprite set from
    /// Resources/APBN/UI/. Drives the Ch8 "susun album keluarga" drag-drop
    /// puzzle (and the reusable Ch12 cinematic montage).
    ///
    /// Sprite groups:
    ///   - albumpanel             : the scrapbook spread frame (Simple, no slice)
    ///   - photoslot_*            : empty + filled drop-zone backdrops at three
    ///                              organic tilts (-3, 0, +3) for scrapbook feel
    ///   - photocard_*            : the five draggable family photos
    ///   - scrapbook_decorative_* : optional washi-tape / petal overlays
    ///
    /// Photo cards and slots are pictorial (no stretching), so they load as
    /// FullRect sprites with a centre pivot — NOT 9-sliced. The album panel is
    /// likewise Simple. Everything degrades gracefully to procedural fallbacks
    /// when a PNG is missing (see AlbumPuzzle).
    /// </summary>
    public static class AlbumSprites
    {
        private static bool _attemptedLoad;

        private static Sprite _panel;

        // Slot backdrops keyed by tilt index 0=-3, 1=0, 2=+3.
        private static readonly Sprite[] _slotEmpty = new Sprite[3];
        private static readonly Sprite[] _slotFilled = new Sprite[3];

        // Photo cards keyed by content id (couple/baby/wedding/natah/mother).
        private static readonly Dictionary<string, Sprite> _photos = new();

        // Decorative overlays (1..7).
        private static readonly List<Sprite> _decor = new();

        public static Sprite Panel { get { EnsureLoaded(); return _panel; } }
        public static bool Available { get { EnsureLoaded(); return _panel != null; } }
        public static bool HasPhotos { get { EnsureLoaded(); return _photos.Count > 0; } }
        public static int DecorCount { get { EnsureLoaded(); return _decor.Count; } }

        /// <summary>Canonical photo content ids, in narrative display order.</summary>
        public static readonly string[] PhotoIds =
            { "couple", "wedding", "baby", "natah", "mother" };

        private static void EnsureLoaded()
        {
            if (_attemptedLoad) return;
            _attemptedLoad = true;

            _panel = LoadSimple("APBN/UI/albumpanel");

            _slotEmpty[0] = LoadSimple("APBN/UI/photoslot_empty_tiltminus3");
            _slotEmpty[1] = LoadSimple("APBN/UI/photoslot_empty_tilt0");
            _slotEmpty[2] = LoadSimple("APBN/UI/photoslot_empty_tiltplus3");

            _slotFilled[0] = LoadSimple("APBN/UI/photoslot_tiltminus3");
            _slotFilled[1] = LoadSimple("APBN/UI/photoslot_tilt0");
            _slotFilled[2] = LoadSimple("APBN/UI/photoslot_tiltplus3");

            TryAddPhoto("couple",  "APBN/UI/photocard_couple");
            TryAddPhoto("wedding", "APBN/UI/photocard_wedding");
            TryAddPhoto("baby",    "APBN/UI/photocard_baby");
            TryAddPhoto("natah",   "APBN/UI/photocard_natah");
            TryAddPhoto("mother",  "APBN/UI/photocard_mother");

            for (int i = 1; i <= 7; i++)
            {
                var d = LoadSimple($"APBN/UI/scrapbook_decorative_{i}");
                if (d != null) _decor.Add(d);
            }
        }

        private static void TryAddPhoto(string id, string resourcePath)
        {
            var sp = LoadSimple(resourcePath);
            if (sp != null) _photos[id] = sp;
        }

        /// <summary>
        /// Load a pictorial sprite (centre pivot, FullRect, no 9-slice). Falls
        /// back to a direct Resources.Load&lt;Sprite&gt; if the asset was already
        /// imported as a Sprite in its .meta.
        /// </summary>
        private static Sprite LoadSimple(string resourcePath)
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

        /// <summary>Empty slot backdrop for a tilt index (0=-3, 1=0, 2=+3).</summary>
        public static Sprite SlotEmpty(int tiltIndex) =>
            SafeIndex(_slotEmpty, tiltIndex);

        /// <summary>Filled slot backdrop for a tilt index (0=-3, 1=0, 2=+3).</summary>
        public static Sprite SlotFilled(int tiltIndex) =>
            SafeIndex(_slotFilled, tiltIndex);

        private static Sprite SafeIndex(Sprite[] arr, int i)
        {
            EnsureLoaded();
            if (arr == null || arr.Length == 0) return null;
            return arr[Mathf.Clamp(i, 0, arr.Length - 1)];
        }

        /// <summary>Photo card sprite by content id, or null if not bundled.</summary>
        public static Sprite Photo(string id)
        {
            EnsureLoaded();
            if (string.IsNullOrEmpty(id)) return null;
            return _photos.TryGetValue(id, out var sp) ? sp : null;
        }

        /// <summary>Random decorative overlay sprite, or null when none bundled.</summary>
        public static Sprite RandomDecor()
        {
            EnsureLoaded();
            if (_decor.Count == 0) return null;
            return _decor[Random.Range(0, _decor.Count)];
        }

        /// <summary>Tilt angle in degrees for a tilt index (0=-3, 1=0, 2=+3).</summary>
        public static float TiltDegrees(int tiltIndex) => tiltIndex switch
        {
            0 => -3f,
            2 => 3f,
            _ => 0f,
        };

        /// <summary>Apply a pictorial sprite to an Image as Simple/centre, white tint.</summary>
        public static bool ApplySimple(Image img, Sprite sp)
        {
            if (img == null || sp == null) return false;
            img.sprite = sp;
            img.type = Image.Type.Simple;
            img.color = Color.white;
            img.preserveAspect = true;
            return true;
        }
    }
}
