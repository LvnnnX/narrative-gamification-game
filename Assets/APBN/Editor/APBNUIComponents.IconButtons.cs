// ----------------------------------------------------------------------------
// APBNUIComponents.IconButtons.cs  (Section 2 of vault prompt — accessories)
// Figure-Out button: PNG sprite based.
//   - figure_out_gold.png  → bright/active state (Figure Out tersedia)
//   - figure_out_grey.png  → dimmed/inactive state (no Bali to translate)
//
// Sprite swap is handled by Unity's built-in Button.SpriteSwap transition:
// when ChapterRuntime sets `figureOutButton.interactable = false`, the button
// auto-swaps to `disabledSprite` (grey). No extra wiring needed.
// ----------------------------------------------------------------------------

using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace APBN.EditorTools
{
    public static partial class APBNUIComponents
    {
        public class FigureOutButtonRefs
        {
            public GameObject root;
            public Button button;
            public Image image;
            public Sprite goldSprite;
            public Sprite greySprite;
            public TMP_Text labelText;       // hidden, kept for wiring compat
        }

        /// <summary>
        /// Sprite-based Figure-Out button. Loads
        /// Assets/Resources/APBN/UI/figure_out_gold.png + figure_out_grey.png
        /// and uses SpriteSwap so disabling the button auto-swaps to grey.
        /// </summary>
        public static FigureOutButtonRefs BuildFigureOutButton(Transform parent, Vector2 pos, float size = 80f)
        {
            // Load sprites from Resources (no extension)
            var gold = Resources.Load<Sprite>("APBN/UI/figure_out_gold");
            var grey = Resources.Load<Sprite>("APBN/UI/figure_out_grey");

            // Root + Image (Image is the Button's targetGraphic)
            var root = new GameObject("FigureOutButton",
                typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            root.transform.SetParent(parent, false);
            var rt = (RectTransform)root.transform;
            rt.sizeDelta = new Vector2(size, size);
            rt.anchoredPosition = pos;

            var img = root.GetComponent<Image>();
            img.sprite = gold;
            img.preserveAspect = true;
            // If sprite missing, fallback to a visible placeholder color so we
            // can spot the issue rather than rendering nothing.
            if (gold == null && grey == null)
            {
                img.color = new Color(1f, 0.4f, 0.4f, 0.8f);
                Debug.LogWarning("[APBN] Figure-Out sprites not found at " +
                    "Assets/Resources/APBN/UI/figure_out_gold.png / figure_out_grey.png. " +
                    "Place the PNGs there and reimport.");
            }

            // Button + sprite-swap transition
            var btn = root.AddComponent<Button>();
            btn.targetGraphic = img;
            btn.transition = Selectable.Transition.SpriteSwap;
            var ss = new SpriteState
            {
                highlightedSprite = gold,
                pressedSprite     = gold,
                selectedSprite    = gold,
                disabledSprite    = grey,
            };
            btn.spriteState = ss;
            // Keep colors neutral so they don't tint the sprite.
            var colors = btn.colors;
            colors.normalColor      = Color.white;
            colors.highlightedColor = Color.white;
            colors.pressedColor     = new Color(0.85f, 0.85f, 0.85f);
            colors.selectedColor    = Color.white;
            colors.disabledColor    = Color.white;
            btn.colors = colors;

            // Hidden TMP_Text — keeps existing serialized
            // `figureOutLabel = figureOut.GetComponentInChildren<TMP_Text>()`
            // wiring valid.
            var label = Label(root.transform, "", 1, Vector2.zero, new Vector2(2, 2),
                new Color(0, 0, 0, 0));

            return new FigureOutButtonRefs
            {
                root = root,
                button = btn,
                image = img,
                goldSprite = gold,
                greySprite = grey,
                labelText = label,
            };
        }

        /// <summary>
        /// Toggle the bright-vs-dimmed state. Sets Button.interactable, which
        /// makes the SpriteSwap transition swap to `disabledSprite` (grey).
        /// </summary>
        public static void SetFigureOutActive(FigureOutButtonRefs refs, bool active)
        {
            if (refs == null || refs.root == null) return;
            refs.button.interactable = active;
        }
    }
}
