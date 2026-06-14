using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace APBN
{
    /// <summary>
    /// Loads and caches the three wordchip sprite states from
    /// Resources/APBN/UI/wordchip_{idle,dragging,snapped}.png. Builds the
    /// sprites with an explicit 9-slice border so chips can stretch to
    /// variable phrase widths without distorting the wooden corner studs.
    ///
    /// All sprites are created lazily on first access. The 9-slice border
    /// is hardcoded based on the asset's pixel-art frame thickness — if the
    /// frame design changes, update <see cref="ChipBorder"/>.
    /// </summary>
    public static class WordChipSprites
    {
        // Pixel-art wordchip frame: thick wooden border with corner studs.
        // 9-slice border (left, bottom, right, top) keeps the studs intact
        // when the chip is stretched horizontally to fit longer phrases.
        // Tuned visually from the source PNG frame — adjust if redrawn.
        private static readonly Vector4 ChipBorder = new Vector4(28f, 22f, 28f, 22f);

        private static Sprite _idle;
        private static Sprite _dragging;
        private static Sprite _snapped;
        private static bool _attemptedLoad;

        public static Sprite Idle      { get { EnsureLoaded(); return _idle; } }
        public static Sprite Dragging  { get { EnsureLoaded(); return _dragging; } }
        public static Sprite Snapped   { get { EnsureLoaded(); return _snapped; } }
        public static bool   Available { get { EnsureLoaded(); return _idle != null; } }

        private static void EnsureLoaded()
        {
            if (_attemptedLoad) return;
            _attemptedLoad = true;
            _idle     = LoadSliced("APBN/UI/wordchip_idle");
            _dragging = LoadSliced("APBN/UI/wordchip_dragging");
            _snapped  = LoadSliced("APBN/UI/wordchip_snapped");
        }

        /// <summary>
        /// Load a wordchip texture from Resources and rebuild it as a Sprite
        /// with an explicit 9-slice border. We can't rely on the .meta file
        /// having the border set up, so we recreate the sprite at load time.
        /// </summary>
        private static Sprite LoadSliced(string resourcePath)
        {
            var tex = Resources.Load<Texture2D>(resourcePath);
            if (tex == null)
            {
                // Fallback to direct Sprite import in case the user set the
                // texture type to Sprite already in the .meta. Sprite border
                // from that path won't be 9-sliced unless explicitly authored.
                return Resources.Load<Sprite>(resourcePath);
            }
            return Sprite.Create(
                tex,
                new Rect(0, 0, tex.width, tex.height),
                new Vector2(0.5f, 0.5f),
                100f,
                0,
                SpriteMeshType.FullRect,
                ChipBorder);
        }

        /// <summary>
        /// Apply idle wordchip sprite + neutral tint to a target Image.
        /// Use this in puzzle Build() instead of solid BaliPalette colors
        /// when the puzzle visually presents as wordchip tiles.
        /// </summary>
        public static void ApplyIdle(Image img)
        {
            if (img == null) return;
            EnsureLoaded();
            if (_idle != null)
            {
                img.sprite = _idle;
                img.type = Image.Type.Sliced;
                img.color = Color.white;
                img.preserveAspect = false;
            }
        }
    }

    /// <summary>
    /// Attach to any tile/chip that should swap between the three wordchip
    /// states. Idle is the resting visual; dragging swaps in on pointer-down
    /// and reverts on pointer-up (since APBN puzzles are tap-not-drag, this
    /// gives the brief press feedback the player expects). Snapped is the
    /// locked-in state and is set programmatically by the puzzle when the
    /// tile is placed correctly into a bucket / answer slot.
    ///
    /// Falls back gracefully when the sprites aren't bundled — leaves the
    /// existing Image.color in place so puzzles still function.
    /// </summary>
    [RequireComponent(typeof(Image))]
    public class WordChipBehaviour : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        public enum ChipState { Idle, Dragging, Snapped }

        private Image _img;
        private ChipState _state = ChipState.Idle;
        private bool _locked;

        public ChipState State => _state;

        private void Awake()
        {
            _img = GetComponent<Image>();
            if (WordChipSprites.Available)
            {
                _img.sprite = WordChipSprites.Idle;
                _img.type = Image.Type.Sliced;
                _img.color = Color.white;
                _img.preserveAspect = false;
            }
        }

        public void SetState(ChipState newState)
        {
            _state = newState;
            if (!WordChipSprites.Available || _img == null) return;
            switch (newState)
            {
                case ChipState.Idle:     _img.sprite = WordChipSprites.Idle;     break;
                case ChipState.Dragging: _img.sprite = WordChipSprites.Dragging; break;
                case ChipState.Snapped:  _img.sprite = WordChipSprites.Snapped;  break;
            }
        }

        /// <summary>
        /// Lock the chip to its current state — pointer events will no
        /// longer trigger the dragging swap. Used when the chip has been
        /// placed (snapped) and shouldn't visually react to taps anymore.
        /// </summary>
        public void Lock()
        {
            _locked = true;
        }

        public void Unlock()
        {
            _locked = false;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (_locked) return;
            if (_state == ChipState.Snapped) return;
            SetState(ChipState.Dragging);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (_locked) return;
            if (_state == ChipState.Snapped) return;
            // Revert on release — selection-sticky state is set explicitly
            // by the puzzle module via SetState if needed.
            SetState(ChipState.Idle);
        }
    }
}
