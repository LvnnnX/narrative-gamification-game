// ----------------------------------------------------------------------------
// APBNUIComponents.TranslationPopup.cs
// Modal popup yang muncul pas tombol Figure Out dipencet.
// Sprite-based: pake vocab_popup.png (sama dengan kosakata learned popup +
// chapter-complete panel) sebagai background. Per-row vocab pake
// VocabRowBuilder (vocab_number star + 2x vocab_entry banner).
// ----------------------------------------------------------------------------

using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace APBN.EditorTools
{
    public static partial class APBNUIComponents
    {
        public class TranslationPopupRefs
        {
            public GameObject root;              // dim veil + card (toggle SetActive)
            public TMP_Text titleText;           // inactive shim — sprite paints header
            public TMP_Text bodyText;            // empty-state label (visible only when no translations)
            public RectTransform bodyContent;    // ScrollRect content; populate via VocabRowBuilder.AddRow
            public Button closeButton;
        }

        /// <summary>
        /// Translation modal: dim veil + centered sprite card with vocab list
        /// scroll area. Hidden by default; runtime calls SetActive(true) and
        /// populates `bodyContent` via VocabRowBuilder, OR sets `bodyText`
        /// when no Balinese vocab is in the current dialog line.
        /// </summary>
        public static TranslationPopupRefs BuildTranslationPopup(Transform parent, Vector2 sceneSize)
        {
            // dim veil — also acts as "tap outside to close" hit area
            var root = Panel("TranslationPopup", parent, DimVeil, Vector2.zero, sceneSize);

            // Sprite-based card.
            var cardSize = new Vector2(880, 1100);
            var sprite = Resources.Load<Sprite>("APBN/UI/vocab_popup");
            var card = new GameObject("TranslationCard",
                typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            card.transform.SetParent(root.transform, false);
            var cardRt = (RectTransform)card.transform;
            cardRt.sizeDelta = cardSize;
            cardRt.anchoredPosition = Vector2.zero;
            var cardImg = card.GetComponent<Image>();
            if (sprite != null)
            {
                cardImg.sprite = sprite;
                cardImg.type = Image.Type.Simple;
                cardImg.preserveAspect = false;
                cardImg.color = Color.white;
            }
            else
            {
                cardImg.color = DialogBg;
                OrnateBorder(card.transform, Vector2.zero, cardSize, thickness: 5f);
                Debug.LogWarning("[APBN] vocab_popup.png missing — TranslationCard fell back to procedural frame.");
            }

            // close × button top-right (procedural — sprite has no close baked in).
            var closeSize = new Vector2(72, 72);
            var closePos  = new Vector2(cardSize.x * 0.5f - 60, cardSize.y * 0.5f - 60);
            var closeGo   = Panel("CloseButton", card.transform, AmberGold, closePos, closeSize);
            closeGo.AddComponent<Button>();
            Decor(Panel("Cross1", closeGo.transform, DarkWood, Vector2.zero, new Vector2(40, 6))).transform.localRotation = Quaternion.Euler(0, 0,  45f);
            Decor(Panel("Cross2", closeGo.transform, DarkWood, Vector2.zero, new Vector2(40, 6))).transform.localRotation = Quaternion.Euler(0, 0, -45f);

            // Title shim — sprite paints its own ornamental header. Keep an
            // inactive empty TMP so back-compat callers that touch titleText
            // don't NRE.
            var title = Label(card.transform, "", 44, new Vector2(0, cardSize.y * 0.5f - 80),
                new Vector2(720, 80), new Color(1f, 0.82f, 0.34f));
            title.fontStyle = FontStyles.Bold;
            title.gameObject.SetActive(false);

            // Empty-state label — shown only when there's no Bali vocab in the
            // current dialog line. Hidden by default; runtime activates it.
            var emptySize = new Vector2(720, 120);
            var empty = Label(card.transform, "", 30, new Vector2(0, 0),
                emptySize, InkText, TextAlignmentOptions.Center);
            empty.gameObject.SetActive(false);

            // Vocab list scroll viewport — covers the sprite's content area.
            var viewportSize = new Vector2(800, 800);
            var viewportPos  = new Vector2(0, -40);
            var viewport = Panel("VocabViewport", card.transform,
                new Color(0f, 0f, 0f, 0f), viewportPos, viewportSize);
            viewport.AddComponent<RectMask2D>();

            var contentGo = new GameObject("VocabContent",
                typeof(RectTransform), typeof(VerticalLayoutGroup),
                typeof(ContentSizeFitter));
            contentGo.transform.SetParent(viewport.transform, false);
            var cRt = (RectTransform)contentGo.transform;
            cRt.anchorMin = new Vector2(0.5f, 1f);
            cRt.anchorMax = new Vector2(0.5f, 1f);
            cRt.pivot     = new Vector2(0.5f, 1f);
            cRt.sizeDelta = new Vector2(viewportSize.x, 0);
            cRt.anchoredPosition = Vector2.zero;
            var vlg = contentGo.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 12f;
            vlg.padding = new RectOffset(0, 0, 8, 8);
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = false;
            vlg.childControlHeight = false;
            vlg.childForceExpandWidth = false;
            vlg.childForceExpandHeight = false;
            var fitter = contentGo.GetComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var scroll = card.AddComponent<ScrollRect>();
            scroll.viewport   = (RectTransform)viewport.transform;
            scroll.content    = cRt;
            scroll.horizontal = false;
            scroll.vertical   = true;
            scroll.movementType = ScrollRect.MovementType.Clamped;

            root.transform.SetAsLastSibling();
            root.SetActive(false);

            return new TranslationPopupRefs
            {
                root = root,
                titleText = title,
                bodyText = empty,
                bodyContent = cRt,
                closeButton = closeGo.GetComponent<Button>(),
            };
        }
    }
}
