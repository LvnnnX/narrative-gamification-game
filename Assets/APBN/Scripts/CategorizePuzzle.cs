using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace APBN
{
    /// <summary>
    /// Categorize / Sort puzzle: player taps each word tile, then taps a
    /// bucket to drop it. The tile sticks if correct, snaps back if wrong.
    /// Used in Ch4 paon: 6 kosakata Bali sorted into Isi/Wadah buckets.
    /// Mengajari pemain melihat bahasa sebagai sistem, bukan kata lepas.
    ///
    /// Flow per tile: tap tile (highlights selected) → tap bucket → resolve.
    /// Wrong drop: brief red flash on bucket + tile + Nenek/Ayu correction
    /// dialog. Correct drop: tile docks inside the bucket as a small chip.
    /// Puzzle complete when all tiles placed correctly.
    /// </summary>
    public static class CategorizePuzzle
    {
        public static void Build(ChapterRuntime rt, ChapterJsonData chapter, Transform puzzleArea, Transform itemTray)
        {
            rt.ClearPuzzleArea();
            rt.ClearTray();

            var data = chapter.puzzleData;
            var card = rt.Panel("CategorizeCard", puzzleArea, BaliPalette.PuzzleCardBg, new Vector2(0, 0), new Vector2(860, 760));

            string prompt = string.IsNullOrWhiteSpace(data.categorizePrompt)
                ? "Sortir kata ke kategori yang tepat:" : data.categorizePrompt;
            rt.Label(card.transform, prompt, 26, new Vector2(0, 335), new Vector2(760, 50))
               .color = new Color(0.1f, 0.06f, 0.03f);
            PuzzleHints.Add(rt, card.transform, chapter, new Vector2(0, 290), new Vector2(760, 40));

            var tiles = data.categorizeTiles ?? new string[0];
            var buckets = data.categorizeBuckets ?? new string[0];
            var answer = data.categorizeAnswer ?? new int[0];

            // Buckets row (top) — laid out evenly
            var bucketRoots = new GameObject[buckets.Length];
            var bucketContents = new GameObject[buckets.Length];
            float bucketW = Mathf.Min(360f, 760f / Mathf.Max(buckets.Length, 1) - 20f);
            float bucketH = 220f;
            float startX = -((buckets.Length - 1) * (bucketW + 20f)) / 2f;

            int placedCount = 0;
            int totalToPlace = answer.Length;
            int selectedTileIdx = -1;
            var tileButtons = new List<GameObject>();
            var placed = new bool[tiles.Length];

            for (int b = 0; b < buckets.Length; b++)
            {
                int bIdx = b;
                var bucket = rt.Panel($"Bucket_{b}", card.transform,
                    new Color(0.92f, 0.88f, 0.78f),
                    new Vector2(startX + b * (bucketW + 20f), 130),
                    new Vector2(bucketW, bucketH));
                bucketRoots[b] = bucket;

                rt.Label(bucket.transform, buckets[b], 22,
                    new Vector2(0, bucketH / 2 - 22), new Vector2(bucketW - 16, 32))
                  .color = new Color(0.18f, 0.12f, 0.06f);

                // Inner content area for placed chips (vertical stack)
                var content = new GameObject($"Bucket_{b}_Content",
                    typeof(RectTransform), typeof(VerticalLayoutGroup));
                content.transform.SetParent(bucket.transform, false);
                var contentRt = (RectTransform)content.transform;
                contentRt.anchorMin = new Vector2(0.5f, 0.5f);
                contentRt.anchorMax = new Vector2(0.5f, 0.5f);
                contentRt.sizeDelta = new Vector2(bucketW - 16, bucketH - 60);
                contentRt.anchoredPosition = new Vector2(0, -16);
                var v = content.GetComponent<VerticalLayoutGroup>();
                v.spacing = 6f;
                v.childAlignment = TextAnchor.UpperCenter;
                v.childForceExpandWidth = false;
                v.childForceExpandHeight = false;
                bucketContents[b] = content;

                var bucketBtn = bucket.AddComponent<Button>();
                bucketBtn.onClick.AddListener(() =>
                {
                    if (selectedTileIdx < 0) return;
                    int tIdx = selectedTileIdx;
                    if (placed[tIdx]) return;

                    bool correct = (tIdx < answer.Length) && (answer[tIdx] == bIdx);
                    var tile = tileButtons[tIdx];

                    if (correct)
                    {
                        placed[tIdx] = true;
                        placedCount++;
                        SfxBus.Instance?.Correct();
                        tile.SetActive(false);

                        // Drop a chip into the bucket content
                        AddChip(bucketContents[bIdx].transform, tiles[tIdx]);

                        if (placedCount >= totalToPlace)
                        {
                            rt.ShowFeedback("Sampun becik. Ragane uning basa dadi sistem.", BaliPalette.FeedbackCorrect);
                            rt.SetInteractable(card, false);
                            rt.StartCoroutine(rt.CompleteChapterDelayed(0.9f));
                        }
                        else
                        {
                            rt.ShowFeedback($"Bagus, {placedCount}/{totalToPlace} sudah tepat.", BaliPalette.FeedbackCorrect);
                        }
                    }
                    else
                    {
                        SfxBus.Instance?.Wrong();
                        rt.ShowFeedback("Alon-alon. Tingalin malih kruna ento — diminum, dimakan, atau wadahnya?", BaliPalette.FeedbackWrong);
                        // Brief tint on the wrong bucket
                        var img = bucket.GetComponent<Image>();
                        if (img != null) rt.StartCoroutine(BucketFlash(img, new Color(0.92f, 0.88f, 0.78f)));
                    }

                    // Deselect — player taps next tile fresh
                    DeselectAll(tileButtons);
                    selectedTileIdx = -1;
                });
            }

            // Tile tray (bottom). Two rows for visual balance.
            var tray = rt.Panel("TileTray", card.transform,
                new Color(0.88f, 0.86f, 0.78f), new Vector2(0, -220), new Vector2(760, 220));
            // Parchment-rail backdrop — visually unifies the tray with the
            // sentence-builder rails so chip-based puzzles feel cohesive.
            ArrangementRailSprite.Apply(tray.GetComponent<Image>());

            var trayRows = new GameObject("TrayRows", typeof(RectTransform), typeof(VerticalLayoutGroup));
            trayRows.transform.SetParent(tray.transform, false);
            var trayRt = (RectTransform)trayRows.transform;
            trayRt.sizeDelta = new Vector2(720, 200);
            trayRt.anchoredPosition = Vector2.zero;
            var trayV = trayRows.GetComponent<VerticalLayoutGroup>();
            trayV.spacing = 12f;
            trayV.childAlignment = TextAnchor.MiddleCenter;
            trayV.childForceExpandWidth = false;
            trayV.childForceExpandHeight = false;

            int half = Mathf.CeilToInt(tiles.Length / 2f);
            var row1 = MakeRow(trayRows.transform, "Row1");
            var row2 = MakeRow(trayRows.transform, "Row2");

            for (int i = 0; i < tiles.Length; i++)
            {
                int idx = i;
                string word = tiles[i];
                var parent = (i < half) ? row1.transform : row2.transform;
                int charLen = Mathf.Max(word.Length, 4);
                float width = Mathf.Clamp(charLen * 16f + 36f, 90f, 220f);

                var slot = new GameObject($"TileSlot_{i}", typeof(RectTransform), typeof(LayoutElement));
                slot.transform.SetParent(parent, false);
                ((RectTransform)slot.transform).sizeDelta = new Vector2(width, 70);
                var le = slot.GetComponent<LayoutElement>();
                le.preferredWidth = width;
                le.preferredHeight = 70;
                le.flexibleWidth = 0;
                le.flexibleHeight = 0;

                var tile = rt.Button($"Tile_{i}", slot.transform, word, Vector2.zero, new Vector2(width, 70));
                var lbl = tile.GetComponentInChildren<TMP_Text>();
                if (lbl != null)
                {
                    lbl.fontSize = 22;
                    lbl.fontStyle = FontStyles.Bold;
                    lbl.color = new Color(0.16f, 0.09f, 0.03f);
                }
                // Apply wordchip pixel-art sprite when bundled. Tray tiles
                // start idle, swap to "dragging" sprite on selection (sticky
                // until another tile or bucket is tapped) so the player
                // sees which word they're about to drop.
                var chip = WordChipSprites.Available
                    ? tile.AddComponent<WordChipBehaviour>() : null;
                if (chip != null)
                {
                    chip.SetState(WordChipBehaviour.ChipState.Idle);
                }
                else
                {
                    var img = tile.GetComponent<Image>();
                    if (img != null) img.color = BaliPalette.ItemColor(i);
                }
                tileButtons.Add(tile);

                tile.GetComponent<Button>().onClick.AddListener(() =>
                {
                    if (placed[idx]) return;
                    DeselectAll(tileButtons);
                    selectedTileIdx = idx;
                    if (chip != null)
                    {
                        chip.SetState(WordChipBehaviour.ChipState.Dragging);
                    }
                    else
                    {
                        var sel = tile.GetComponent<Image>();
                        if (sel != null) sel.color = new Color(1f, 0.92f, 0.45f);
                    }
                    rt.ShowFeedback("Pilih kategori untuk: " + word, BaliPalette.MechanicTip);
                });
            }
        }

        private static void DeselectAll(List<GameObject> tiles)
        {
            for (int i = 0; i < tiles.Count; i++)
            {
                var t = tiles[i];
                if (t == null) continue;
                var chip = t.GetComponent<WordChipBehaviour>();
                if (chip != null && chip.State != WordChipBehaviour.ChipState.Snapped)
                {
                    chip.SetState(WordChipBehaviour.ChipState.Idle);
                    continue;
                }
                var img = t.GetComponent<Image>();
                if (img != null) img.color = BaliPalette.ItemColor(i);
            }
        }

        private static void AddChip(Transform parent, string word)
        {
            var chip = new GameObject($"Chip_{word}",
                typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(LayoutElement));
            chip.transform.SetParent(parent, false);
            var rt = (RectTransform)chip.transform;
            rt.sizeDelta = new Vector2(180, 36);
            var img = chip.GetComponent<Image>();
            if (WordChipSprites.Available)
            {
                // Bucketed words wear the "snapped" wordchip — the locked-in
                // confirmed state from the vault sprite set.
                img.sprite = WordChipSprites.Snapped;
                img.type = Image.Type.Sliced;
                img.color = Color.white;
                img.preserveAspect = false;
            }
            else
            {
                img.color = new Color(0.55f, 0.78f, 0.5f);
            }
            var le = chip.GetComponent<LayoutElement>();
            le.preferredWidth = 180;
            le.preferredHeight = 36;

            var lblGo = new GameObject("Label", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            lblGo.transform.SetParent(chip.transform, false);
            var lblRt = (RectTransform)lblGo.transform;
            lblRt.sizeDelta = new Vector2(170, 32);
            lblRt.anchoredPosition = Vector2.zero;
            var tmp = lblGo.GetComponent<TextMeshProUGUI>();
            tmp.text = word;
            tmp.fontSize = 18;
            tmp.fontStyle = FontStyles.Bold;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = new Color(0.06f, 0.18f, 0.06f);
            tmp.raycastTarget = false;
        }

        private static System.Collections.IEnumerator BucketFlash(Image img, Color baseColor)
        {
            img.color = new Color(0.95f, 0.6f, 0.55f);
            yield return new WaitForSecondsRealtime(0.5f);
            img.color = baseColor;
        }

        private static GameObject MakeRow(Transform parent, string name)
        {
            var row = new GameObject(name, typeof(RectTransform), typeof(HorizontalLayoutGroup));
            row.transform.SetParent(parent, false);
            var rt = (RectTransform)row.transform;
            rt.sizeDelta = new Vector2(720, 80);
            var h = row.GetComponent<HorizontalLayoutGroup>();
            h.spacing = 10f;
            h.childAlignment = TextAnchor.MiddleCenter;
            h.childForceExpandWidth = false;
            h.childForceExpandHeight = false;
            return row;
        }
    }
}
