using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace APBN
{
    /// <summary>
    /// Gesture / Direction Match puzzle (vault UI §18, story Ch2 N2.4).
    ///
    /// Nenek menunjuk pelan ke satu arah; pemain memilih ikon arah yang COCOK
    /// dengan gesturnya — bukan menebak kata. Mengajari bahasa Bali = kata +
    /// gerak. Beda dari fill/pick teks: pilihan adalah ikon arah visual
    /// (§18.1 direction arrow icons), dan sebuah gesture-cue overlay (§18.2)
    /// memberi "bisikan visual" ke arah yang ditunjuk.
    ///
    /// Data (PuzzleData.gesture*):
    ///   gesturePrompt       — kalimat instruksi.
    ///   gestureDirections[] — daftar arah pilihan ("left"/"right"/"up"/"down"
    ///                         atau bahasa Bali "kiwa"/"tengen"/"ajeng").
    ///   gestureCorrect      — index arah yang benar.
    ///   gestureLabels[]     — (opsional) label teks di bawah tiap ikon
    ///                         (mis. "Kiri (kiwa)").
    ///   gestureHint         — hint band.
    ///   gestureCueDirection — (opsional) arah cue overlay; default = arah benar.
    ///
    /// Completion dimiliki modul ini (puzzleItems kosong), mirror PickPuzzle.
    /// </summary>
    public static class GestureMatchPuzzle
    {
        public static void Build(ChapterRuntime rt, ChapterJsonData chapter, Transform puzzleArea, Transform itemTray)
        {
            rt.ClearPuzzleArea();
            rt.ClearTray();

            var data = chapter.puzzleData;
            var card = rt.Panel("GestureCard", puzzleArea, BaliPalette.PuzzleCardBg,
                new Vector2(0, 0), new Vector2(860, 700));

            string prompt = string.IsNullOrWhiteSpace(data.gesturePrompt)
                ? "Nenek menunjuk pelan ke satu arah. Pilih ikon arah yang cocok dengan tangannya."
                : data.gesturePrompt;
            rt.Label(card.transform, prompt, 30, new Vector2(0, 250), new Vector2(760, 120))
               .color = new Color(0.1f, 0.06f, 0.03f);

            string hint = string.IsNullOrWhiteSpace(data.gestureHint)
                ? "Lihat tangan Nenek dulu, baru cocokkan dengan ikon arah. Belajar dari gerak, baru kata."
                : data.gestureHint;
            rt.Label(card.transform, "Hint: " + hint, 22, new Vector2(0, 165), new Vector2(720, 50))
               .color = new Color(0.32f, 0.24f, 0.12f);

            var dirs = data.gestureDirections ?? new string[0];
            var labels = data.gestureLabels ?? new string[0];
            int correctIdx = data.gestureCorrect;

            // Gesture-cue overlay (§18.2): a gentle animated cue pointing the
            // way Nenek indicates. Anchored top-centre of the card (stands in
            // for "over the NPC sprite's hand" in the puzzle view).
            string cueDir = !string.IsNullOrWhiteSpace(data.gestureCueDirection)
                ? data.gestureCueDirection
                : (correctIdx >= 0 && correctIdx < dirs.Length ? dirs[correctIdx] : "");
            BuildGestureCue(rt, card.transform, cueDir);

            // Arrow choice buttons laid out horizontally (§18.3: choice button
            // frame §4.1 with arrow icon overlay instead of text label).
            int n = dirs.Length;
            float spacing = 240f;
            float startX = -((n - 1) * spacing) / 2f;
            const float btnSize = 200f;

            var buttonImages = new Image[n];

            for (int i = 0; i < n; i++)
            {
                int idx = i;
                string dir = dirs[i];

                // Button frame (reuse the runtime Button → swap label for icon).
                var btnGo = rt.Button($"Dir_{i}", card.transform, "",
                    new Vector2(startX + i * spacing, -40), new Vector2(btnSize, btnSize));
                SelectionButtonSprites.Apply(btnGo.GetComponent<Image>());

                // Arrow icon overlay child.
                var iconGo = new GameObject($"Arrow_{i}",
                    typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                iconGo.transform.SetParent(btnGo.transform, false);
                var iconRt = (RectTransform)iconGo.transform;
                iconRt.sizeDelta = new Vector2(btnSize * 0.62f, btnSize * 0.62f);
                iconRt.anchoredPosition = new Vector2(0, labels.Length > 0 ? 18 : 0);
                var iconImg = iconGo.GetComponent<Image>();
                buttonImages[i] = iconImg;

                if (!DirectionArrowSprites.Apply(iconImg, dir, false))
                {
                    // Fallback: render the unicode arrow glyph as text.
                    iconImg.color = new Color(0, 0, 0, 0);
                    var glyph = rt.Label(btnGo.transform, DirectionArrowSprites.Glyph(dir), 64,
                        new Vector2(0, labels.Length > 0 ? 18 : 0), new Vector2(btnSize, btnSize));
                    glyph.color = new Color(0.74f, 0.55f, 0.16f);
                    glyph.fontStyle = FontStyles.Bold;
                }

                // Optional caption under the icon.
                if (i < labels.Length && !string.IsNullOrWhiteSpace(labels[i]))
                {
                    rt.Label(btnGo.transform, labels[i], 20,
                        new Vector2(0, -btnSize * 0.36f), new Vector2(btnSize - 16, 40))
                       .color = new Color(0.2f, 0.12f, 0.06f);
                }

                btnGo.GetComponent<Button>().onClick.AddListener(() =>
                {
                    bool correct = idx == correctIdx;
                    if (correct)
                    {
                        SfxBus.Instance?.Correct();
                        DirectionArrowSprites.Apply(buttonImages[idx], dir, true); // brighten selected
                        rt.ShowFeedback("Becik. Itu arah yang Nenek tunjuk.", BaliPalette.FeedbackCorrect);
                        rt.SetInteractable(card, false);
                        rt.StartCoroutine(rt.CompleteChapterDelayed(0.9f));
                    }
                    else
                    {
                        SfxBus.Instance?.Wrong();
                        rt.ShowFeedback("Coba lagi. Liat tangan Nenek — beliau menunjuk ke arah lain.",
                            BaliPalette.FeedbackWrong);
                        var b = btnGo.GetComponent<Button>();
                        if (b != null) b.interactable = false;
                        var img = btnGo.GetComponent<Image>();
                        if (img != null) img.color = new Color(0.7f, 0.55f, 0.5f);
                    }
                });
            }
        }

        /// <summary>
        /// §18.2 gesture cue overlay — animated dotted trail toward the
        /// indicated direction. Uses the HotspotSprites.GestureCue frame loop
        /// when present; otherwise a subtle procedural arrow glyph that gently
        /// pulses, so the "look where I point" cue still reads.
        /// </summary>
        private static void BuildGestureCue(ChapterRuntime rt, Transform parent, string cueDir)
        {
            if (string.IsNullOrWhiteSpace(cueDir)) return;

            var cueGo = new GameObject("GestureCue",
                typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            cueGo.transform.SetParent(parent, false);
            var cueRt = (RectTransform)cueGo.transform;
            cueRt.sizeDelta = new Vector2(120, 120);
            cueRt.anchoredPosition = new Vector2(0, 330);
            var cueImg = cueGo.GetComponent<Image>();

            var frames = HotspotSprites.GestureCue;
            if (frames != null && frames.Length > 0)
            {
                cueImg.sprite = frames[0];
                cueImg.preserveAspect = true;
                cueImg.color = Color.white;
                var anim = cueGo.AddComponent<SpriteFrameLoop>();
                anim.Init(cueImg, frames, 0.5f); // ~2s per cycle (§18.2)
            }
            else
            {
                // Procedural fallback: faint arrow glyph that breathes.
                cueImg.color = new Color(0, 0, 0, 0);
                var glyph = rt.Label(cueGo.transform, DirectionArrowSprites.Glyph(cueDir), 48,
                    Vector2.zero, new Vector2(120, 120));
                glyph.color = new Color(0.85f, 0.68f, 0.28f, 0.7f);
                var pulse = cueGo.AddComponent<GlyphPulse>();
                pulse.Init(glyph);
            }
        }
    }

    /// <summary>Cycles an Image through a sprite array on a fixed interval.</summary>
    public class SpriteFrameLoop : MonoBehaviour
    {
        private Image _img;
        private Sprite[] _frames;
        private float _interval = 0.2f;
        private float _t;
        private int _i;

        public void Init(Image img, Sprite[] frames, float interval)
        {
            _img = img; _frames = frames; _interval = Mathf.Max(0.02f, interval);
        }

        private void Update()
        {
            if (_img == null || _frames == null || _frames.Length == 0) return;
            _t += Time.unscaledDeltaTime;
            if (_t < _interval) return;
            _t = 0f;
            _i = (_i + 1) % _frames.Length;
            _img.sprite = _frames[_i];
        }
    }

    /// <summary>Gentle opacity breathing for the procedural gesture-cue fallback.</summary>
    public class GlyphPulse : MonoBehaviour
    {
        private TMP_Text _label;
        private float _t;

        public void Init(TMP_Text label) { _label = label; }

        private void Update()
        {
            if (_label == null) return;
            _t += Time.unscaledDeltaTime;
            float a = 0.4f + 0.35f * (0.5f + 0.5f * Mathf.Sin(_t * 3f));
            var c = _label.color; c.a = a; _label.color = c;
        }
    }
}
