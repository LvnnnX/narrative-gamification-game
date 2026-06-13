using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace APBN
{
    /// <summary>
    /// Word Match puzzle: Bali words on left, Indonesian meanings on right.
    /// Player taps left then right to match pairs.
    /// </summary>
    public static class PairsPuzzle
    {
        public static void Build(ChapterRuntime rt, ChapterJsonData chapter, Transform puzzleArea, Transform itemTray)
        {
            rt.ClearPuzzleArea();
            rt.ClearTray();

            var data = chapter.puzzleData;
            int count = Mathf.Min(data.matchLeft.Length, data.matchRight.Length);

            rt.Label(puzzleArea, "Cocokkan kata Bali dengan artinya:", 28, new Vector2(0, 450), new Vector2(800, 60))
               .color = new Color(0.15f, 0.1f, 0.05f);
            PuzzleHints.Add(rt, puzzleArea, chapter, new Vector2(0, 405), new Vector2(820, 45), 20);

            var matched = new HashSet<int>();
            int selectedIndex = -1;
            GameObject selectedObj = null;

            var leftObjs = new GameObject[count];
            var rightObjs = new GameObject[count];

            // Shuffle right side
            var rightOrder = new int[count];
            for (int i = 0; i < count; i++) rightOrder[i] = i;
            Shuffle(rightOrder);

            float leftX = -280f, rightX = 280f;
            float startY = 350f, gap = 110f;

            for (int i = 0; i < count; i++)
            {
                int idx = i;
                float y = startY - i * gap;

                var left = rt.CreatePuzzleCard($"Left_{i}", puzzleArea,
                    BaliPalette.ItemColor(i), new Vector2(leftX, y), new Vector2(240, 90), data.matchLeft[i], false);
                leftObjs[i] = left;

                int rightPos = rightOrder[i];
                var right = rt.CreatePuzzleCard($"Right_{i}", puzzleArea,
                    BaliPalette.SlotColor, new Vector2(rightX, startY - i * gap), new Vector2(240, 90), data.matchRight[rightPos], false);
                rightObjs[i] = right;

                var leftBtn = left.AddComponent<Button>();
                var rightBtn = right.AddComponent<Button>();
                int rightActual = rightPos;

                leftBtn.onClick.AddListener(() =>
                {
                    if (matched.Contains(idx) || matched.Contains(rightActual)) return;
                    if (selectedIndex < 0)
                    {
                        selectedIndex = idx;
                        selectedObj = left;
                        left.GetComponent<Image>().color = new Color(1f, 0.92f, 0.4f);
                    }
                });

                rightBtn.onClick.AddListener(() =>
                {
                    if (matched.Contains(idx) || matched.Contains(rightActual)) return;
                    if (selectedIndex < 0) return;

                    if (selectedIndex == rightActual)
                    {
                        // Correct match
                        SfxBus.Instance?.Correct();
                        matched.Add(selectedIndex);
                        matched.Add(rightActual);
                        rt.ShowFeedback($"Cocok! {data.matchLeft[selectedIndex]} = {data.matchRight[selectedIndex]}",
                            BaliPalette.FeedbackCorrect);

                        // Highlight both green
                        if (selectedObj != null) selectedObj.GetComponent<Image>().color = new Color(0.5f, 0.85f, 0.55f);
                        right.GetComponent<Image>().color = new Color(0.5f, 0.85f, 0.55f);

                        selectedIndex = -1;
                        selectedObj = null;

                        if (matched.Count >= count * 2)
                            rt.StartCoroutine(rt.CompleteChapterDelayed(1f));
                    }
                    else
                    {
                        SfxBus.Instance?.Wrong();
                        rt.ShowFeedback("Belum cocok. Coba lagi.", BaliPalette.FeedbackWrong);
                        if (selectedObj != null) selectedObj.GetComponent<Image>().color = BaliPalette.ItemColor(selectedIndex);
                        selectedIndex = -1;
                        selectedObj = null;
                    }
                });
            }
        }

        private static void Shuffle(int[] arr)
        {
            for (int i = arr.Length - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (arr[i], arr[j]) = (arr[j], arr[i]);
            }
        }
    }
}
