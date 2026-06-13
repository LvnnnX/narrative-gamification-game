using UnityEngine;
using UnityEngine.UI;

namespace APBN
{
    /// <summary>
    /// Dialogue Choice puzzle: NPC says a line in Bali, player picks the correct response.
    /// Story-integrated: wrong choices get character-specific reactions.
    /// </summary>
    public static class DialogPuzzle
    {
        public static void Build(ChapterRuntime rt, ChapterJsonData chapter, Transform puzzleArea, Transform itemTray)
        {
            rt.ClearPuzzleArea();
            rt.ClearTray();

            var data = chapter.puzzleData;
            var card = rt.Panel("DialogCard", puzzleArea, BaliPalette.PuzzleCardBg, new Vector2(0, 0), new Vector2(860, 700));

            // NPC chat bubble
            var bubble = rt.Panel("DialogBubble", card.transform, new Color(0.2f, 0.15f, 0.1f), new Vector2(0, 260), new Vector2(700, 130));
            rt.Label(bubble.transform, data.dialogueLine, 30, Vector2.zero, new Vector2(660, 100))
               .color = new Color(1f, 0.95f, 0.85f);

            // Triangle pointer
            rt.Panel("BubblePointer", card.transform, new Color(0.2f, 0.15f, 0.1f), new Vector2(0, 180), new Vector2(30, 30));

            // Instruction
            rt.Label(card.transform, "Pilih jawaban yang tepat:", 26, new Vector2(0, 130), new Vector2(700, 50))
               .color = new Color(0.15f, 0.1f, 0.05f);
            PuzzleHints.Add(rt, card.transform, chapter, new Vector2(0, 85), new Vector2(720, 45), 20);

            float y = 20f;
            const float gap = 100f;

            for (int i = 0; i < data.dialogueOptions.Length; i++)
            {
                int idx = i;
                var btn = rt.Button($"DialogOption_{i}", card.transform, data.dialogueOptions[i],
                    new Vector2(0, y), new Vector2(660, 80));
                btn.transform.SetParent(card.transform, false);
                ((RectTransform)btn.transform).anchoredPosition = new Vector2(0, y);

                btn.GetComponent<Button>().onClick.AddListener(() =>
                {
                    bool correct = idx == data.dialogueCorrect;
                    if (correct)
                    {
                        SfxBus.Instance?.Correct();
                        Affinity.AddAyu(1);
                        rt.ShowFeedback("Becik. Jawabanmu sopan dan tepat. " + Affinity.AyuPhase(), BaliPalette.FeedbackCorrect);
                        rt.SetInteractable(card, false);
                        rt.StartCoroutine(rt.CompleteChapterDelayed(1f));
                    }
                    else
                    {
                        SfxBus.Instance?.Wrong();
                        var feedback = (data.dialogueFeedback != null && idx < data.dialogueFeedback.Length)
                            ? data.dialogueFeedback[idx] : "Coba lagi.";
                        rt.ShowFeedback(feedback, BaliPalette.FeedbackWrong);
                    }
                });
                y -= gap;
            }
        }
    }
}
