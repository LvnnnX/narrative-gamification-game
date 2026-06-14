using UnityEngine;
using UnityEngine.UI;

namespace APBN
{
    /// <summary>
    /// Loads and caches the three drop-slot sprite states from
    /// Resources/APBN/UI/dropslot_{empty,highlight,disabled}.png. Used as
    /// the receptacle background for word chips in arrangement puzzles —
    /// each slot in a sentence-builder answer band, each pickable target
    /// in a drag-and-drop layout.
    ///
    /// State semantics in APBN:
    ///   Empty     — slot is waiting (dashed outline). Resting state for
    ///               every slot before any tile is placed.
    ///   Highlight — slot is the NEXT one to be filled (glowing border).
    ///               Helps the player see which position the next tap
    ///               will fill, since taps go in order.
    ///   Disabled  — slot is filled (locked) OR not-yet-reachable. Used
    ///               after a chip is placed, so the dashed border doesn't
    ///               compete with the chip on top of it.
    ///
    /// 9-slice border tuned for the vault PNG (28 px uniform — covers the
    /// rounded corner radius + dash unit). Adjust if frame redrawn.
    /// </summary>
    public static class DropSlotSprites
    {
        private static readonly Vector4 SlotBorder = new Vector4(28f, 28f, 28f, 28f);

        private static Sprite _empty;
        private static Sprite _highlight;
        private static Sprite _disabled;
        private static bool _attemptedLoad;

        public static Sprite Empty     { get { EnsureLoaded(); return _empty; } }
        public static Sprite Highlight { get { EnsureLoaded(); return _highlight; } }
        public static Sprite Disabled  { get { EnsureLoaded(); return _disabled; } }
        public static bool   Available { get { EnsureLoaded(); return _empty != null; } }

        private static void EnsureLoaded()
        {
            if (_attemptedLoad) return;
            _attemptedLoad = true;
            _empty     = LoadSliced("APBN/UI/dropslot_empty");
            _highlight = LoadSliced("APBN/UI/dropslot_highlight");
            _disabled  = LoadSliced("APBN/UI/dropslot_disabled");
        }

        private static Sprite LoadSliced(string resourcePath)
        {
            var tex = Resources.Load<Texture2D>(resourcePath);
            if (tex == null) return Resources.Load<Sprite>(resourcePath);
            return Sprite.Create(
                tex,
                new Rect(0, 0, tex.width, tex.height),
                new Vector2(0.5f, 0.5f),
                100f,
                0,
                SpriteMeshType.FullRect,
                SlotBorder);
        }

        public enum State { Empty, Highlight, Disabled }

        /// <summary>
        /// Apply the requested state sprite to an Image. Falls back silently
        /// when sprites aren't bundled — caller's previous Image config stays
        /// untouched. Returns true when the sprite was applied.
        /// </summary>
        public static bool Apply(Image img, State state)
        {
            if (img == null) return false;
            EnsureLoaded();
            Sprite sp = state switch
            {
                State.Highlight => _highlight,
                State.Disabled  => _disabled,
                _               => _empty,
            };
            if (sp == null) return false;
            img.sprite = sp;
            img.type = Image.Type.Sliced;
            img.color = Color.white;
            img.preserveAspect = false;
            return true;
        }
    }
}
