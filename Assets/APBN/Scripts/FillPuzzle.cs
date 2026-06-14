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
            var card = rt.Panel("FillCard", puzzleArea, BaliPalette.PuzzleCardBg, new Vector2(0, 200), new Vector2(860, 500));

            // Instruction
            rt.Label(card.transform, "Isi titik-titik di bawah:", 28, new Vector2(0, 180), new Vector2(760, 60))
               .color = new Color(0.15f, 0.1f, 0.05f);

            // Sentence with the blank
            rt.Label(card.transform, data.fillText, 34, new Vector2(0, 40), new Vector2(760, 80))
               .color = new Color(0.1f, 0.06f, 0.03f);

            // Input field — backed by wordslot pixel-art when bundled.
            // Sprite state tracks input progress:
            //   Blank    — input empty
            //   Faded    — input has characters (in progress)
            //   Revealed — answer confirmed correct (locked)
            //   Sparkle  — celebration flash on correct, reverts to Revealed
            var inputGo = rt.Box("AnswerInput", card.transform, Color.white, new Vector2(0, -80), new Vector2(500, 80), "");
            var inputImg = inputGo.GetComponent<Image>();
            WordSlotSprites.Apply(inputImg, WordSlotSprites.State.Blank);
            var input = inputGo.AddComponent<TMP_InputField>();

            var answerText = rt.Label(inputGo.transform, "", 32, Vector2.zero, new Vector2(460, 70));
            answerText.alignment = TextAlignmentOptions.Center;
            answerText.color = Color.black;
            input.textComponent = answerText;

            var placeholderGo = rt.Label(inputGo.transform, "ketik jawaban...", 28, Vector2.zero, new Vector2(460, 70));
            placeholderGo.color = new Color(0.5f, 0.5f, 0.5f);
            placeholderGo.alignment = TextAlignmentOptions.Center;
            input.placeholder = placeholderGo;

            // Hint
            PuzzleHints.Add(rt, card.transform, chapter, new Vector2(0, -180), new Vector2(700, 50));

            // Submit button — uses pixel-art sprite when bundled. State
            // machine driven by input field content:
            //   Disabled    — input empty (button non-interactable)
            //   Active      — input has characters (ready to submit)
            //   Highlighted — pointer-down (press feedback) or just-became-ready flash
            // Falls back to original wide gold button if sprites missing.
            var submit = rt.Button("SubmitButton", card.transform, "Periksa",
                new Vector2(0, -280),
                SubmitButtonSprites.Available ? new Vector2(120, 120) : new Vector2(300, 90));
            var btn = submit.GetComponent<Button>();
            var btnImg = submit.GetComponent<Image>();

            // The label inside rt.Button() was sized for the wide pill. With
            // the square sprite we hide the "Periksa" text — the gold check
            // glyph in the sprite already communicates submit semantics.
            if (SubmitButtonSprites.Available)
            {
                var btnLbl = submit.GetComponentInChildren<TMP_Text>();
                if (btnLbl != null) btnLbl.text = "";
            }

            void RefreshSubmitState()
            {
                bool ready = !string.IsNullOrWhiteSpace(input.text);
                if (SubmitButtonSprites.Available)
                {
                    SubmitButtonSprites.Apply(btnImg,
                        ready ? SubmitButtonSprites.State.Active
                              : SubmitButtonSprites.State.Disabled);
                }
                btn.interactable = ready;
                // Mirror ready/empty into the wordslot sprite — blank when
                // empty, faded while typing. Revealed/Sparkle is set in the
                // submit handler below when the answer is confirmed correct.
                if (WordSlotSprites.Available)
                {
                    WordSlotSprites.Apply(inputImg,
                        ready ? WordSlotSprites.State.Faded
                              : WordSlotSprites.State.Blank);
                }
            }
            RefreshSubmitState();
            input.onValueChanged.AddListener(_ => RefreshSubmitState());

            // Press-down flash to Highlighted state (mouse/touch only — short
            // visual ack that the player tapped). Reverts on release.
            var press = submit.AddComponent<UnityEngine.EventSystems.EventTrigger>();
            if (SubmitButtonSprites.Available)
            {
                var down = new UnityEngine.EventSystems.EventTrigger.Entry { eventID = UnityEngine.EventSystems.EventTriggerType.PointerDown };
                down.callback.AddListener(_ =>
                {
                    if (btn.interactable)
                        SubmitButtonSprites.Apply(btnImg, SubmitButtonSprites.State.Highlighted);
                });
                press.triggers.Add(down);
                var up = new UnityEngine.EventSystems.EventTrigger.Entry { eventID = UnityEngine.EventSystems.EventTriggerType.PointerUp };
                up.callback.AddListener(_ => RefreshSubmitState());
                press.triggers.Add(up);
            }

            btn.onClick.AddListener(() =>
            {
                var answer = input.text.Trim();
                bool correct = Normalize(answer) == Normalize(data.fillAnswer);

                if (correct)
                {
                    SfxBus.Instance?.Correct();
                    rt.ShowFeedback("Becik. Tepat sekali!", BaliPalette.FeedbackCorrect);
                    rt.SetInteractable(card, false);
                    btn.interactable = false;
                    if (SubmitButtonSprites.Available)
                        SubmitButtonSprites.Apply(btnImg, SubmitButtonSprites.State.Disabled);
                    input.interactable = false;
                    // Sparkle celebration → Revealed lock-in.
                    if (WordSlotSprites.Available)
                        rt.StartCoroutine(WordSlotSprites.PlaySparkle(inputImg));
                    rt.StartCoroutine(rt.CompleteChapterDelayed(0.8f));
                }
                else
                {
                    SfxBus.Instance?.Wrong();
                    rt.ShowFeedback($"Coba lagi. Jawaban: {data.fillAnswer}", BaliPalette.FeedbackWrong);
                }
            });
        }

        private static string Normalize(string s) =>
            (s ?? "").Trim().ToLowerInvariant().Replace(" ", "");
    }
}
