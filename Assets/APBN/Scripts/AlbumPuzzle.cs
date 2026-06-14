using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace APBN
{
    /// <summary>
    /// Photo Album / Collage puzzle (vault UI §14). Used in Ch8 "susun album
    /// keluarga ibu dan ayah": the player drags each family photo card from a
    /// tray into the album slot whose caption matches that photo's place in
    /// Nenek's story. Correct drop locks the photo (with a slight scrapbook
    /// tilt); wrong drop shakes the card back to the tray.
    ///
    /// This is genuinely drag-drop (unlike the tap-based CategorizePuzzle) to
    /// match the organic "arrange a scrapbook" feel from the prompt. It reuses
    /// the runtime <see cref="DraggableItem"/> for the cards and a small local
    /// <see cref="AlbumPhotoSlot"/> drop handler for the slots, so completion
    /// is owned by the module (not ChapterRuntime.OnCorrectDrop, which counts
    /// puzzleItems — empty for album chapters).
    ///
    /// Degrades gracefully: when the §14 sprites aren't bundled, slots and
    /// cards fall back to captioned parchment panels so the puzzle still works.
    /// </summary>
    public static class AlbumPuzzle
    {
        // Layout constants — album panel is portrait (724x1028 native ≈ 0.70).
        private const float PanelW = 760f;
        private const float PanelH = 1080f;
        private const float SlotW  = 320f;
        private const float SlotH  = 235f;
        private const float CardW  = 300f;
        private const float CardH  = 247f;

        public static void Build(ChapterRuntime rt, ChapterJsonData chapter, Transform puzzleArea, Transform itemTray)
        {
            rt.ClearPuzzleArea();
            rt.ClearTray();

            var data = chapter.puzzleData;

            // ---- Album panel frame (sprite or procedural fallback) ----------
            var panel = rt.Panel("AlbumPanel", puzzleArea,
                new Color(0.30f, 0.20f, 0.12f, 0.94f), new Vector2(0, 60), new Vector2(PanelW, PanelH));
            var panelImg = panel.GetComponent<Image>();
            panelImg.raycastTarget = false;
            if (!AlbumSprites.ApplySimple(panelImg, AlbumSprites.Panel))
            {
                // procedural fallback border so it reads as a framed spread
                AddBorder(rt, panel.transform, new Vector2(PanelW, PanelH));
            }

            // ---- Prompt + hint ----------------------------------------------
            string prompt = string.IsNullOrWhiteSpace(data.albumPrompt)
                ? "Susun album keluarga sesuai cerita Nenek." : data.albumPrompt;
            rt.Label(panel.transform, prompt, 26, new Vector2(0, PanelH * 0.5f - 60), new Vector2(660, 70))
              .color = new Color(0.96f, 0.92f, 0.82f);
            PuzzleHints.Add(rt, panel.transform, chapter, new Vector2(0, PanelH * 0.5f - 130), new Vector2(660, 44));

            var captions = data.albumSlotCaptions ?? new string[0];
            var slotPhotoIds = data.albumSlotPhotoIds ?? new string[0];
            var trayPhotoIds = data.albumPhotoIds ?? new string[0];
            int slotCount = Mathf.Min(captions.Length, slotPhotoIds.Length);

            // Shared completion state (boxed in a small holder so the slot
            // closures can mutate it).
            var state = new AlbumState
            {
                rt = rt,
                total = slotCount,
                doneText = string.IsNullOrWhiteSpace(data.albumDoneText)
                    ? "Sampun. Album keluargane suba lengkap, Gus."
                    : data.albumDoneText,
            };

            // ---- Slots (2-column grid inside the panel) ---------------------
            // Positioned in the panel's interior below the prompt band.
            float colX = 175f;
            float topY = PanelH * 0.5f - 250f;
            float rowGap = SlotH + 40f;

            for (int i = 0; i < slotCount; i++)
            {
                int tiltIndex = i % 3;             // cycle -3/0/+3 for organic feel
                float x = (i % 2 == 0) ? -colX : colX;
                float y = topY - (i / 2) * rowGap;

                var slotGo = rt.Panel($"AlbumSlot_{i}", panel.transform,
                    new Color(0.96f, 0.92f, 0.82f, 0.35f), new Vector2(x, y), new Vector2(SlotW, SlotH));
                var slotImg = slotGo.GetComponent<Image>();
                if (!AlbumSprites.ApplySimple(slotImg, AlbumSprites.SlotEmpty(tiltIndex)))
                {
                    slotImg.color = new Color(0.96f, 0.92f, 0.82f, 0.35f);
                }
                slotGo.transform.localRotation = Quaternion.Euler(0, 0, AlbumSprites.TiltDegrees(tiltIndex));

                // caption under the slot
                rt.Label(slotGo.transform, captions[i], 20,
                    new Vector2(0, -SlotH * 0.5f + 24), new Vector2(SlotW - 24, 40))
                  .color = new Color(0.20f, 0.12f, 0.06f);

                var slot = slotGo.AddComponent<AlbumPhotoSlot>();
                slot.Init(state, slotPhotoIds[i], tiltIndex);
            }

            // ---- Photo card tray (below the album panel) --------------------
            var tray = rt.Panel("PhotoTray", puzzleArea,
                new Color(0.85f, 0.80f, 0.70f, 0.0f), new Vector2(0, -540), new Vector2(900, 200));

            var trayRow = new GameObject("TrayRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            trayRow.transform.SetParent(tray.transform, false);
            var trayRt = (RectTransform)trayRow.transform;
            trayRt.sizeDelta = new Vector2(900, 200);
            trayRt.anchoredPosition = Vector2.zero;
            var trayLayout = trayRow.GetComponent<HorizontalLayoutGroup>();
            trayLayout.spacing = 24f;
            trayLayout.childAlignment = TextAnchor.MiddleCenter;
            trayLayout.childForceExpandWidth = false;
            trayLayout.childForceExpandHeight = false;

            // Shuffle tray order so cards don't line up with slots top-to-bottom.
            var order = new int[trayPhotoIds.Length];
            for (int i = 0; i < order.Length; i++) order[i] = i;
            for (int i = order.Length - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (order[i], order[j]) = (order[j], order[i]);
            }

            for (int pos = 0; pos < order.Length; pos++)
            {
                int idx = order[pos];
                string photoId = trayPhotoIds[idx];
                BuildPhotoCard(rt, trayRow.transform, photoId, pos * 0.06f);
            }
        }

        private static void BuildPhotoCard(ChapterRuntime rt, Transform parent, string photoId, float spawnDelay)
        {
            var slotGo = new GameObject($"CardHolder_{photoId}", typeof(RectTransform), typeof(LayoutElement));
            slotGo.transform.SetParent(parent, false);
            ((RectTransform)slotGo.transform).sizeDelta = new Vector2(CardW, CardH);
            var le = slotGo.GetComponent<LayoutElement>();
            le.preferredWidth = CardW;
            le.preferredHeight = CardH;
            le.flexibleWidth = 0;
            le.flexibleHeight = 0;

            var card = rt.Panel($"Photo_{photoId}", slotGo.transform,
                new Color(0.96f, 0.93f, 0.86f), Vector2.zero, new Vector2(CardW, CardH));
            var img = card.GetComponent<Image>();
            if (!AlbumSprites.ApplySimple(img, AlbumSprites.Photo(photoId)))
            {
                // procedural fallback: cream card with the photo id as caption
                img.color = new Color(0.96f, 0.93f, 0.86f);
                rt.Label(card.transform, photoId, 22, Vector2.zero, new Vector2(CardW - 24, CardH - 24))
                  .color = new Color(0.20f, 0.12f, 0.06f);
            }

            card.AddComponent<CanvasGroup>();
            var drag = card.AddComponent<DraggableItem>();
            drag.itemId = photoId;

            rt.StartCoroutine(SpawnCard(drag));
        }

        private static IEnumerator SpawnCard(DraggableItem drag)
        {
            yield return drag.SpawnBounce();
        }

        private static void AddBorder(ChapterRuntime rt, Transform parent, Vector2 size)
        {
            var trim = new Color(0.84f, 0.66f, 0.32f, 0.95f);
            Edge(rt, parent, trim, new Vector2(0,  size.y * 0.5f - 3), new Vector2(size.x, 5));
            Edge(rt, parent, trim, new Vector2(0, -size.y * 0.5f + 3), new Vector2(size.x, 5));
            Edge(rt, parent, trim, new Vector2(-size.x * 0.5f + 3, 0), new Vector2(5, size.y));
            Edge(rt, parent, trim, new Vector2( size.x * 0.5f - 3, 0), new Vector2(5, size.y));
        }

        private static void Edge(ChapterRuntime rt, Transform parent, Color c, Vector2 pos, Vector2 size)
        {
            var go = rt.Panel("Edge", parent, c, pos, size);
            go.GetComponent<Image>().raycastTarget = false;
        }

        /// <summary>Shared mutable completion state for the album's slots.</summary>
        public class AlbumState
        {
            public ChapterRuntime rt;
            public int total;
            public int placed;
            public string doneText;
            public bool finished;
        }
    }

    /// <summary>
    /// Drop target for one album slot. Accepts a dragged <see cref="DraggableItem"/>
    /// only when its itemId matches the slot's expected photo id. On a correct
    /// drop the photo locks into the slot (inheriting the slot's scrapbook tilt)
    /// and an optional decorative overlay is tucked into a corner; completion is
    /// tracked through the shared <see cref="AlbumPuzzle.AlbumState"/>.
    /// </summary>
    public class AlbumPhotoSlot : MonoBehaviour, IDropHandler, IPointerEnterHandler, IPointerExitHandler
    {
        private AlbumPuzzle.AlbumState state;
        private string expectedId;
        private int tiltIndex;
        private bool filled;
        private Image img;

        public void Init(AlbumPuzzle.AlbumState state, string expectedId, int tiltIndex)
        {
            this.state = state;
            this.expectedId = expectedId;
            this.tiltIndex = tiltIndex;
            img = GetComponent<Image>();
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (filled) return;
            // subtle highlight tint when a card hovers over an empty (fallback) slot
            if (img != null && img.sprite == null) img.color = new Color(1f, 0.92f, 0.55f, 0.5f);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (filled) return;
            if (img != null && img.sprite == null) img.color = new Color(0.96f, 0.92f, 0.82f, 0.35f);
        }

        public void OnDrop(PointerEventData eventData)
        {
            if (filled || state == null || state.finished) return;
            var item = eventData.pointerDrag != null
                ? eventData.pointerDrag.GetComponent<DraggableItem>() : null;
            if (item == null) return;

            if (item.itemId != expectedId)
            {
                SfxBus.Instance?.Wrong();
                state.rt.ShowFeedback("Alon-alon. Tingalin malih — foto ene nyandang ditaruh dija?",
                    BaliPalette.FeedbackWrong);
                state.rt.StartCoroutine(item.Shake());
                return;
            }

            // Correct: lock the photo into the slot, matching the slot tilt.
            filled = true;
            SfxBus.Instance?.Correct();

            // swap the slot backdrop to its filled variant (sprite mode only)
            if (img != null && img.sprite != null)
            {
                var sp = AlbumSprites.SlotFilled(tiltIndex);
                if (sp != null) img.sprite = sp;
            }

            item.LockTo(transform as RectTransform);
            item.transform.localRotation = Quaternion.Euler(0, 0, AlbumSprites.TiltDegrees(tiltIndex));

            // optional scrapbook decoration tucked into a corner
            var decor = AlbumSprites.RandomDecor();
            if (decor != null)
            {
                var d = new GameObject("Decor", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                d.transform.SetParent(transform, false);
                var drt = (RectTransform)d.transform;
                drt.sizeDelta = new Vector2(70, 50);
                drt.anchoredPosition = new Vector2(110, 80);
                var di = d.GetComponent<Image>();
                di.sprite = decor;
                di.preserveAspect = true;
                di.raycastTarget = false;
            }

            state.placed++;
            if (state.placed >= state.total)
            {
                state.finished = true;
                state.rt.ShowFeedback(state.doneText, BaliPalette.FeedbackCorrect);
                state.rt.StartCoroutine(state.rt.CompleteChapterDelayed(1.0f));
            }
            else
            {
                state.rt.ShowFeedback($"Becik. {state.placed}/{state.total} foto suba kataruh.",
                    BaliPalette.FeedbackCorrect);
            }
        }
    }
}
