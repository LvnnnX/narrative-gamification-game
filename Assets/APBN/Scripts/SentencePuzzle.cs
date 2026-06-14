using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace APBN
{
    /// <summary>
    /// Sentence Builder puzzle: player taps phrase tiles in order to construct
    /// a sentence in Bali. Used for the climactic moments in Ch9b (Agus's
    /// decision to stay), Ch11 (speaking to Nenek), and Ch12 (closing the
    /// father's book). The unit is a phrase, not a letter — because the
    /// vault's target sentences mix Indonesian and Bali register.
    ///
    /// Tile pool may contain MORE tiles than the answer requires (distractor
    /// frasa). Used tiles are hidden, undo restores the last one. Correct
    /// when the placed sequence equals sentenceAnswer; wrong when the player
    /// has placed enough tiles to fill the answer length and the order is
    /// off, at which point the placed tiles snap back so the player can
    /// retry without losing the distractor pool layout.
    /// </summary>
    public static class SentencePuzzle
    {
        public static void Build(ChapterRuntime rt, ChapterJsonData chapter, Transform puzzleArea, Transform itemTray)
        {
            rt.ClearPuzzleArea();
            rt.ClearTray();

            var data = chapter.puzzleData;
            var card = rt.Panel("SentenceCard", puzzleArea, BaliPalette.PuzzleCardBg, new Vector2(0, 0), new Vector2(860, 700));

            bool hasStageB = data.sentenceTilesB != null && data.sentenceTilesB.Length > 0
                          && data.sentenceAnswerB != null && data.sentenceAnswerB.Length > 0;

            // Stage label (only meaningful when there are two stages)
            var stageLabel = rt.Label(card.transform, hasStageB ? "Bagian 1 dari 2" : "", 22,
                new Vector2(0, 320), new Vector2(760, 32));
            stageLabel.color = new Color(0.32f, 0.24f, 0.12f);
            stageLabel.fontStyle = FontStyles.Italic;

            BuildStage(rt, chapter, card, data.sentenceTiles, data.sentenceAnswer,
                       data.sentenceTranslation, data.sentenceHint, isFinalStage: !hasStageB,
                       onStageDone: () =>
                       {
                           if (!hasStageB) return;
                           rt.StartCoroutine(MidpointThenStageB(rt, chapter, card, stageLabel, data));
                       });
        }

        private static System.Collections.IEnumerator MidpointThenStageB(
            ChapterRuntime rt, ChapterJsonData chapter, GameObject card,
            TMP_Text stageLabel, PuzzleData data)
        {
            // Brief pause so the player can read Stage A success
            yield return new WaitForSecondsRealtime(1.4f);

            // Optional breath-line dialog from Ayu/Nenek/Agus (vault Node 11.2 split)
            if (!string.IsNullOrWhiteSpace(data.sentenceMidpointText))
            {
                yield return ShowMidpointOverlay(card.transform,
                    data.sentenceMidpointSpeaker, data.sentenceMidpointText);
            }

            // Clear card and rebuild for Stage B
            for (int i = card.transform.childCount - 1; i >= 0; i--)
            {
                var child = card.transform.GetChild(i).gameObject;
                if (child != null) Object.Destroy(child);
            }
            yield return null; // wait one frame so destroyed children are gone

            stageLabel = rt.Label(card.transform, "Bagian 2 dari 2", 22,
                new Vector2(0, 320), new Vector2(760, 32));
            stageLabel.color = new Color(0.32f, 0.24f, 0.12f);
            stageLabel.fontStyle = FontStyles.Italic;

            BuildStage(rt, chapter, card, data.sentenceTilesB, data.sentenceAnswerB,
                       data.sentenceTranslationB, data.sentenceHintB, isFinalStage: true,
                       onStageDone: null);
        }

        private static System.Collections.IEnumerator ShowMidpointOverlay(
            Transform card, string speaker, string text)
        {
            var overlay = new GameObject("Midpoint", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            overlay.transform.SetParent(card, false);
            var rt = (RectTransform)overlay.transform;
            rt.sizeDelta = new Vector2(820, 660);
            rt.anchoredPosition = Vector2.zero;
            overlay.GetComponent<Image>().color = new Color(0.07f, 0.05f, 0.04f, 0.92f);

            var lbl = new GameObject("MidLabel", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            lbl.transform.SetParent(overlay.transform, false);
            var lblRt = (RectTransform)lbl.transform;
            lblRt.sizeDelta = new Vector2(700, 500);
            lblRt.anchoredPosition = Vector2.zero;
            var tmp = lbl.GetComponent<TextMeshProUGUI>();
            string speakerPrefix = string.IsNullOrWhiteSpace(speaker) ? "" : ("<b>" + speaker + ":</b>\n");
            tmp.text = speakerPrefix + text + "\n\n<size=18><i>(ketuk untuk lanjut)</i></size>";
            tmp.fontSize = 26;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = new Color(1f, 0.95f, 0.85f);
            tmp.enableWordWrapping = true;

            var clickBtn = overlay.AddComponent<Button>();
            bool advanced = false;
            clickBtn.onClick.AddListener(() => { advanced = true; });
            // Auto-advance fallback so we never softlock if click handler is missed
            float t = 0f;
            while (!advanced && t < 8f) { t += Time.unscaledDeltaTime; yield return null; }
            Object.Destroy(overlay);
        }

        private static void BuildStage(
            ChapterRuntime rt, ChapterJsonData chapter, GameObject card,
            string[] tilesPool, string[] answer,
            string translation, string hint,
            bool isFinalStage, System.Action onStageDone)
        {
            // Instruction header
            rt.Label(card.transform, "Susun kalimat sopan:", 28, new Vector2(0, 295), new Vector2(760, 50))
               .color = new Color(0.1f, 0.06f, 0.03f);

            // Hint band — use stage hint when provided, else chapter hint
            string hintText = string.IsNullOrWhiteSpace(hint) ? PuzzleHints.ForChapter(chapter) : hint;
            rt.Label(card.transform, "Hint: " + hintText, 22, new Vector2(0, 250), new Vector2(760, 50))
               .color = new Color(0.32f, 0.24f, 0.12f);

            // Translation reveal area (filled when correct)
            var translationLabel = rt.Label(card.transform, "", 22, new Vector2(0, 205), new Vector2(760, 40));
            translationLabel.color = new Color(0.32f, 0.24f, 0.12f);
            translationLabel.fontStyle = FontStyles.Italic;

            // Built sentence display
            var answerArea = rt.Panel("AnswerArea", card.transform,
                new Color(0.85f, 0.82f, 0.72f), new Vector2(0, 90), new Vector2(760, 160));
            // Background swap: parchment-rail sprite when bundled, otherwise
            // the original solid-color panel stays. Rail's 9-slice keeps
            // the corner scrollwork intact across width.
            ArrangementRailSprite.Apply(answerArea.GetComponent<Image>());

            // Drop-slot row(s): one slot per answer phrase. Slot states track
            // progress — Empty for not-yet-filled, Highlight for the next
            // slot, Disabled for already-filled. Slot widths derived from
            // the canonical answer phrase length so the row visually
            // foreshadows the cadence of the target sentence.
            int answerCount = answer?.Length ?? 0;
            var slotImages = new Image[answerCount];
            var slotLabels = new TMP_Text[answerCount];
            float[] slotWidths = new float[answerCount];
            for (int i = 0; i < answerCount; i++)
            {
                int charLen = Mathf.Max((answer[i] ?? "").Length, 4);
                slotWidths[i] = Mathf.Clamp(charLen * 14f + 28f, 80f, 220f);
            }

            // Two rows so 4-7 long phrases don't overflow the 760-wide panel.
            int slotHalf = Mathf.CeilToInt(answerCount / 2f);
            var slotsRoot = new GameObject("AnswerRows",
                typeof(RectTransform), typeof(VerticalLayoutGroup));
            slotsRoot.transform.SetParent(answerArea.transform, false);
            var slotsRt = (RectTransform)slotsRoot.transform;
            slotsRt.anchorMin = new Vector2(0.5f, 0.5f);
            slotsRt.anchorMax = new Vector2(0.5f, 0.5f);
            slotsRt.sizeDelta = new Vector2(720, 150);
            slotsRt.anchoredPosition = Vector2.zero;
            var slotsV = slotsRoot.GetComponent<VerticalLayoutGroup>();
            slotsV.spacing = 8f;
            slotsV.childAlignment = TextAnchor.MiddleCenter;
            slotsV.childForceExpandWidth = false;
            slotsV.childForceExpandHeight = false;

            var ansRow1 = MakeRow(slotsRoot.transform, "AnsRow1");
            var ansRow2 = MakeRow(slotsRoot.transform, "AnsRow2");

            for (int i = 0; i < answerCount; i++)
            {
                var rowParent = (i < slotHalf) ? ansRow1.transform : ansRow2.transform;
                var slotGo = new GameObject($"AnswerSlot_{i}",
                    typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(LayoutElement));
                slotGo.transform.SetParent(rowParent, false);
                var sRt = (RectTransform)slotGo.transform;
                sRt.sizeDelta = new Vector2(slotWidths[i], 65);
                var sLe = slotGo.GetComponent<LayoutElement>();
                sLe.preferredWidth = slotWidths[i];
                sLe.preferredHeight = 65;
                sLe.flexibleWidth = 0;
                sLe.flexibleHeight = 0;
                var sImg = slotGo.GetComponent<Image>();
                if (!DropSlotSprites.Apply(sImg, DropSlotSprites.State.Empty))
                {
                    sImg.color = new Color(0.95f, 0.92f, 0.84f);
                }
                slotImages[i] = sImg;

                var sLbl = rt.Label(slotGo.transform, "", 18,
                    Vector2.zero, new Vector2(slotWidths[i] - 12, 55));
                sLbl.color = new Color(0.16f, 0.09f, 0.03f);
                sLbl.fontStyle = FontStyles.Bold;
                sLbl.alignment = TextAlignmentOptions.Center;
                sLbl.enableWordWrapping = false;
                sLbl.overflowMode = TextOverflowModes.Ellipsis;
                slotLabels[i] = sLbl;
            }

            // Closure that re-renders slot sprites + labels based on the
            // current placedTiles list. Called after every tile placement,
            // undo, and wrong-answer reset to keep the visual in sync.
            // Defined after placedTiles is created below.

            // Tile area
            var tileArea = rt.Panel("TileArea", card.transform,
                new Color(0.88f, 0.86f, 0.78f), new Vector2(0, -120), new Vector2(760, 230));
            // Same rail backdrop — both rows are arrangement areas, so they
            // visually echo each other.
            ArrangementRailSprite.Apply(tileArea.GetComponent<Image>());

            // Use a vertical layout group for two rows so longer phrases wrap.
            var rowsRoot = new GameObject("Rows", typeof(RectTransform), typeof(VerticalLayoutGroup));
            rowsRoot.transform.SetParent(tileArea.transform, false);
            var rootRt = (RectTransform)rowsRoot.transform;
            rootRt.anchorMin = new Vector2(0.5f, 0.5f);
            rootRt.anchorMax = new Vector2(0.5f, 0.5f);
            rootRt.sizeDelta = new Vector2(720, 200);
            rootRt.anchoredPosition = Vector2.zero;
            var vert = rowsRoot.GetComponent<VerticalLayoutGroup>();
            vert.spacing = 10f;
            vert.childAlignment = TextAnchor.MiddleCenter;
            vert.childForceExpandWidth = false;
            vert.childForceExpandHeight = false;

            var tiles = new List<string>(tilesPool ?? new string[0]);
            for (int i = tiles.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (tiles[i], tiles[j]) = (tiles[j], tiles[i]);
            }

            var placedTiles = new List<string>();
            var tileButtons = new List<GameObject>();
            int half = Mathf.CeilToInt(tiles.Count / 2f);

            // Forward-declare button refs so the tile-click closure below can
            // call RefreshButtons() (which captures them). Actual assignment
            // happens after the tile loop, where the buttons are constructed.
            // Without the forward-declare, C# definite-assignment analysis
            // rejects the closure even though the runtime order is correct.
            Button resetBtn = null;
            Image resetImg = null;
            Button submitBtn = null;
            Image submitImg = null;

            // Slot refresh helper — must be declared after placedTiles. Walks
            // the slot row and re-applies sprite state per index:
            //   placed   -> Disabled sprite + filled label
            //   next up  -> Highlight sprite + empty label
            //   waiting  -> Empty sprite + empty label
            void RefreshSlots()
            {
                for (int i = 0; i < answerCount; i++)
                {
                    if (slotImages[i] == null) continue;
                    if (i < placedTiles.Count)
                    {
                        DropSlotSprites.Apply(slotImages[i], DropSlotSprites.State.Disabled);
                        slotLabels[i].text = placedTiles[i];
                    }
                    else if (i == placedTiles.Count)
                    {
                        DropSlotSprites.Apply(slotImages[i], DropSlotSprites.State.Highlight);
                        slotLabels[i].text = "";
                    }
                    else
                    {
                        DropSlotSprites.Apply(slotImages[i], DropSlotSprites.State.Empty);
                        slotLabels[i].text = "";
                    }
                }
            }
            RefreshSlots();

            var row1 = MakeRow(rowsRoot.transform, "Row1");
            var row2 = MakeRow(rowsRoot.transform, "Row2");

            for (int i = 0; i < tiles.Count; i++)
            {
                string phrase = tiles[i];
                var parent = (i < half) ? row1.transform : row2.transform;
                int charLen = Mathf.Max(phrase.Length, 4);
                float width = Mathf.Clamp(charLen * 16f + 36f, 90f, 320f);

                // Each tile lives inside its own Slot wrapper. The slot is the
                // GameObject the layout group sees; it carries a LayoutElement
                // with explicit preferredWidth/Height so HorizontalLayoutGroup
                // doesn't collapse the row to zero width. The actual button +
                // its shadow get parented to the slot and positioned at zero.
                var slot = new GameObject($"Slot_{i}", typeof(RectTransform), typeof(LayoutElement));
                slot.transform.SetParent(parent, false);
                var slotRt = (RectTransform)slot.transform;
                slotRt.sizeDelta = new Vector2(width, 80);
                var le = slot.GetComponent<LayoutElement>();
                le.preferredWidth = width;
                le.preferredHeight = 80;
                le.flexibleWidth = 0;
                le.flexibleHeight = 0;

                var tile = rt.Button($"Tile_{i}", slot.transform, phrase, Vector2.zero, new Vector2(width, 80));
                var img = tile.GetComponent<Image>();
                // Apply wordchip pixel-art sprite when bundled. Pointer-down
                // briefly swaps to the "dragging" frame so the player gets
                // tactile feedback on every tile press; releases revert to
                // idle. Snapped state isn't used here — placed tiles disappear
                // from the row and re-appear in the answer band as text.
                if (WordChipSprites.Available)
                {
                    var chip = tile.AddComponent<WordChipBehaviour>();
                    chip.SetState(WordChipBehaviour.ChipState.Idle);
                }
                else if (img != null)
                {
                    img.color = BaliPalette.ItemColor(i);
                }
                var lbl = tile.GetComponentInChildren<TMP_Text>();
                if (lbl != null)
                {
                    lbl.fontSize = 22;
                    lbl.fontStyle = FontStyles.Bold;
                    lbl.color = new Color(0.16f, 0.09f, 0.03f);
                }

                // Track the slot (not the inner button) so SetActive toggles
                // the entire layout slot — letting the row reflow when a tile
                // is consumed, and re-show cleanly on undo.
                tileButtons.Add(slot);
                var btn = tile.GetComponent<Button>();
                btn.onClick.AddListener(() =>
                {
                    if (!slot.activeSelf) return;
                    if (placedTiles.Count >= answerCount) return;
                    placedTiles.Add(phrase);
                    slot.SetActive(false);
                    RefreshSlots();
                    RefreshButtons();
                });
            }

            // Reset + Submit pair. Reset clears all placed tiles back to the
            // pool; Submit checks the answer once all slots are filled. Both
            // buttons drive their pixel-art state machine: reset disabled
            // when nothing to clear, submit disabled until answer is complete.
            float buttonY = -290f;
            float buttonSize = SubmitButtonSprites.Available ? 120f : 90f;
            float buttonGap = SubmitButtonSprites.Available ? 80f : 130f;

            var resetBtnGo = rt.Button("ResetButton", card.transform, "Reset",
                new Vector2(-buttonGap, buttonY),
                ResetButtonSprites.Available ? new Vector2(buttonSize, buttonSize) : new Vector2(220, 70));
            resetBtn = resetBtnGo.GetComponent<Button>();
            resetImg = resetBtnGo.GetComponent<Image>();
            if (ResetButtonSprites.Available)
            {
                var l = resetBtnGo.GetComponentInChildren<TMP_Text>();
                if (l != null) l.text = "";
            }

            var submitBtnGo = rt.Button("SubmitButton", card.transform, "Cek",
                new Vector2(buttonGap, buttonY),
                SubmitButtonSprites.Available ? new Vector2(buttonSize, buttonSize) : new Vector2(220, 70));
            submitBtn = submitBtnGo.GetComponent<Button>();
            submitImg = submitBtnGo.GetComponent<Image>();
            if (SubmitButtonSprites.Available)
            {
                var l = submitBtnGo.GetComponentInChildren<TMP_Text>();
                if (l != null) l.text = "";
            }

            void RefreshButtons()
            {
                // Null-guard: tile click can fire before the buttons are
                // constructed during scene init; bail until they're ready.
                if (resetBtn == null || submitBtn == null) return;
                bool hasPlaced = placedTiles.Count > 0;
                bool isComplete = placedTiles.Count >= answerCount;
                if (ResetButtonSprites.Available)
                {
                    ResetButtonSprites.Apply(resetImg,
                        hasPlaced ? ResetButtonSprites.State.Active
                                  : ResetButtonSprites.State.Disabled);
                }
                resetBtn.interactable = hasPlaced;
                if (SubmitButtonSprites.Available)
                {
                    SubmitButtonSprites.Apply(submitImg,
                        isComplete ? SubmitButtonSprites.State.Active
                                   : SubmitButtonSprites.State.Disabled);
                }
                submitBtn.interactable = isComplete;
            }
            RefreshButtons();

            // Pointer-down highlight feedback for submit (when interactable).
            if (SubmitButtonSprites.Available)
            {
                var trig = submitBtnGo.AddComponent<UnityEngine.EventSystems.EventTrigger>();
                var down = new UnityEngine.EventSystems.EventTrigger.Entry { eventID = UnityEngine.EventSystems.EventTriggerType.PointerDown };
                down.callback.AddListener(_ =>
                {
                    if (submitBtn.interactable)
                        SubmitButtonSprites.Apply(submitImg, SubmitButtonSprites.State.Highlighted);
                });
                trig.triggers.Add(down);
                var up = new UnityEngine.EventSystems.EventTrigger.Entry { eventID = UnityEngine.EventSystems.EventTriggerType.PointerUp };
                up.callback.AddListener(_ => RefreshButtons());
                trig.triggers.Add(up);
            }

            resetBtn.onClick.AddListener(() =>
            {
                if (placedTiles.Count == 0) return;
                SfxBus.Instance?.Click();
                placedTiles.Clear();
                RefreshSlots();
                translationLabel.text = "";
                foreach (var s in tileButtons) if (s != null) s.SetActive(true);
                RefreshButtons();
            });

            submitBtn.onClick.AddListener(() =>
            {
                if (placedTiles.Count < answerCount) return;
                if (PlacedMatchesAnswer(placedTiles, answer))
                {
                    SfxBus.Instance?.Correct();
                    if (!string.IsNullOrEmpty(translation))
                        translationLabel.text = "(" + translation + ")";
                    if (isFinalStage)
                    {
                        rt.ShowFeedback("Becik. Kalimatmu lengkap dan sopan.", BaliPalette.FeedbackCorrect);
                        Affinity.AddAyu(1);
                        rt.SetInteractable(card, false);
                        rt.StartCoroutine(rt.CompleteChapterDelayed(1.2f));
                    }
                    else
                    {
                        rt.ShowFeedback("Bagian 1 selesai. Tarik nafas — masih ada Bagian 2.", BaliPalette.FeedbackCorrect);
                        foreach (var s in tileButtons)
                        {
                            if (s == null) continue;
                            var bbtn = s.GetComponentInChildren<Button>();
                            if (bbtn != null) bbtn.interactable = false;
                        }
                        resetBtn.interactable = false;
                        submitBtn.interactable = false;
                        onStageDone?.Invoke();
                    }
                }
                else
                {
                    SfxBus.Instance?.Wrong();
                    rt.ShowFeedback("Belum tepat. Pilih kata yang paling jujur dulu, sisanya akan mengikuti.", BaliPalette.FeedbackWrong);
                    rt.StartCoroutine(ResetAfterWrongWithButtons(tileButtons, placedTiles, RefreshSlots, RefreshButtons));
                }
            });
        }

        private static GameObject MakeRow(Transform parent, string name)
        {
            var row = new GameObject(name, typeof(RectTransform), typeof(HorizontalLayoutGroup));
            row.transform.SetParent(parent, false);
            var rt = (RectTransform)row.transform;
            rt.sizeDelta = new Vector2(720, 90);
            var h = row.GetComponent<HorizontalLayoutGroup>();
            h.spacing = 8f;
            h.childAlignment = TextAnchor.MiddleCenter;
            h.childForceExpandWidth = false;
            h.childForceExpandHeight = false;
            return row;
        }

        private static bool PlacedMatchesAnswer(List<string> placed, string[] answer)
        {
            if (answer == null) return false;
            if (placed.Count != answer.Length) return false;
            for (int i = 0; i < answer.Length; i++)
                if (!StringEqualsLoose(placed[i], answer[i])) return false;
            return true;
        }

        private static bool StringEqualsLoose(string a, string b)
        {
            if (a == null || b == null) return false;
            return a.Trim().Equals(b.Trim(), System.StringComparison.OrdinalIgnoreCase);
        }

        private static System.Collections.IEnumerator ResetAfterWrongWithButtons(
            List<GameObject> tiles, List<string> placed,
            System.Action refreshSlots, System.Action refreshButtons)
        {
            yield return new WaitForSecondsRealtime(1.2f);
            placed.Clear();
            refreshSlots?.Invoke();
            foreach (var t in tiles) if (t != null) t.SetActive(true);
            refreshButtons?.Invoke();
        }
    }
}
