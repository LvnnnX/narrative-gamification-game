using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace APBN
{
    /// <summary>
    /// Multi-blank Fill puzzle: a stacked list of cloze prompts. Each row has
    /// a sentence with ___ and three pick options. Player must answer ALL
    /// rows correctly to complete the puzzle. Wrong rows can be retried;
    /// already-correct rows lock so the player keeps progress.
    ///
    /// Used in Ch4 (Ayu di paon) for the three kitchen instructions:
    /// "yeh ring kendi", "piring dadosang ring sisi tengen", "yen sampun, ngajeng bareng Nenek".
    /// </summary>
    public static class FillMultiPuzzle
    {
        public static void Build(ChapterRuntime rt, ChapterJsonData chapter, Transform puzzleArea, Transform itemTray)
        {
            rt.ClearPuzzleArea();
            rt.ClearTray();

            var data = chapter.puzzleData;
            var blanks = data.fillMultiBlanks ?? new FillMultiBlank[0];

            var card = rt.Panel("FillMultiCard", puzzleArea, BaliPalette.PuzzleCardBg, new Vector2(0, 0), new Vector2(860, 760));

            rt.Label(card.transform, "Lengkapi tiga arahan Nenek:", 28, new Vector2(0, 330), new Vector2(760, 50))
               .color = new Color(0.1f, 0.06f, 0.03f);
            PuzzleHints.Add(rt, card.transform, chapter, new Vector2(0, 285), new Vector2(760, 40));

            int correctCount = 0;
            var solved = new bool[blanks.Length];
            var rowRoots = new List<GameObject>();

            float rowHeight = 200f;
            float topY = 175f;

            for (int i = 0; i < blanks.Length; i++)
            {
                int rowIndex = i;
                var blank = blanks[i];
                float y = topY - i * rowHeight;
                var row = rt.Panel($"Blank_{i}", card.transform,
                    new Color(0.95f, 0.92f, 0.84f), new Vector2(0, y), new Vector2(780, rowHeight - 16f));
                rowRoots.Add(row);

                rt.Label(row.transform, blank.prompt, 24, new Vector2(0, 55), new Vector2(740, 60))
                   .color = new Color(0.15f, 0.1f, 0.05f);

                var options = blank.options ?? new string[0];
                float optionWidth = 220f;
                float gap = 18f;
                float totalWidth = options.Length * optionWidth + (options.Length - 1) * gap;
                float startX = -totalWidth / 2f + optionWidth / 2f;

                var optionButtons = new List<GameObject>();
                for (int j = 0; j < options.Length; j++)
                {
                    int optIdx = j;
                    var btn = rt.Button($"Opt_{i}_{j}", row.transform, options[j],
                        new Vector2(startX + j * (optionWidth + gap), -40), new Vector2(optionWidth, 70));
                    optionButtons.Add(btn);
                    btn.GetComponent<Button>().onClick.AddListener(() =>
                    {
                        if (solved[rowIndex]) return;
                        if (optIdx == blank.correct)
                        {
                            solved[rowIndex] = true;
                            correctCount++;
                            SfxBus.Instance?.Correct();
                            // Lock this row visually
                            foreach (var b in optionButtons)
                            {
                                if (b != null)
                                {
                                    var bbtn = b.GetComponent<Button>();
                                    if (bbtn != null) bbtn.interactable = false;
                                }
                            }
                            var img = btn.GetComponent<Image>();
                            if (img != null) img.color = BaliPalette.FeedbackCorrect;

                            if (correctCount >= blanks.Length)
                            {
                                rt.ShowFeedback("Becik. Tiga arahan selesai.", BaliPalette.FeedbackCorrect);
                                rt.SetInteractable(card, false);
                                rt.StartCoroutine(rt.CompleteChapterDelayed(0.9f));
                            }
                            else
                            {
                                rt.ShowFeedback($"Bagus, {correctCount}/{blanks.Length} arahan tepat. Lanjut.", BaliPalette.FeedbackCorrect);
                            }
                        }
                        else
                        {
                            SfxBus.Instance?.Wrong();
                            string fb = string.IsNullOrWhiteSpace(blank.feedback)
                                ? "Coba lagi. Alon-alon."
                                : blank.feedback;
                            rt.ShowFeedback(fb, BaliPalette.FeedbackWrong);
                            // Dim the wrong button so the player doesn't pick it again
                            var bbtn = btn.GetComponent<Button>();
                            if (bbtn != null) bbtn.interactable = false;
                            var dimImg = btn.GetComponent<Image>();
                            if (dimImg != null) dimImg.color = new Color(0.7f, 0.5f, 0.5f);
                        }
                    });
                }
            }
        }
    }
}
