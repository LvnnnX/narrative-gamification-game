// ----------------------------------------------------------------------------
// APBNUIComponents.ChoiceButtons.cs  (Section 4 of vault prompt)
// Sprite-based dialog choice buttons. Uses
// Assets/Resources/APBN/UI/selection_bg.png as the background sprite (the
// pixel-art "selection text" panel from the vault).
// ----------------------------------------------------------------------------

using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace APBN.EditorTools
{
    public static partial class APBNUIComponents
    {
        public class ChoiceButtonRefs
        {
            public GameObject root;
            public Button button;
            public TMP_Text label;
            public GameObject cecekIndicator;     // legacy, kept for compat (not used with sprite bg)
        }

        /// <summary>
        /// Single sprite-based choice button. Background is
        /// Assets/Resources/APBN/UI/selection_bg.png — pixel-art panel.
        /// Falls back to flat-color procedural panel if the sprite is missing.
        /// </summary>
        public static ChoiceButtonRefs BuildChoiceButton(Transform parent, string text, Vector2 pos, Vector2 size)
        {
            var sprite = Resources.Load<Sprite>("APBN/UI/selection_bg");

            // Root: sprite-backed Image + Button. Use Image (not RawImage) so
            // SpriteSwap transitions work and Sliced mode could be enabled
            // later from the inspector if the artwork supports it.
            var go = new GameObject("ChoiceBtn",
                typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.sizeDelta = size;
            rt.anchoredPosition = pos;

            var img = go.GetComponent<Image>();
            if (sprite != null)
            {
                img.sprite = sprite;
                img.type = Image.Type.Simple;     // can swap to Sliced later
                img.preserveAspect = false;
                img.color = Color.white;
            }
            else
            {
                img.color = BtnNeutral;
                Debug.LogWarning("[APBN] selection_bg sprite not found at " +
                    "Assets/Resources/APBN/UI/selection_bg.png");
            }

            var btn = go.AddComponent<Button>();
            btn.targetGraphic = img;
            // Use ColorTint transition with a gentle dim on press so we don't
            // tint the whole sprite when idle.
            var colors = btn.colors;
            colors.normalColor      = Color.white;
            colors.highlightedColor = new Color(1f, 0.96f, 0.84f);   // warm
            colors.pressedColor     = new Color(0.82f, 0.74f, 0.58f);
            colors.selectedColor    = new Color(1f, 0.96f, 0.84f);
            colors.disabledColor    = new Color(0.6f, 0.55f, 0.48f);
            btn.colors = colors;

            // Label centered, with side padding so text doesn't kiss the
            // pixel-art frame trim baked into the sprite.
            var label = Label(go.transform, text, 28, Vector2.zero,
                size - new Vector2(80, 28),
                InkText, TextAlignmentOptions.Center);

            return new ChoiceButtonRefs
            {
                root = go,
                button = btn,
                label = label,
                cecekIndicator = null,
            };
        }

        /// <summary>
        /// Stack 2 choice buttons vertically with spacing per spec.
        /// </summary>
        public static ChoiceButtonRefs[] BuildChoiceStack2(Transform parent, Vector2 anchor, string a, string b)
        {
            var size = new Vector2(880, 140);
            float gap = 24f;
            return new[]
            {
                BuildChoiceButton(parent, a, anchor + new Vector2(0,  (size.y + gap) * 0.5f), size),
                BuildChoiceButton(parent, b, anchor - new Vector2(0,  (size.y + gap) * 0.5f), size),
            };
        }

        /// <summary>
        /// Stack 3 choice buttons vertically with tighter spacing per spec.
        /// </summary>
        public static ChoiceButtonRefs[] BuildChoiceStack3(Transform parent, Vector2 anchor, string a, string b, string c)
        {
            var size = new Vector2(880, 120);
            float gap = 18f;
            return new[]
            {
                BuildChoiceButton(parent, a, anchor + new Vector2(0,  (size.y + gap)),       size),
                BuildChoiceButton(parent, b, anchor,                                          size),
                BuildChoiceButton(parent, c, anchor - new Vector2(0,  (size.y + gap)),       size),
            };
        }

        /// <summary>
        /// Apology button (Ch9). Same sprite background, taller, with a small
        /// canang-flower glyph beside the label.
        /// </summary>
        public static ChoiceButtonRefs BuildApologyButton(Transform parent, string text, Vector2 pos)
        {
            var size = new Vector2(880, 160);

            // soft outer glow rings
            Decor(Panel("GlowOuter", parent, new Color(1f, 0.78f, 0.42f, 0.35f), pos, size + new Vector2(28, 28)));
            Decor(Panel("GlowInner", parent, new Color(1f, 0.86f, 0.52f, 0.55f), pos, size + new Vector2(14, 14)));

            var refs = BuildChoiceButton(parent, text, pos, size);
            refs.root.name = "ApologyChoiceBtn";

            // mini canang flower glyph beside the label
            var iconAnchor = new Vector2(pos.x - size.x * 0.5f + 56, pos.y);
            var pink   = new Color(0.95f, 0.62f, 0.72f);
            var yellow = new Color(1.00f, 0.86f, 0.42f);
            var leaf   = new Color(0.36f, 0.58f, 0.32f);
            Decor(Panel("FlowerN", parent, pink,   iconAnchor + new Vector2( 0,  10), new Vector2(10, 10)));
            Decor(Panel("FlowerS", parent, pink,   iconAnchor + new Vector2( 0, -10), new Vector2(10, 10)));
            Decor(Panel("FlowerE", parent, pink,   iconAnchor + new Vector2( 10,  0), new Vector2(10, 10)));
            Decor(Panel("FlowerW", parent, pink,   iconAnchor + new Vector2(-10,  0), new Vector2(10, 10)));
            Decor(Panel("FlowerC", parent, yellow, iconAnchor,                         new Vector2(8,  8)));
            Decor(Panel("FlowerLeaf", parent, leaf, iconAnchor + new Vector2(0, -22), new Vector2(20, 4)));

            // shift label so it doesn't overlap the icon
            var labelRt = (RectTransform)refs.label.transform;
            labelRt.anchoredPosition = new Vector2(60, 0);

            return refs;
        }
    }
}
