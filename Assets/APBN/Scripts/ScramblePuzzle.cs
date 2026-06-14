using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace APBN
{
    /// <summary>
    /// Word Scramble puzzle: scrambled letters, player rearranges to form the correct word.
    /// </summary>
    public static class ScramblePuzzle
    {
        public static void Build(ChapterRuntime rt, ChapterJsonData chapter, Transform puzzleArea, Transform itemTray)
        {
            rt.ClearPuzzleArea();
            rt.ClearTray();

            var data = chapter.puzzleData;
            var card = rt.Panel("ScrambleCard", puzzleArea, BaliPalette.PuzzleCardBg, new Vector2(0, 0), new Vector2(860, 600));

            // Hint
            rt.Label(card.transform, "Susun huruf menjadi kata Bali:", 28, new Vector2(0, 245), new Vector2(760, 50))
               .color = new Color(0.1f, 0.06f, 0.03f);
            PuzzleHints.Add(rt, card.transform, chapter, new Vector2(0, 200), new Vector2(760, 50));

            // Answer display area — backed by wordslot pixel-art when bundled.
            // Sprite tracks player progress:
            //   Blank    — no letters placed
            //   Faded    — letters in progress (some placed, not full word)
            //   Revealed — full correct word locked in
            //   Sparkle  — brief celebration on correct, reverts to Revealed
            var answerArea = rt.Panel("AnswerArea", card.transform,
                new Color(0.85f, 0.82f, 0.72f), new Vector2(0, 100), new Vector2(600, 90));
            var answerImg = answerArea.GetComponent<Image>();
            WordSlotSprites.Apply(answerImg, WordSlotSprites.State.Blank);
            var answerLabel = rt.Label(answerArea.transform, "", 36, Vector2.zero, new Vector2(580, 80));
            answerLabel.color = new Color(0.1f, 0.06f, 0.03f);

            // Letter tiles area
            var tileArea = rt.Panel("TileArea", card.transform,
                new Color(0.88f, 0.86f, 0.78f), new Vector2(0, -80), new Vector2(760, 160));

            var plank = new GameObject("Plank", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            plank.transform.SetParent(tileArea.transform, false);
            var plankRt = (RectTransform)plank.transform;
            plankRt.anchorMin = new Vector2(0.5f, 0.5f);
            plankRt.anchorMax = new Vector2(0.5f, 0.5f);
            plankRt.sizeDelta = new Vector2(720, 120);
            plankRt.anchoredPosition = Vector2.zero;
            var layout = plank.GetComponent<HorizontalLayoutGroup>();
            layout.spacing = 12f;
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = true;

            // Scramble the letters
            var letters = new List<char>(data.scrambleAnswer.ToCharArray());
            for (int i = letters.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (letters[i], letters[j]) = (letters[j], letters[i]);
            }
            // Ensure it's actually scrambled
            string scrambled = new string(letters.ToArray());
            if (scrambled == data.scrambleAnswer && letters.Count > 2)
            {
                (letters[0], letters[1]) = (letters[1], letters[0]);
            }

            var placedLetters = new List<char>();
            var tileButtons = new List<GameObject>();

            foreach (char c in letters)
            {
                char letter = c;
                var tile = rt.Button($"Tile_{letter}", plank.transform, letter.ToString(),
                    Vector2.zero, new Vector2(70, 90));
                // Override button color
                var img = tile.GetComponent<Image>();
                if (img != null)
                {
                    img.color = BaliPalette.ItemColor(0);
                }
                var label = tile.GetComponentInChildren<TMP_Text>();
                if (label != null)
                {
                    label.fontSize = 40;
                    label.fontStyle = FontStyles.Bold;
                }

                tileButtons.Add(tile);
                var btn = tile.GetComponent<Button>();
                btn.onClick.AddListener(() =>
                {
                    if (!tile.activeSelf) return;
                    placedLetters.Add(letter);
                    tile.SetActive(false);
                    answerLabel.text = new string(placedLetters.ToArray());
                    // Refresh wordslot state — Faded while assembling.
                    if (WordSlotSprites.Available && placedLetters.Count > 0
                        && placedLetters.Count < data.scrambleAnswer.Length)
                    {
                        WordSlotSprites.Apply(answerImg, WordSlotSprites.State.Faded);
                    }

                    // Check if answer matches
                    if (new string(placedLetters.ToArray()) == data.scrambleAnswer)
                    {
                        SfxBus.Instance?.Correct();
                        rt.ShowFeedback("Becik. Jawabanmu tepat!", BaliPalette.FeedbackCorrect);
                        rt.SetInteractable(card, false);
                        // Sparkle celebration → Revealed lock-in.
                        if (WordSlotSprites.Available)
                            rt.StartCoroutine(WordSlotSprites.PlaySparkle(answerImg));
                        rt.StartCoroutine(rt.CompleteChapterDelayed(0.8f));
                    }
                    else if (placedLetters.Count >= data.scrambleAnswer.Length)
                    {
                        // Wrong — reset
                        SfxBus.Instance?.Wrong();
                        rt.ShowFeedback($"Coba lagi. Jawaban: {data.scrambleAnswer}", BaliPalette.FeedbackWrong);
                        rt.StartCoroutine(ResetTiles(tileButtons, placedLetters, answerLabel, answerImg));
                    }
                });
            }

            // Undo button — revert last letter, refresh wordslot to Blank
            // when fully cleared, else stay Faded.
            var undo = rt.Button("UndoButton", tileArea.transform, "<- Hapus", new Vector2(0, -150), new Vector2(200, 60));
            undo.GetComponent<Button>().onClick.AddListener(() =>
            {
                if (placedLetters.Count == 0) return;
                char last = placedLetters[placedLetters.Count - 1];
                placedLetters.RemoveAt(placedLetters.Count - 1);
                answerLabel.text = placedLetters.Count > 0 ? new string(placedLetters.ToArray()) : "";
                if (WordSlotSprites.Available)
                {
                    WordSlotSprites.Apply(answerImg,
                        placedLetters.Count == 0
                            ? WordSlotSprites.State.Blank
                            : WordSlotSprites.State.Faded);
                }

                // Re-show the tile
                foreach (var t in tileButtons)
                {
                    var lbl = t.GetComponentInChildren<TMP_Text>();
                    if (lbl != null && lbl.text == last.ToString() && !t.activeSelf)
                    {
                        t.SetActive(true);
                        break;
                    }
                }
            });
        }

        private static IEnumerator ResetTiles(List<GameObject> tiles, List<char> letters, TMP_Text label, Image answerImg = null)
        {
            yield return new WaitForSecondsRealtime(1f);
            letters.Clear();
            label.text = "";
            if (answerImg != null && WordSlotSprites.Available)
                WordSlotSprites.Apply(answerImg, WordSlotSprites.State.Blank);
            foreach (var t in tiles) t.SetActive(true);
        }
    }
}
