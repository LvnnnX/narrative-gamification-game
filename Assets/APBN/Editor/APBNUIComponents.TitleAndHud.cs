// ----------------------------------------------------------------------------
// APBNUIComponents.TitleAndHud.cs  (Sections 7, 8, 10 of vault prompt)
// Logo title, subtitle, press-start, chapter title card, transition fade,
// HUD top bar, settings icon (geometric stand-in).
// ----------------------------------------------------------------------------

using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace APBN.EditorTools
{
    public static partial class APBNUIComponents
    {
        // ===== Section 7: Title screen / logo overlay ========================

        /// <summary>
        /// "APBN Story" / "Cerita APBN" pixel-art-styled title using TMP.
        /// Warm gold text, dark brown shadow, decorative ornament panels above
        /// and below. The user can swap the TMP font asset later.
        /// </summary>
        public static GameObject BuildTitleLogo(Transform parent, string text, Vector2 pos)
        {
            // Pixel-art logo PNG ships at Assets/Resources/APBN/Menu/menu_title_logo.png
            // (4192x1024 wide-aspect wordmark with golden ornaments). When present
            // we render a single sprite Image; otherwise fall back to the
            // procedural TMP+ornament stack so the menu still ships if the art
            // is missing.
            var logoSprite = Resources.Load<Sprite>("APBN/Menu/menu_title_logo");

            var size = new Vector2(900, 220);
            var holder = new GameObject("TitleLogo", typeof(RectTransform));
            holder.transform.SetParent(parent, false);
            var rt = (RectTransform)holder.transform; rt.sizeDelta = size; rt.anchoredPosition = pos;

            if (logoSprite != null)
            {
                var imgGo = new GameObject("LogoImage", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                imgGo.transform.SetParent(holder.transform, false);
                var iRt = (RectTransform)imgGo.transform;
                iRt.sizeDelta = size;
                iRt.anchoredPosition = Vector2.zero;
                var img = imgGo.GetComponent<Image>();
                img.sprite = logoSprite;
                img.type = Image.Type.Simple;
                img.preserveAspect = true;
                img.raycastTarget = false;
                img.color = Color.white;
                return holder;
            }

            Debug.LogWarning("[APBN] menu_title_logo not found at " +
                "Assets/Resources/APBN/Menu/menu_title_logo.png — using procedural title fallback.");

            // Top decorative ornament: gold horizontal bar with center cecek
            Decor(Panel("OrnTopLine", holder.transform, BorderTrim, new Vector2(0,  size.y * 0.5f - 18), new Vector2(size.x * 0.85f, 4)));
            Decor(Panel("OrnTopDot",  holder.transform, CecekGold,  new Vector2(0,  size.y * 0.5f - 18), new Vector2(20, 20)));

            // Drop shadow text (TMP shadow effect would be cleaner, but using
            // a stacked offset label keeps this engine-agnostic)
            var shadow = Label(holder.transform, text, 84, new Vector2(4, -4), new Vector2(size.x, 160), DarkWood);
            shadow.fontStyle = FontStyles.Bold;

            // Main gold title
            var title = Label(holder.transform, text, 84, Vector2.zero, new Vector2(size.x, 160), new Color(1f, 0.82f, 0.34f));
            title.fontStyle = FontStyles.Bold;

            // Bottom decorative ornament
            Decor(Panel("OrnBotLine", holder.transform, BorderTrim, new Vector2(0, -size.y * 0.5f + 18), new Vector2(size.x * 0.85f, 4)));
            Decor(Panel("OrnBotDot",  holder.transform, CecekGold,  new Vector2(0, -size.y * 0.5f + 18), new Vector2(20, 20)));

            return holder;
        }

        public static TMP_Text BuildSubtitle(Transform parent, string text, Vector2 pos)
        {
            var sub = Label(parent, text, 32, pos, new Vector2(940, 70), new Color(1f, 0.86f, 0.52f));
            // 1px down-right drop shadow stand-in
            var shadow = Label(parent, text, 32, pos + new Vector2(2, -2), new Vector2(940, 70), new Color(0.18f, 0.10f, 0.04f, 0.65f));
            shadow.transform.SetSiblingIndex(sub.transform.GetSiblingIndex()); // shadow first
            sub.transform.SetAsLastSibling();
            return sub;
        }

        public static GameObject BuildPressStart(Transform parent, string text, Vector2 pos)
        {
            var go = new GameObject("PressStartPrompt", typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform; rt.sizeDelta = new Vector2(640, 80); rt.anchoredPosition = pos;

            Label(go.transform, text, 32, Vector2.zero, new Vector2(640, 80), WarmCream).fontStyle = FontStyles.Bold;

            // small downward arrow indicator to the right of the text
            var arrowBase = new Vector2(220, 0);
            for (int i = 0; i < 5; i++)
            {
                int width = 18 - i * 4;
                if (width <= 0) break;
                Decor(Panel("Arrow", go.transform, WarmCream, arrowBase + new Vector2(0, 6 - i * 3), new Vector2(width, 3)));
            }
            // animated pulse can be added at runtime by attaching a CanvasGroup + tween
            go.AddComponent<CanvasGroup>();
            return go;
        }

        // ===== Section 8: Transition / fade =================================

        public static GameObject BuildChapterTitleCard(Transform parent, Vector2 pos, out TMP_Text titleText, out TMP_Text chapterIdText, out TMP_Text rahajengText)
        {
            var size = new Vector2(960, 540);
            var card = Panel("TitleCard", parent, new Color(0.10f, 0.06f, 0.03f, 0.92f), pos, size);
            card.AddComponent<CanvasGroup>();
            // Decor MUST be parented to the card itself, otherwise hiding the
            // card via SetActive(false) leaves orphan border/frame floating.
            OrnateBorder(card.transform, Vector2.zero, size, thickness: 5f);
            // inner cream frame line
            Decor(Panel("InnerFrame", card.transform, new Color(0.96f, 0.92f, 0.82f, 0.10f),
                Vector2.zero, size - new Vector2(40, 40)));

            chapterIdText = Label(card.transform, "Chapter 0", 38, new Vector2(0, 180), new Vector2(820, 70),
                new Color(1f, 0.82f, 0.34f));
            chapterIdText.fontStyle = FontStyles.Bold;

            titleText = Label(card.transform, "Chapter Title", 56, new Vector2(0, 60), new Vector2(840, 130),
                new Color(1f, 0.92f, 0.72f));
            titleText.fontStyle = FontStyles.Bold;

            // simple frangipani petal silhouette in bottom-right corner
            var petalAnchor = new Vector2(size.x * 0.5f - 60, -size.y * 0.5f + 60);
            var petalC = new Color(1f, 0.82f, 0.42f, 0.55f);
            Decor(Panel("Petal1", card.transform, petalC, petalAnchor + new Vector2(0,  6), new Vector2(22, 12)));
            Decor(Panel("Petal2", card.transform, petalC, petalAnchor + new Vector2(0, -6), new Vector2(22, 12)));
            Decor(Panel("Petal3", card.transform, new Color(1f, 0.78f, 0.28f, 0.7f), petalAnchor, new Vector2(8, 8)));

            rahajengText = Label(card.transform, "Rahajeng Rawuh", 34, new Vector2(0, -160), new Vector2(700, 70),
                new Color(1f, 0.86f, 0.38f));

            return card;
        }

        /// <summary>
        /// Full-screen fade overlay. Returns the CanvasGroup so the runtime
        /// can tween alpha. Solid dark warm-brown matches the SNES feel.
        /// </summary>
        public static CanvasGroup BuildFadeOverlay(Transform parent, Vector2 sceneSize)
        {
            var go = Panel("FadeOverlay", parent, new Color(0.05f, 0.03f, 0.02f, 1f), Vector2.zero, sceneSize);
            var cg = go.AddComponent<CanvasGroup>();
            cg.alpha = 0f;
            cg.blocksRaycasts = false;
            // optional textured fade variant: subtle diamond pattern dots at low opacity
            float pat = 0.06f;
            int rows = 8, cols = 5;
            for (int r = 0; r < rows; r++)
                for (int c = 0; c < cols; c++)
                {
                    float x = -sceneSize.x * 0.4f + c * (sceneSize.x * 0.8f / (cols - 1));
                    float y = -sceneSize.y * 0.4f + r * (sceneSize.y * 0.8f / (rows - 1));
                    Decor(Panel("FadeMotif", go.transform, new Color(Terracotta.r, Terracotta.g, Terracotta.b, pat),
                        new Vector2(x, y), new Vector2(12, 12)));
                }
            go.transform.SetAsLastSibling();
            return cg;
        }

        // ===== Section 10: HUD top bar + settings icon ======================

        public class HudTopBarRefs
        {
            public GameObject root;
            public TMP_Text chapterText;
            public TMP_Text loveMeterText;
            public Button settingsButton;
            public Button pauseButton;
        }

        /// <summary>
        /// Thin top HUD: chapter id (left), thin segmented progress strip
        /// (center), love meter slot (right). At 1080x1920 base, the bar is
        /// 1080x100 — large enough for thumb readability while still feeling
        /// unobtrusive per the spec.
        /// </summary>
        public static HudTopBarRefs BuildHudTopBar(Transform parent, float canvasWidth, float topY)
        {
            var size = new Vector2(canvasWidth - 40, 100);
            var bar = Panel("HudTopBar", parent, new Color(0.10f, 0.06f, 0.03f, 0.85f), new Vector2(0, topY), size);
            OrnateBorder(parent, new Vector2(0, topY), size, thickness: 3f);

            // chapter id (left)
            var chapter = Label(bar.transform, "Ch. 0/12", 30, new Vector2(-size.x * 0.5f + 130, 0),
                new Vector2(220, 70), new Color(1f, 0.88f, 0.58f), TextAlignmentOptions.Left);
            chapter.fontStyle = FontStyles.Bold;

            // segmented progress strip (12 dots)
            int seg = 12;
            float stripW = size.x * 0.45f;
            for (int i = 0; i < seg; i++)
            {
                float x = -stripW * 0.5f + i * (stripW / (seg - 1));
                Decor(Panel($"Seg{i}", bar.transform, new Color(BorderTrim.r, BorderTrim.g, BorderTrim.b, 0.5f),
                    new Vector2(x, -2), new Vector2(14, 14)));
            }

            // love meter slot (right) — text label only; flower icon comes from PNG
            var love = Label(bar.transform, "Ayu --", 26, new Vector2(size.x * 0.5f - 180, 0),
                new Vector2(280, 70), new Color(1f, 0.78f, 0.82f), TextAlignmentOptions.Right);

            // pause + settings icon buttons (right edge)
            var pausePos    = new Vector2(size.x * 0.5f - 50, 0);
            var pause = Panel("PauseButton", bar.transform, AmberGold, pausePos, new Vector2(72, 72));
            pause.AddComponent<Button>();
            // II glyph
            Decor(Panel("PauseBarL", pause.transform, DarkWood, new Vector2(-10, 0), new Vector2(8, 32)));
            Decor(Panel("PauseBarR", pause.transform, DarkWood, new Vector2( 10, 0), new Vector2(8, 32)));

            return new HudTopBarRefs
            {
                root = bar,
                chapterText = chapter,
                loveMeterText = love,
                settingsButton = null,
                pauseButton = pause.GetComponent<Button>(),
            };
        }

        /// <summary>
        /// Geometric "gear" stand-in for settings icon. 24x24 spec scaled up
        /// for 1080x1920 base. When the user provides a real PNG we just swap
        /// this Image's sprite.
        /// </summary>
        public static GameObject BuildSettingsIcon(Transform parent, Vector2 pos, float size = 64f)
        {
            var holder = Panel("SettingsIcon", parent, new Color(0f, 0f, 0f, 0.55f), pos, new Vector2(size, size));
            holder.AddComponent<Button>();
            // 3-spoke gear stub: 3 small bars rotated approximately
            float r = size * 0.35f;
            Decor(Panel("Spoke0", holder.transform, AmberGold, new Vector2(0,  r), new Vector2(8, 16)));
            Decor(Panel("Spoke1", holder.transform, AmberGold, new Vector2( r, -r * 0.5f), new Vector2(16, 8)));
            Decor(Panel("Spoke2", holder.transform, AmberGold, new Vector2(-r, -r * 0.5f), new Vector2(16, 8)));
            Decor(Panel("Hub",    holder.transform, AmberGold, Vector2.zero, new Vector2(size * 0.45f, size * 0.45f)));
            Decor(Panel("HubInner", holder.transform, DarkWood, Vector2.zero, new Vector2(size * 0.20f, size * 0.20f)));
            return holder;
        }
    }
}
