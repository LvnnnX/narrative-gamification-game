using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace APBN
{
    /// <summary>
    /// Spot-the-Mistake then Listen-Respond puzzle (Ch9 vault patch).
    ///
    /// Stage 1: N items shown on a tikar/altar surface; one is in the wrong
    /// place. Player must TAP the wrong-placed item BEFORE Ayu menegur.
    /// Active error identification reinforces the "terlalu cepat percaya
    /// diri" beat — pemain sendiri yang harus melihat kesalahan, bukan
    /// dikoreksi pasif. Wrong taps don't fail the puzzle but tighten Ayu's
    /// reaction.
    ///
    /// Stage 2: After spot is solved, the same JSON's pick* fields drive a
    /// listen-respond stage — pilih kalimat permintaan maaf yang TEPAT
    /// (Bali sopan, bukan Indonesia santai, bukan penjelasan).
    ///
    /// Only Stage 2 (the final stage) completes the chapter and grants
    /// Affinity, mirroring SentencePuzzle 2-stage flow.
    /// </summary>
    public static class SpotMistakePuzzle
    {
        public static void Build(ChapterRuntime rt, ChapterJsonData chapter, Transform puzzleArea, Transform itemTray)
        {
            rt.ClearPuzzleArea();
            rt.ClearTray();

            var data = chapter.puzzleData;
            var card = rt.Panel("SpotCard", puzzleArea, BaliPalette.PuzzleCardBg, new Vector2(0, 0), new Vector2(860, 700));

            BuildSpotStage(rt, chapter, card);
        }

        // ---- Stage 1: Spot the Mistake ----
        private static void BuildSpotStage(ChapterRuntime rt, ChapterJsonData chapter, GameObject card)
        {
            var data = chapter.puzzleData;

            // Stage label
            var stageLabel = rt.Label(card.transform, "Bagian 1 dari 2", 22,
                new Vector2(0, 320), new Vector2(760, 32));
            stageLabel.color = new Color(0.32f, 0.24f, 0.12f);
            stageLabel.fontStyle = FontStyles.Italic;

            string prompt = string.IsNullOrWhiteSpace(data.spotPrompt)
                ? "Salah satu benda diletakkan keliru. Tap yang salah." : data.spotPrompt;
            rt.Label(card.transform, prompt, 26, new Vector2(0, 270), new Vector2(760, 50))
               .color = new Color(0.1f, 0.06f, 0.03f);
            string hint = string.IsNullOrWhiteSpace(data.spotHint)
                ? "Lihat dengan tenang — yang mana yang tidak pada tempatnya?" : data.spotHint;
            rt.Label(card.transform, "Hint: " + hint, 22, new Vector2(0, 220), new Vector2(760, 40))
               .color = new Color(0.32f, 0.24f, 0.12f);

            var items = data.spotItems ?? new string[0];
            int correctIdx = data.spotMistakeIndex;
            int maxAttempts = data.spotMaxAttempts > 0 ? data.spotMaxAttempts : int.MaxValue;
            int attempts = 0;

            // Items shown on a "tikar" surface — 3 panel slots side by side
            var tikar = rt.Panel("Tikar", card.transform,
                new Color(0.78f, 0.62f, 0.45f), new Vector2(0, 30), new Vector2(720, 220));

            float slotW = Mathf.Min(200f, (720f - 30f * (items.Length + 1)) / Mathf.Max(items.Length, 1));
            float startX = -((items.Length - 1) * (slotW + 30f)) / 2f;

            var slotImages = new Image[items.Length];

            for (int i = 0; i < items.Length; i++)
            {
                int idx = i;
                var slot = rt.Panel($"Item_{i}", tikar.transform,
                    new Color(0.95f, 0.92f, 0.84f),
                    new Vector2(startX + i * (slotW + 30f), 0),
                    new Vector2(slotW, 160));
                slotImages[i] = slot.GetComponent<Image>();

                rt.Label(slot.transform, items[i], 22,
                    Vector2.zero, new Vector2(slotW - 16, 140))
                  .color = new Color(0.18f, 0.12f, 0.06f);

                var btn = slot.AddComponent<Button>();
                btn.onClick.AddListener(() =>
                {
                    attempts++;
                    if (idx == correctIdx)
                    {
                        SfxBus.Instance?.Correct();
                        // Brief red kedip on the wrong-placed item — diegetic feedback
                        rt.StartCoroutine(SlotFlash(slotImages[idx], new Color(0.95f, 0.92f, 0.84f), new Color(0.92f, 0.55f, 0.5f)));
                        rt.ShowFeedback("Iya. Itu yang Ayu khawatirkan.", BaliPalette.FeedbackCorrect);
                        // Lock all spot buttons
                        for (int k = 0; k < items.Length; k++)
                        {
                            if (slotImages[k] == null) continue;
                            var b = slotImages[k].GetComponent<Button>();
                            if (b != null) b.interactable = false;
                        }
                        rt.StartCoroutine(AdvanceToPickStage(rt, chapter, card));
                    }
                    else
                    {
                        SfxBus.Instance?.Wrong();
                        if (attempts >= 2)
                        {
                            rt.ShowFeedback("Gus, berhenti. Lihat lagi — yang mana yang tidak pada tempatnya?", BaliPalette.FeedbackWrong);
                        }
                        else
                        {
                            rt.ShowFeedback("Belum tepat. Lihat baik-baik posisi tiap benda.", BaliPalette.FeedbackWrong);
                        }
                        // Dim the wrong tap so player can't keep tapping the same one
                        var b = slotImages[idx].GetComponent<Button>();
                        if (b != null) b.interactable = false;
                        var img = slotImages[idx];
                        if (img != null) img.color = new Color(0.85f, 0.82f, 0.74f);
                    }
                });
            }
        }

        private static System.Collections.IEnumerator AdvanceToPickStage(
            ChapterRuntime rt, ChapterJsonData chapter, GameObject card)
        {
            yield return new WaitForSecondsRealtime(1.4f);
            // Wipe stage 1 children
            for (int i = card.transform.childCount - 1; i >= 0; i--)
            {
                var child = card.transform.GetChild(i).gameObject;
                if (child != null) Object.Destroy(child);
            }
            yield return null;

            // Optional inter-stage beat (e.g. Ch9 Konflik Ayu) — sequence of
            // tap-to-advance overlays, then proceed to pick stage.
            var lines = chapter.puzzleData.interStageLines;
            if (lines != null && lines.Length > 0)
            {
                yield return PlayInterStageDialog(card.transform, lines);
                // Wipe overlay residue (defensive)
                for (int i = card.transform.childCount - 1; i >= 0; i--)
                {
                    var child = card.transform.GetChild(i).gameObject;
                    if (child != null) Object.Destroy(child);
                }
                yield return null;
            }
            BuildPickStage(rt, chapter, card);
        }

        private static System.Collections.IEnumerator PlayInterStageDialog(
            Transform card, DialogLine[] lines)
        {
            foreach (var line in lines)
            {
                if (line == null || string.IsNullOrWhiteSpace(line.text)) continue;
                yield return ShowOverlayLine(card, line.speaker, line.text);
            }
        }

        private static System.Collections.IEnumerator ShowOverlayLine(
            Transform card, string speaker, string text)
        {
            var overlay = new GameObject("InterStage", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            overlay.transform.SetParent(card, false);
            var rt = (RectTransform)overlay.transform;
            rt.sizeDelta = new Vector2(820, 660);
            rt.anchoredPosition = Vector2.zero;
            overlay.GetComponent<Image>().color = new Color(0.07f, 0.05f, 0.04f, 0.92f);

            var lblGo = new GameObject("OverlayLabel",
                typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            lblGo.transform.SetParent(overlay.transform, false);
            var lblRt = (RectTransform)lblGo.transform;
            lblRt.sizeDelta = new Vector2(720, 500);
            lblRt.anchoredPosition = Vector2.zero;
            var tmp = lblGo.GetComponent<TextMeshProUGUI>();
            string speakerPrefix = string.IsNullOrWhiteSpace(speaker) ? "" : ("<b>" + speaker + ":</b>\n");
            tmp.text = speakerPrefix + text + "\n\n<size=18><i>(ketuk untuk lanjut)</i></size>";
            tmp.fontSize = 26;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = new Color(1f, 0.95f, 0.85f);
            tmp.enableWordWrapping = true;

            var btn = overlay.AddComponent<Button>();
            bool advanced = false;
            btn.onClick.AddListener(() => { advanced = true; });
            float t = 0f;
            while (!advanced && t < 8f) { t += Time.unscaledDeltaTime; yield return null; }
            Object.Destroy(overlay);
        }

        // ---- Stage 2: Listen-respond apologize ----
        private static void BuildPickStage(ChapterRuntime rt, ChapterJsonData chapter, GameObject card)
        {
            var data = chapter.puzzleData;

            var stageLabel = rt.Label(card.transform, "Bagian 2 dari 2", 22,
                new Vector2(0, 320), new Vector2(760, 32));
            stageLabel.color = new Color(0.32f, 0.24f, 0.12f);
            stageLabel.fontStyle = FontStyles.Italic;

            string question = string.IsNullOrWhiteSpace(data.pickQuestion)
                ? "Pilih kalimat yang TEPAT untuk meminta maaf:" : data.pickQuestion;
            rt.Label(card.transform, question, 28, new Vector2(0, 250), new Vector2(760, 110))
               .color = new Color(0.1f, 0.06f, 0.03f);

            string hint = string.IsNullOrWhiteSpace(data.pickHint)
                ? "Pilih bahasa Bali yang sopan — bukan penjelasan, bukan basa Indonesia santai." : data.pickHint;
            rt.Label(card.transform, "Hint: " + hint, 22, new Vector2(0, 175), new Vector2(720, 40))
               .color = new Color(0.32f, 0.24f, 0.12f);

            var options = data.pickOptions ?? new string[0];
            float y = 70f;
            const float gap = 110f;

            for (int i = 0; i < options.Length; i++)
            {
                int idx = i;
                var btn = rt.Button($"Apology_{i}", card.transform, options[i], new Vector2(0, y), new Vector2(660, 90));
                SelectionButtonSprites.Apply(btn.GetComponent<Image>());
                btn.GetComponent<Button>().onClick.AddListener(() =>
                {
                    bool correct = idx == data.pickCorrect;
                    if (correct)
                    {
                        SfxBus.Instance?.Correct();
                        Affinity.AddAyu(1);
                        rt.ShowFeedback("Becik. Permintaan maafmu sopan dan tepat.", BaliPalette.FeedbackCorrect);
                        rt.SetInteractable(card, false);
                        rt.StartCoroutine(rt.CompleteChapterDelayed(1f));
                    }
                    else
                    {
                        SfxBus.Instance?.Wrong();
                        // Per-option feedback, cocok dengan vault Ch9 stage 2
                        string fb = (data.dialogueFeedback != null && idx < data.dialogueFeedback.Length)
                            ? data.dialogueFeedback[idx]
                            : "Coba lagi. Bahasa permintaan maaf di sini lebih dalam dari yang itu.";
                        rt.ShowFeedback(fb, BaliPalette.FeedbackWrong);
                        btn.GetComponent<Button>().interactable = false;
                        var img = btn.GetComponent<Image>();
                        if (img != null) img.color = new Color(0.7f, 0.5f, 0.5f);
                    }
                });
                y -= gap;
            }
        }

        private static System.Collections.IEnumerator SlotFlash(Image img, Color baseColor, Color flashColor)
        {
            for (int i = 0; i < 3; i++)
            {
                img.color = flashColor;
                yield return new WaitForSecondsRealtime(0.18f);
                img.color = baseColor;
                yield return new WaitForSecondsRealtime(0.12f);
            }
            img.color = flashColor;
        }
    }
}
