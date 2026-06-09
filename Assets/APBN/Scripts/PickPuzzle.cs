using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace APBN
{
    /// <summary>
    /// Multiple Choice puzzle: question + 3-4 options, tap the correct one.
    /// </summary>
    public static class PickPuzzle
    {
        public static void Build(ChapterRuntime rt, ChapterJsonData chapter, Transform puzzleArea, Transform itemTray)
        {
            rt.ClearPuzzleArea();
            rt.ClearTray();

            var data = chapter.puzzleData;
            var card = rt.Panel("PickCard", puzzleArea, new Color(0.94f, 0.88f, 0.68f), new Vector2(0, 0), new Vector2(860, 700));

            // Question
            rt.Label(card.transform, data.pickQuestion, 34, new Vector2(0, 250), new Vector2(760, 110))
               .color = new Color(0.1f, 0.06f, 0.03f);
            PuzzleHints.Add(rt, card.transform, chapter, new Vector2(0, 170), new Vector2(720, 50));

            float y = 70f;
            const float gap = 110f;

            for (int i = 0; i < data.pickOptions.Length; i++)
            {
                int idx = i;
                var btn = rt.Button($"Option_{i}", card.transform, data.pickOptions[i], new Vector2(0, y), new Vector2(660, 90));
                btn.transform.SetParent(card.transform, false);
                ((RectTransform)btn.transform).anchoredPosition = new Vector2(0, y);
                btn.GetComponent<Button>().onClick.AddListener(() =>
                {
                    bool correct = idx == data.pickCorrect;
                    if (correct)
                    {
                        SfxBus.Instance?.Correct();
                        rt.ShowFeedback("Becik. Tepat sekali!", new Color(0.32f, 0.72f, 0.42f));
                        rt.SetInteractable(card, false);
                        rt.StartCoroutine(rt.CompleteChapterDelayed(0.8f));
                    }
                    else
                    {
                        SfxBus.Instance?.Wrong();
                        rt.ShowFeedback("Coba lagi. Baca baik-baik pertanyaannya.", new Color(0.85f, 0.42f, 0.32f));
                        btn.GetComponent<Button>().interactable = false;
                        // Dim the wrong button
                        var img = btn.GetComponent<Image>();
                        if (img != null) img.color = new Color(0.7f, 0.5f, 0.5f);
                    }
                });
                y -= gap;
            }
        }
    }
}
