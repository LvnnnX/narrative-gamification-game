using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace APBN
{
    /// <summary>
    /// Visual page tracker for Buku Ayah — shows 12 chapter indicators
    /// that fill in as the player completes chapters.
    /// </summary>
    public class BukuAyahTracker : MonoBehaviour
    {
        [SerializeField] private GameObject pagePrefab;
        [SerializeField] private GameObject chapterPrefab;    // filled chapter circle
        [SerializeField] private Transform container;

        private readonly List<GameObject> chapterIndicators = new();
        private readonly Color filledColor = new(0.18f, 0.22f, 0.26f);
        private readonly Color emptyColor = new(0.78f, 0.74f, 0.68f, 0.45f);

        private void Start()
        {
            Refresh();
        }

        public void Refresh()
        {
            Clear();
            var total = GameProgress.TotalChapters;
            var completed = GameProgress.CompletedCount();

            for (int i = 0; i < total; i++)
            {
                var go = Instantiate(pagePrefab, container);
                go.name = $"Page_{i + 1:D2}";
                var img = go.GetComponent<Image>();
                if (img != null)
                    img.color = (i < completed) ? filledColor : emptyColor;

                var label = go.GetComponentInChildren<TMP_Text>();
                if (label != null)
                    label.text = (i + 1).ToString();

                go.transform.localScale = Vector3.one;
                chapterIndicators.Add(go);
            }
        }

        private void Clear()
        {
            foreach (var item in chapterIndicators)
                if (item != null) Destroy(item);
            chapterIndicators.Clear();
        }
    }
}
