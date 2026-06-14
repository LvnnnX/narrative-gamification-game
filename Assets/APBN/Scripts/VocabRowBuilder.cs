// ----------------------------------------------------------------------------
// VocabRowBuilder.cs — runtime-callable vocab row builder.
// Single source of truth for the "vocab-number + 2x vocab-entry" layout used
// by both the in-chapter Kosakata popup AND the chapter-complete vocab list.
//
// Layout (left → right): star marker, Balinese banner (bold), Indonesian
// banner (regular). All sprites live in Resources/APBN/UI/.
// ----------------------------------------------------------------------------

using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace APBN
{
    public static class VocabRowBuilder
    {
        // Fixed metrics — keep in sync between popup and complete-panel.
        public const float RowWidth   = 720f;
        public const float RowHeight  = 100f;
        public const float StarSize   = 80f;
        public const float BannerW    = 290f;
        public const float BannerH    = 70f;
        public const int   BaliFontPx = 28;
        public const int   IndoFontPx = 26;

        private static Sprite _starSprite;
        private static Sprite _bannerSprite;
        private static bool   _spritesLoaded;

        private static void EnsureSprites()
        {
            if (_spritesLoaded) return;
            _starSprite   = Resources.Load<Sprite>("APBN/UI/vocab_number");
            _bannerSprite = Resources.Load<Sprite>("APBN/UI/vocab_entry");
            _spritesLoaded = true;
            if (_starSprite == null)
                Debug.LogWarning("[APBN] vocab_number.png missing at Assets/Resources/APBN/UI/vocab_number.png");
            if (_bannerSprite == null)
                Debug.LogWarning("[APBN] vocab_entry.png missing at Assets/Resources/APBN/UI/vocab_entry.png");
        }

        /// <summary>
        /// Append one vocab row to a vocab content holder. Returns the row
        /// GameObject so callers can tag/animate it.
        /// </summary>
        public static GameObject AddRow(Transform vocabContent, string baliWord, string indoTranslation)
        {
            if (vocabContent == null)
            {
                Debug.LogWarning("[APBN] VocabRowBuilder.AddRow called with null vocabContent. " +
                                 "Rebuild scene via APBN > Build Universal Chapter Scene.");
                return null;
            }
            EnsureSprites();

            var row = new GameObject("VocabRow",
                typeof(RectTransform), typeof(LayoutElement));
            row.transform.SetParent(vocabContent, false);
            var rRt = (RectTransform)row.transform;
            rRt.sizeDelta = new Vector2(RowWidth, RowHeight);
            var le = row.GetComponent<LayoutElement>();
            le.minHeight       = RowHeight;
            le.preferredHeight = RowHeight;
            le.preferredWidth  = RowWidth;

            // Layout from left edge of -RowWidth/2:
            //   [star 80][gap 12][bali 290][gap 12][indo 290]   total 684 inside 720
            const float gap = 12f;
            float leftEdge = -RowWidth * 0.5f;
            float starX    = leftEdge + StarSize * 0.5f + 4f;          // small left inset
            float baliX    = leftEdge + StarSize + gap + BannerW * 0.5f + 4f;
            float indoX    = baliX + BannerW + gap;

            BuildStar(row.transform, new Vector2(starX, 0));
            BuildBanner(row.transform, baliWord ?? "",
                new Vector2(baliX, 0), bold: true,  fontPx: BaliFontPx);
            BuildBanner(row.transform, indoTranslation ?? "",
                new Vector2(indoX, 0), bold: false, fontPx: IndoFontPx);

            return row;
        }

        /// <summary>
        /// Parse a "bali/indo" entry string into (bali, indo). Used by the
        /// chapter JSON vocab arrays where some entries are
        /// "madan/bernama" (paired) and others are "buku" (single token).
        /// For singletons returns (text, "") so the indo banner shows blank.
        /// </summary>
        public static (string bali, string indo) ParseEntry(string entry)
        {
            if (string.IsNullOrWhiteSpace(entry)) return ("", "");
            int slash = entry.IndexOf('/');
            if (slash < 0) return (entry.Trim(), "");
            var bali = entry.Substring(0, slash).Trim();
            var indo = entry.Substring(slash + 1).Trim();
            return (bali, indo);
        }

        /// <summary>Remove every existing row under a vocab content holder.</summary>
        public static void Clear(Transform vocabContent)
        {
            if (vocabContent == null) return;
            for (int i = vocabContent.childCount - 1; i >= 0; i--)
            {
                var child = vocabContent.GetChild(i).gameObject;
                if (Application.isPlaying) Object.Destroy(child);
                else                       Object.DestroyImmediate(child);
            }
        }

        // ---- internals -------------------------------------------------------

        private static void BuildStar(Transform parent, Vector2 pos)
        {
            var go = new GameObject("Star",
                typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.sizeDelta = new Vector2(StarSize, StarSize);
            rt.anchoredPosition = pos;
            var img = go.GetComponent<Image>();
            if (_starSprite != null)
            {
                img.sprite = _starSprite;
                img.preserveAspect = true;
            }
            else
            {
                img.color = new Color(1f, 0.82f, 0.34f);
            }
            img.raycastTarget = false;
        }

        private static void BuildBanner(Transform parent, string text, Vector2 pos, bool bold, int fontPx)
        {
            var go = new GameObject("VocabBanner",
                typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.sizeDelta = new Vector2(BannerW, BannerH);
            rt.anchoredPosition = pos;

            var img = go.GetComponent<Image>();
            if (_bannerSprite != null)
            {
                img.sprite = _bannerSprite;
                img.preserveAspect = false;
            }
            else
            {
                img.color = new Color(0.96f, 0.90f, 0.76f);
            }
            img.raycastTarget = false;

            // Text inset — sprite frame eats ~10% sides, ~18% vertical.
            var labelGo = new GameObject("Label",
                typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            labelGo.transform.SetParent(go.transform, false);
            var lRt = (RectTransform)labelGo.transform;
            lRt.sizeDelta = new Vector2(BannerW - 36, BannerH - 14);
            lRt.anchoredPosition = Vector2.zero;
            var tmp = labelGo.GetComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = fontPx;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = new Color(0.12f, 0.08f, 0.04f);
            tmp.fontStyle = bold ? FontStyles.Bold : FontStyles.Normal;
            tmp.enableAutoSizing = true;
            tmp.fontSizeMin = 16f;
            tmp.fontSizeMax = fontPx;
            tmp.raycastTarget = false;
        }
    }
}
