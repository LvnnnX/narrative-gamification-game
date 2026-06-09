using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace APBN
{
    /// <summary>
    /// Fill-in-the-Blank puzzle: sentence with ___ blank, player types the missing word.
    /// Built procedurally from chapter.puzzleData.
    /// </summary>
    public static class FillPuzzle
    {
        public static void Build(ChapterRuntime rt, ChapterJsonData chapter, Transform puzzleArea, Transform itemTray)
        {
            rt.ClearPuzzleArea();
            rt.ClearTray();

            var data = chapter.puzzleData;
            var card = rt.Panel("FillCard", puzzleArea, new Color(0.94f, 0.88f, 0.68f), new Vector2(0, 200), new Vector2(860, 500));

            // Instruction
            rt.Label(card.transform, "Isi titik-titik di bawah:", 28, new Vector2(0, 180), new Vector2(760, 60))
               .color = new Color(0.15f, 0.1f, 0.05f);

            // Sentence with the blank
            rt.Label(card.transform, data.fillText, 34, new Vector2(0, 40), new Vector2(760, 80))
               .color = new Color(0.1f, 0.06f, 0.03f);

            // Input field
            var inputGo = rt.Box("AnswerInput", card.transform, Color.white, new Vector2(0, -80), new Vector2(500, 80), "");
            var input = inputGo.AddComponent<TMP_InputField>();
            input.textComponent = inputGo.GetComponentInChildren<TMP_Text>();
            if (input.textComponent != null)
            {
                input.textComponent.fontSize = 32;
                input.textComponent.alignment = TextAlignmentOptions.Center;
            }
            input.placeholder = inputGo.AddComponent<TextMeshProUGUI>();
            if (input.placeholder != null)
            {
                input.placeholder.fontSize = 28;
                input.placeholder.color = new Color(0.5f, 0.5f, 0.5f);
                input.placeholder.alignment = TextAlignmentOptions.Center;
                input.placeholder.text = "ketik jawaban...";
            }

            // Hint
            if (!string.IsNullOrEmpty(data.fillHint))
                rt.Label(card.transform, $"Petunjuk: {data.fillHint}", 22, new Vector2(0, -180), new Vector2(700, 50))
                   .color = new Color(0.3f, 0.3f, 0.3f);

            // Submit button
            var submit = rt.Button("SubmitButton", card.transform, "Periksa", new Vector2(0, -280), new Vector2(300, 90));
            var btn = submit.GetComponent<Button>();
            btn.onClick.AddListener(() =>
            {
                var answer = input.text.Trim();
                bool correct = Normalize(answer) == Normalize(data.fillAnswer);

                if (correct)
                {
                    SfxBus.Instance?.Correct();
                    rt.ShowFeedback("Becik. Tepat sekali!", new Color(0.32f, 0.72f, 0.42f));
                    rt.SetInteractable(card, false);
                    btn.interactable = false;
                    input.interactable = false;
                    rt.StartCoroutine(rt.CompleteChapterDelayed(0.8f));
                }
                else
                {
                    SfxBus.Instance?.Wrong();
                    rt.ShowFeedback($"Coba lagi. Jawaban: {data.fillAnswer}", new Color(0.85f, 0.42f, 0.32f));
                }
            });
        }

        private static string Normalize(string s) =>
            (s ?? "").Trim().ToLowerInvariant().Replace(" ", "");
    }
}
