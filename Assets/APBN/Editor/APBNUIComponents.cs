// ----------------------------------------------------------------------------
// APBNUIComponents.cs
//
// Procedural Unity-only remakes of the UI components specified in the vault
// prompt at:
//   01-projects/riset-opsi-apbn/prompt-pixel-art-ui-components.md
//
// Only components that can be authentically built from primitives (Image,
// TMP_Text, RectTransform) are implemented here. Pictorial assets (love
// meter flower, figure-out magnifying glass, key items, aksara Bali sprite
// sheet, main menu compound background, etc.) are NOT in this file -- those
// must be drawn / generated as PNG by the user.
//
// Style direction (from vault prompt):
//   - Warm Balinese palette: brick red, paras gray, mossy green, warm cream,
//     terracotta, gold accent, dark wood brown.
//   - SNES 16-bit feel: hand-placed shapes, hard pixel edges, no anti-alias.
//   - 1080x1920 portrait base resolution (mobile, 9:16).
// ----------------------------------------------------------------------------

using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace APBN.EditorTools
{
    public static partial class APBNUIComponents
    {
        // ---------- Palette (matches vault Catatan Teknis) ---------------------
        public static readonly Color BrickRed     = new(0.71f, 0.29f, 0.17f);     // #B54A2B
        public static readonly Color ParasGray    = new(0.66f, 0.60f, 0.50f);     // #A89880
        public static readonly Color MossGreen    = new(0.29f, 0.42f, 0.24f);     // #4A6B3E
        public static readonly Color WarmCream    = new(0.91f, 0.86f, 0.78f);     // #E8DCC8
        public static readonly Color Terracotta   = new(0.77f, 0.42f, 0.23f);     // #C46A3A
        public static readonly Color AmberGold    = new(0.72f, 0.54f, 0.23f);     // #B8893A
        public static readonly Color DarkWood     = new(0.29f, 0.19f, 0.13f);     // #4A3020

        public static readonly Color DialogBg     = new(0.18f, 0.10f, 0.05f, 0.92f);
        public static readonly Color CardCream    = new(0.96f, 0.92f, 0.82f, 0.96f);
        public static readonly Color BtnNeutral   = new(0.91f, 0.86f, 0.78f, 0.88f);
        public static readonly Color BtnSelected  = new(0.98f, 0.94f, 0.86f, 0.95f);
        public static readonly Color BorderTrim   = new(0.84f, 0.66f, 0.32f, 0.95f);
        public static readonly Color CecekGold    = new(1.00f, 0.78f, 0.28f, 1.00f);
        public static readonly Color InkText      = new(0.16f, 0.10f, 0.04f);
        public static readonly Color DimVeil      = new(0.04f, 0.03f, 0.02f, 0.55f);

        // ---------- Core primitives -------------------------------------------
        public static GameObject Panel(string name, Transform parent, Color color, Vector2 pos, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform; rt.sizeDelta = size; rt.anchoredPosition = pos;
            go.GetComponent<Image>().color = color;
            return go;
        }

        public static TMP_Text Label(Transform parent, string text, int size, Vector2 pos, Vector2 wh, Color? color = null, TextAlignmentOptions align = TextAlignmentOptions.Center)
        {
            var go = new GameObject("Label", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform; rt.sizeDelta = wh; rt.anchoredPosition = pos;
            var tmp = go.GetComponent<TextMeshProUGUI>();
            tmp.text = text; tmp.fontSize = size; tmp.alignment = align;
            tmp.color = color ?? InkText;
            tmp.raycastTarget = false;
            return tmp;
        }

        static GameObject Decor(GameObject go) { go.GetComponent<Image>().raycastTarget = false; return go; }

        /// <summary>
        /// Ornate Balinese-inspired border trim drawn as 4 thin gold edges plus
        /// 4 corner cecek (gold dots). 2-3 pixel thick at the spec'd resolution.
        /// </summary>
        public static void OrnateBorder(Transform parent, Vector2 pos, Vector2 size, float thickness = 4f, Color? trim = null)
        {
            var c = trim ?? BorderTrim;
            Decor(Panel("BorderTop",    parent, c, pos + new Vector2(0,  size.y * 0.5f), new Vector2(size.x, thickness)));
            Decor(Panel("BorderBottom", parent, c, pos - new Vector2(0,  size.y * 0.5f), new Vector2(size.x, thickness)));
            Decor(Panel("BorderLeft",   parent, c, pos - new Vector2(size.x * 0.5f, 0), new Vector2(thickness, size.y)));
            Decor(Panel("BorderRight",  parent, c, pos + new Vector2(size.x * 0.5f, 0), new Vector2(thickness, size.y)));
            // cecek dots in 4 corners
            float dot = thickness * 3f;
            Decor(Panel("CecekTL", parent, CecekGold, pos + new Vector2(-size.x * 0.5f,  size.y * 0.5f), new Vector2(dot, dot)));
            Decor(Panel("CecekTR", parent, CecekGold, pos + new Vector2( size.x * 0.5f,  size.y * 0.5f), new Vector2(dot, dot)));
            Decor(Panel("CecekBL", parent, CecekGold, pos + new Vector2(-size.x * 0.5f, -size.y * 0.5f), new Vector2(dot, dot)));
            Decor(Panel("CecekBR", parent, CecekGold, pos + new Vector2( size.x * 0.5f, -size.y * 0.5f), new Vector2(dot, dot)));
        }

        /// <summary>
        /// Subtle bevel: light edge top/left, shadow edge bottom/right. Gives
        /// flat panels the carved-stone tactile feel from the prompt.
        /// </summary>
        public static void Bevel(Transform parent, Vector2 pos, Vector2 size, float thickness = 3f)
        {
            var hi = new Color(1f, 0.96f, 0.78f, 0.55f);
            var lo = new Color(0.20f, 0.10f, 0.04f, 0.50f);
            Decor(Panel("BevelTop",    parent, hi, pos + new Vector2(0,  size.y * 0.5f - thickness * 0.5f), new Vector2(size.x - thickness, thickness)));
            Decor(Panel("BevelLeft",   parent, hi, pos + new Vector2(-size.x * 0.5f + thickness * 0.5f, 0), new Vector2(thickness, size.y - thickness)));
            Decor(Panel("BevelBottom", parent, lo, pos - new Vector2(0,  size.y * 0.5f - thickness * 0.5f), new Vector2(size.x - thickness, thickness)));
            Decor(Panel("BevelRight",  parent, lo, pos + new Vector2( size.x * 0.5f - thickness * 0.5f, 0), new Vector2(thickness, size.y - thickness)));
        }
    }
}
