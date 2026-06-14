// ----------------------------------------------------------------------------
// APBNUIComponents.Overlays.cs  (Sections 6, 9, 10 of vault prompt)
// Pause overlay, kosakata learned popup, inventory panel, puzzle tiles,
// wrong-answer indicator.
// ----------------------------------------------------------------------------

using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace APBN.EditorTools
{
    public static partial class APBNUIComponents
    {
        // ===== Section 10: Pause menu overlay ===============================

        public class PauseOverlayRefs
        {
            public GameObject root;
            public Button resumeButton;
            public Button vocabButton;
            public Button settingsButton;
            public Button menuButton;
            public Button restartButton;
        }

        public static PauseOverlayRefs BuildPauseOverlay(Transform parent, Vector2 sceneSize)
        {
            // dim veil under everything
            var root = Panel("PauseOverlay", parent, DimVeil, Vector2.zero, sceneSize);

            // centered card — sprite-based pause panel frame.
            // Native PNG is 839x1069 (≈4:5 portrait), keep that ratio.
            var cardSize = new Vector2(820, 1100);
            var sprite = Resources.Load<Sprite>("APBN/UI/pause_panel_frame");
            var card = new GameObject("PauseCard",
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
                OrnateBorder(root.transform, Vector2.zero, cardSize, thickness: 5f);
                Decor(Panel("InnerFrame", card.transform, new Color(0.96f, 0.92f, 0.82f, 0.10f),
                    Vector2.zero, cardSize - new Vector2(40, 40)));
                Debug.LogWarning("[APBN] pause_panel_frame.png missing — pause card fell back to procedural frame.");
            }

            // Sprite paints its own ornamental top cartouche; no overlay title or glyphs.

            // stacked menu buttons — pos X -40 (offset toward left), starting Y 300, gap 150 down.
            const float btnX = -40f;
            const float btnY = 300f;
            const float gap  = 150f;
            var resumeRefs    = BuildChoiceButton(card.transform, "Lanjutkan",       new Vector2(btnX, btnY              ), new Vector2(500, 130));
            var vocabRefs     = BuildChoiceButton(card.transform, "Kosakata",        new Vector2(btnX, btnY -  gap       ), new Vector2(500, 130));
            var restartRefs   = BuildChoiceButton(card.transform, "Ulangi Chapter",  new Vector2(btnX, btnY -  gap * 2   ), new Vector2(500, 130));
            var settingsRefs  = BuildChoiceButton(card.transform, "Pengaturan",      new Vector2(btnX, btnY -  gap * 3   ), new Vector2(500, 130));
            var menuRefs      = BuildChoiceButton(card.transform, "Menu Utama",      new Vector2(btnX, btnY -  gap * 4   ), new Vector2(500, 130));

            root.transform.SetAsLastSibling();
            root.SetActive(false);

            return new PauseOverlayRefs
            {
                root = root,
                resumeButton  = resumeRefs.button,
                vocabButton   = vocabRefs.button,
                restartButton = restartRefs.button,
                settingsButton = settingsRefs.button,
                menuButton    = menuRefs.button,
            };
        }

        // ===== Section 10: Kosakata learned popup ============================

        public class KosakataPopupRefs
        {
            public GameObject root;
            public TMP_Text titleText;       // inactive shim — sprite paints header
            public TMP_Text vocabListText;   // inactive shim — superseded by per-row entries
            public Button continueButton;
            public RectTransform vocabContent;   // ScrollRect content; populate via AddVocabEntry
        }

        public static KosakataPopupRefs BuildKosakataLearnedPopup(Transform parent, Vector2 pos)
        {
            var size = new Vector2(880, 720);

            // Sprite-based background — vocab_popup.png from vault.
            var sprite = Resources.Load<Sprite>("APBN/UI/vocab_popup");
            var card = new GameObject("KosakataLearnedPopup",
                typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            card.transform.SetParent(parent, false);
            var rt = (RectTransform)card.transform;
            rt.sizeDelta = size;
            rt.anchoredPosition = pos;

            var img = card.GetComponent<Image>();
            if (sprite != null)
            {
                img.sprite = sprite;
                img.type = Image.Type.Simple;
                img.preserveAspect = false;
                img.color = Color.white;
            }
            else
            {
                img.color = new Color(DialogBg.r, DialogBg.g, DialogBg.b, 0.92f);
                OrnateBorder(card.transform, Vector2.zero, size, thickness: 5f);
                Debug.LogWarning("[APBN] vocab_popup.png not found at " +
                    "Assets/Resources/APBN/UI/vocab_popup.png");
            }

            // Title shim — sprite paints its own header cartouche. Keep an
            // inactive empty TMP so any back-compat code doing
            // titleText.text = "..." doesn't NRE.
            var title = Label(card.transform, "", 42, new Vector2(0, size.y * 0.5f - 70),
                new Vector2(800, 80), new Color(1f, 0.82f, 0.34f));
            title.fontStyle = FontStyles.Bold;
            title.gameObject.SetActive(false);

            // Scrollable vocab area — viewport inset from sprite frame.
            var viewportSize = new Vector2(720, 460);
            var viewportPos  = new Vector2(0, 10);
            var viewport = Panel("VocabViewport", card.transform,
                new Color(0f, 0f, 0f, 0f), viewportPos, viewportSize);
            viewport.AddComponent<RectMask2D>();

            // Content holder — vertical layout, top-anchored, grows down.
            var content = new GameObject("VocabContent",
                typeof(RectTransform), typeof(VerticalLayoutGroup),
                typeof(ContentSizeFitter));
            content.transform.SetParent(viewport.transform, false);
            var cRt = (RectTransform)content.transform;
            cRt.anchorMin = new Vector2(0.5f, 1f);
            cRt.anchorMax = new Vector2(0.5f, 1f);
            cRt.pivot     = new Vector2(0.5f, 1f);
            cRt.sizeDelta = new Vector2(viewportSize.x, 0);
            cRt.anchoredPosition = Vector2.zero;
            var vlg = content.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 16f;
            vlg.padding = new RectOffset(0, 0, 8, 8);
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = false;
            vlg.childControlHeight = false;
            vlg.childForceExpandWidth = false;
            vlg.childForceExpandHeight = false;
            var fitter = content.GetComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var scroll = card.AddComponent<ScrollRect>();
            scroll.viewport = (RectTransform)viewport.transform;
            scroll.content  = cRt;
            scroll.horizontal = false;
            scroll.vertical = true;
            scroll.movementType = ScrollRect.MovementType.Clamped;

            // Back-compat shim for callers that still reach for vocabListText.
            var listShim = Label(card.transform, "", 1, Vector2.zero, new Vector2(1, 1));
            listShim.gameObject.SetActive(false);

            // Continue button at bottom (sprite-based selection button).
            var contRefs = BuildChoiceButton(card.transform, "Lanjut",
                new Vector2(0, -size.y * 0.5f + 90), new Vector2(360, 110));

            card.SetActive(false);
            return new KosakataPopupRefs
            {
                root = card,
                titleText = title,
                vocabListText = listShim,
                continueButton = contRefs.button,
                vocabContent = cRt,
            };
        }

        /// <summary>
        /// Append one vocab row to a vocabContent holder. Thin wrapper over
        /// runtime <see cref="APBN.VocabRowBuilder.AddRow"/> so the in-chapter
        /// popup and the chapter-complete vocab list share one source of truth
        /// for layout (star + Bali banner + Indo banner, horizontal).
        /// </summary>
        public static GameObject AddVocabEntry(Transform vocabContent, string baliWord, string indoTranslation)
        {
            return APBN.VocabRowBuilder.AddRow(vocabContent, baliWord, indoTranslation);
        }

        // ===== Section 9: Inventory background panel =========================

        public static GameObject BuildInventoryPanel(Transform parent, Vector2 pos, out GameObject grid, out Button closeBtn)
        {
            var size = new Vector2(880, 1000);
            var card = Panel("InventoryPanel", parent, DialogBg, pos, size);
            OrnateBorder(card.transform, Vector2.zero, size, thickness: 5f);

            Label(card.transform, "Barang", 44, new Vector2(0, size.y * 0.5f - 70),
                new Vector2(720, 80), new Color(1f, 0.82f, 0.34f)).fontStyle = FontStyles.Bold;

            // close × button top-right
            var closeSize = new Vector2(72, 72);
            var closePos  = new Vector2(size.x * 0.5f - 60, size.y * 0.5f - 60);
            var closeGo   = Panel("CloseButton", card.transform, AmberGold, closePos, closeSize);
            closeGo.AddComponent<Button>();
            // × glyph (two crossed bars)
            Decor(Panel("Cross1", closeGo.transform, DarkWood, new Vector2(0, 0), new Vector2(40, 6))).transform.localRotation = Quaternion.Euler(0, 0,  45f);
            Decor(Panel("Cross2", closeGo.transform, DarkWood, new Vector2(0, 0), new Vector2(40, 6))).transform.localRotation = Quaternion.Euler(0, 0, -45f);
            closeBtn = closeGo.GetComponent<Button>();

            // 3x3 grid of slots (each slot is a carved tile)
            var gridGo = new GameObject("Grid", typeof(RectTransform), typeof(GridLayoutGroup));
            gridGo.transform.SetParent(card.transform, false);
            var gRt = (RectTransform)gridGo.transform;
            gRt.sizeDelta = new Vector2(720, 720);
            gRt.anchoredPosition = new Vector2(0, -40);
            var gl = gridGo.GetComponent<GridLayoutGroup>();
            gl.cellSize = new Vector2(220, 220);
            gl.spacing = new Vector2(20, 20);
            gl.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            gl.constraintCount = 3;
            gl.childAlignment = TextAnchor.UpperCenter;
            grid = gridGo;

            // pre-create 9 empty slot tiles
            for (int i = 0; i < 9; i++)
            {
                var slot = Panel($"Slot{i}", gridGo.transform, ParasGray, Vector2.zero, new Vector2(220, 220));
                Bevel(gridGo.transform, Vector2.zero, new Vector2(220, 220), thickness: 3f);
                slot.GetComponent<Image>().color = new Color(ParasGray.r, ParasGray.g, ParasGray.b, 0.45f);
            }

            return card;
        }

        // ===== Section 6: Puzzle tile + wrong-answer indicator ==============

        /// <summary>
        /// Carved-stone puzzle tile, blank or filled. Used by FillPuzzle /
        /// PairsPuzzle wherever a "drop slot" or "letter cell" is needed.
        /// </summary>
        public static GameObject BuildPuzzleTile(Transform parent, Vector2 pos, Vector2 size, string letter = "", bool filled = false)
        {
            var color = filled ? WarmCream : new Color(ParasGray.r, ParasGray.g, ParasGray.b, 0.7f);
            var tile = Panel(filled ? "TileFilled" : "TileEmpty", parent, color, pos, size);

            // bevel for tactile feel
            Bevel(parent, pos, size, thickness: 3f);

            // border
            var border = filled ? DarkWood : new Color(DarkWood.r, DarkWood.g, DarkWood.b, 0.7f);
            Decor(Panel("BorderT", tile.transform, border, new Vector2(0,  size.y * 0.5f - 1), new Vector2(size.x, 2)));
            Decor(Panel("BorderB", tile.transform, border, new Vector2(0, -size.y * 0.5f + 1), new Vector2(size.x, 2)));
            Decor(Panel("BorderL", tile.transform, border, new Vector2(-size.x * 0.5f + 1, 0), new Vector2(2, size.y)));
            Decor(Panel("BorderR", tile.transform, border, new Vector2( size.x * 0.5f - 1, 0), new Vector2(2, size.y)));

            if (filled && !string.IsNullOrEmpty(letter))
            {
                Label(tile.transform, letter, Mathf.RoundToInt(size.y * 0.55f), Vector2.zero, size - new Vector2(8, 8), InkText)
                    .fontStyle = FontStyles.Bold;
            }
            return tile;
        }

        /// <summary>
        /// Gentle wrong-answer × indicator. Muted red, not harsh.
        /// </summary>
        public static GameObject BuildWrongAnswerIndicator(Transform parent, Vector2 pos, float size = 48f)
        {
            var holder = Panel("WrongAnswerInd", parent, new Color(0f, 0f, 0f, 0f), pos, new Vector2(size, size));
            var muted = new Color(0.78f, 0.32f, 0.28f);
            Decor(Panel("X1", holder.transform, muted, Vector2.zero, new Vector2(size * 0.7f, 5))).transform.localRotation = Quaternion.Euler(0, 0,  45f);
            Decor(Panel("X2", holder.transform, muted, Vector2.zero, new Vector2(size * 0.7f, 5))).transform.localRotation = Quaternion.Euler(0, 0, -45f);
            holder.SetActive(false);
            return holder;
        }
    }
}
