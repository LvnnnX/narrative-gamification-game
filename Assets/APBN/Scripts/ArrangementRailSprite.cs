using UnityEngine;
using UnityEngine.UI;

namespace APBN
{
    /// <summary>
    /// Loads and caches the arrangement-rail background sprite from
    /// Resources/APBN/UI/arrangementrail.png. Used as the visual base
    /// behind any horizontal row where word chips are arranged — built
    /// sentence display, tile pool tray, etc. The rail is a wooden plank
    /// with corner scroll flourishes; 9-slice border protects the scrolls
    /// when the rail is stretched to fit different chip counts.
    ///
    /// Border tuned for the vault PNG (8:1 aspect, scrollwork ~70-80px
    /// per side). If the source art is redrawn, update <see cref="RailBorder"/>.
    /// </summary>
    public static class ArrangementRailSprite
    {
        // Source PNG: corner scroll flourishes occupy ~70-80 px on each
        // side; top/bottom rails ~24 px. Vector4 is (left, bottom, right, top).
        private static readonly Vector4 RailBorder = new Vector4(72f, 24f, 72f, 24f);

        private static Sprite _rail;
        private static bool _attemptedLoad;

        public static Sprite Sprite    { get { EnsureLoaded(); return _rail; } }
        public static bool   Available { get { EnsureLoaded(); return _rail != null; } }

        private static void EnsureLoaded()
        {
            if (_attemptedLoad) return;
            _attemptedLoad = true;

            var tex = Resources.Load<Texture2D>("APBN/UI/arrangementrail");
            if (tex != null)
            {
                _rail = Sprite.Create(
                    tex,
                    new Rect(0, 0, tex.width, tex.height),
                    new Vector2(0.5f, 0.5f),
                    100f,
                    0,
                    SpriteMeshType.FullRect,
                    RailBorder);
                return;
            }
            // Fallback: maybe the user pre-imported as a Sprite asset with
            // border already set up via meta. Use that directly.
            _rail = Resources.Load<Sprite>("APBN/UI/arrangementrail");
        }

        /// <summary>
        /// Apply the rail sprite + 9-slice + neutral tint to an Image.
        /// Falls back silently when sprite isn't available — caller's
        /// previous color/sprite stays untouched. Returns true when the
        /// rail was applied so the caller can adjust padding/text color
        /// to match the parchment background instead of the original
        /// solid-color panel.
        /// </summary>
        public static bool Apply(Image img)
        {
            if (img == null) return false;
            EnsureLoaded();
            if (_rail == null) return false;
            img.sprite = _rail;
            img.type = Image.Type.Sliced;
            img.color = Color.white;
            img.preserveAspect = false;
            return true;
        }
    }
}
