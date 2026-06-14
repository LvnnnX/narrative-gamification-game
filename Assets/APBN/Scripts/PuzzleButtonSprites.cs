using UnityEngine;
using UnityEngine.UI;

namespace APBN
{
    /// <summary>
    /// Loads and caches the three submit-button states from
    /// Resources/APBN/UI/submitbutton_{active,highlighted,disabled}.png.
    /// Used as the visual for confirm/check answer in puzzles.
    ///
    /// State semantics in APBN:
    ///   Active      — answer is complete, ready to submit (idle ready state).
    ///   Highlighted — pointer-down on submit (press feedback), or brief flash
    ///                 when the answer just became complete (calling attention).
    ///   Disabled    — answer not yet ready (e.g. not all slots filled).
    ///                 Button is also non-interactable in this state.
    ///
    /// Square pixel-art medallion (~32x32 native), 8 px 9-slice border preserves
    /// corner ornaments when stretched. Falls back gracefully without sprites.
    /// </summary>
    public static class SubmitButtonSprites
    {
        private static readonly Vector4 Border = new Vector4(8f, 8f, 8f, 8f);

        private static Sprite _active;
        private static Sprite _highlighted;
        private static Sprite _disabled;
        private static bool _attemptedLoad;

        public static Sprite Active      { get { EnsureLoaded(); return _active; } }
        public static Sprite Highlighted { get { EnsureLoaded(); return _highlighted; } }
        public static Sprite Disabled    { get { EnsureLoaded(); return _disabled; } }
        public static bool   Available   { get { EnsureLoaded(); return _active != null; } }

        private static void EnsureLoaded()
        {
            if (_attemptedLoad) return;
            _attemptedLoad = true;
            _active      = LoadSliced("APBN/UI/submitbutton_active");
            _highlighted = LoadSliced("APBN/UI/submitbutton_highlighted");
            _disabled    = LoadSliced("APBN/UI/submitbutton_disabled");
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
                Border);
        }

        public enum State { Disabled, Active, Highlighted }

        /// <summary>
        /// Apply submit-button state to an Image. Caller still owns the
        /// Button.interactable flag — keep that in sync with state to prevent
        /// disabled-but-clickable bugs. Returns true when sprite applied.
        /// </summary>
        public static bool Apply(Image img, State state)
        {
            if (img == null) return false;
            EnsureLoaded();
            Sprite sp = state switch
            {
                State.Highlighted => _highlighted,
                State.Disabled    => _disabled,
                _                 => _active,
            };
            if (sp == null) return false;
            img.sprite = sp;
            img.type = Image.Type.Sliced;
            img.color = Color.white;
            img.preserveAspect = true;
            RuntimeButtonShadow.HideFor(img);
            return true;
        }
    }

    /// <summary>
    /// Loads and caches the two reset-button states from
    /// Resources/APBN/UI/resetbutton_{active,disabled}.png.
    ///
    /// State semantics in APBN:
    ///   Active   — there's something to reset (placed tiles, filled slots, etc).
    ///   Disabled — fresh puzzle state, nothing to undo.
    ///
    /// Round wooden coin (~32x32 native), 11 px 9-slice border — large enough
    /// to keep the bevel ring + corner hatch decorations from distorting if
    /// the button is ever stretched into a stadium. Default usage is fixed
    /// square so 9-slice doesn't actually trigger.
    /// </summary>
    public static class ResetButtonSprites
    {
        private static readonly Vector4 Border = new Vector4(11f, 11f, 11f, 11f);

        private static Sprite _active;
        private static Sprite _disabled;
        private static bool _attemptedLoad;

        public static Sprite Active    { get { EnsureLoaded(); return _active; } }
        public static Sprite Disabled  { get { EnsureLoaded(); return _disabled; } }
        public static bool   Available { get { EnsureLoaded(); return _active != null; } }

        private static void EnsureLoaded()
        {
            if (_attemptedLoad) return;
            _attemptedLoad = true;
            _active   = LoadSliced("APBN/UI/resetbutton_active");
            _disabled = LoadSliced("APBN/UI/resetbutton_disabled");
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
                Border);
        }

        public enum State { Disabled, Active }

        public static bool Apply(Image img, State state)
        {
            if (img == null) return false;
            EnsureLoaded();
            Sprite sp = state == State.Active ? _active : _disabled;
            if (sp == null) return false;
            img.sprite = sp;
            img.type = Image.Type.Sliced;
            img.color = Color.white;
            img.preserveAspect = true;
            RuntimeButtonShadow.HideFor(img);
            return true;
        }
    }

    /// <summary>
    /// Background for multiple-choice / selection answer buttons.
    /// Loads Resources/APBN/UI/selection_bg.png (user asset: "selection text.png").
    /// </summary>
    public static class SelectionButtonSprites
    {
        private static readonly Vector4 Border = new Vector4(12f, 12f, 12f, 12f);
        private static Sprite _bg;
        private static bool _attemptedLoad;

        public static bool Available { get { EnsureLoaded(); return _bg != null; } }

        private static void EnsureLoaded()
        {
            if (_attemptedLoad) return;
            _attemptedLoad = true;
            _bg = LoadSliced("APBN/UI/selection_bg");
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
                Border);
        }

        public static bool Apply(Image img)
        {
            if (img == null) return false;
            EnsureLoaded();
            if (_bg == null) return false;
            img.sprite = _bg;
            img.type = Image.Type.Sliced;
            img.color = Color.white;
            img.preserveAspect = false;
            RuntimeButtonShadow.HideFor(img);
            return true;
        }
    }

    internal static class RuntimeButtonShadow
    {
        public static void HideFor(Image img)
        {
            if (img == null || img.transform == null || img.transform.parent == null) return;
            var shadow = img.transform.parent.Find(img.gameObject.name + "_Shadow");
            if (shadow != null) shadow.gameObject.SetActive(false);
        }
    }
}
