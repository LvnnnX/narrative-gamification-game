// ----------------------------------------------------------------------------
// APBNUIComponents.DialogBox.cs  (Section 2 of vault prompt)
// Sprite-based dialog box. Background is
// Assets/Resources/APBN/UI/dialog_box_sprite.png — pixel-art panel from the
// vault. Text fields (speaker name, body) sit on top of the sprite as
// EMPTY TMP_Text components — runtime fills them at play time.
// ----------------------------------------------------------------------------

using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace APBN.EditorTools
{
    public static partial class APBNUIComponents
    {
        public class DialogBoxRefs
        {
            public GameObject root;
            public TMP_Text speakerText;
            public TMP_Text bodyText;
            public GameObject nextIndicator;
            public RectTransform nameTagRect;
            public GameObject nameBoxRoot;     // toggle this to show/hide the whole name box
        }

        /// <summary>
        /// Sprite-based dialog box. Loads dialog_box_sprite.png as the
        /// background; speaker name + body text are EMPTY TMP_Text overlays
        /// for the runtime to fill.
        /// </summary>
        public static DialogBoxRefs BuildDialogBox(Transform parent, Vector2 pos, Vector2 size)
        {
            var sprite = Resources.Load<Sprite>("APBN/UI/dialog_box_sprite");

            // Root: sprite-backed Image
            var root = new GameObject("DialogBox",
                typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            root.transform.SetParent(parent, false);
            var rt = (RectTransform)root.transform;
            rt.sizeDelta = size;
            rt.anchoredPosition = pos;

            var img = root.GetComponent<Image>();
            if (sprite != null)
            {
                img.sprite = sprite;
                img.type = Image.Type.Simple;
                img.preserveAspect = false;
                img.color = Color.white;
            }
            else
            {
                img.color = new Color(DialogBg.r, DialogBg.g, DialogBg.b, 0.70f);
                Debug.LogWarning("[APBN] dialog_box_sprite not found at " +
                    "Assets/Resources/APBN/UI/dialog_box_sprite.png");
            }

            // ===== Name box (sprite-backed) at top-left ======================
            // Standalone Image with name_box_sprite.png as background. The
            // whole GameObject is toggled on/off by ChapterRuntime depending
            // on whether the current dialog line has a speaker.
            var nameSprite = Resources.Load<Sprite>("APBN/UI/name_box_sprite");

            var nameTagSize = new Vector2(360, 90);
            var nameTagPos  = new Vector2(-350f, 210f);

            var nameBoxGo = new GameObject("NameBox",
                typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            nameBoxGo.transform.SetParent(root.transform, false);
            var nRt = (RectTransform)nameBoxGo.transform;
            nRt.sizeDelta = nameTagSize;
            nRt.anchoredPosition = nameTagPos;

            var nImg = nameBoxGo.GetComponent<Image>();
            if (nameSprite != null)
            {
                nImg.sprite = nameSprite;
                nImg.type = Image.Type.Simple;
                nImg.preserveAspect = false;
                nImg.color = Color.white;
            }
            else
            {
                nImg.color = new Color(0.08f, 0.04f, 0.02f, 0.85f);
                Debug.LogWarning("[APBN] name_box_sprite not found at " +
                    "Assets/Resources/APBN/UI/name_box_sprite.png");
            }

            // EMPTY speaker label positioned per user spec, dark ink color so
            // it reads against the cream sprite of name_box_sprite.png.
            var darkInk = new Color(0.12f, 0.07f, 0.03f);
            var speaker = Label(nameBoxGo.transform, "", 28, new Vector2(9f, -5f),
                nameTagSize - new Vector2(40, 16), darkInk,
                TextAlignmentOptions.Center);
            speaker.fontStyle = FontStyles.Bold;

            // Hidden by default — runtime turns it on when a speaker is set.
            nameBoxGo.SetActive(false);

            // ===== Empty body text area ======================================
            // Sized to fit inside the sprite's text panel area, leaving room
            // for the name plate at the top.
            var bodyAreaSize = new Vector2(size.x - 80, size.y * 0.55f);
            var bodyAreaPos  = new Vector2(0, -size.y * 0.10f);
            var bodyHolder = new GameObject("StoryTextArea", typeof(RectTransform));
            bodyHolder.transform.SetParent(root.transform, false);
            var bRt = (RectTransform)bodyHolder.transform;
            bRt.sizeDelta = bodyAreaSize;
            bRt.anchoredPosition = bodyAreaPos;

            var body = Label(bodyHolder.transform, "", 30, Vector2.zero,
                bodyAreaSize - new Vector2(20, 10), WarmCream,
                TextAlignmentOptions.TopLeft);

            return new DialogBoxRefs
            {
                root = root,
                speakerText = speaker,
                bodyText = body,
                nextIndicator = null,    // sprite has its own ▼ baked in
                nameTagRect = nRt,
                nameBoxRoot = nameBoxGo,
            };
        }

        /// <summary>
        /// Tooltip translation bubble shown above Figure-Out button. Small
        /// cream pill with a downward arrow tail. Empty by default.
        /// </summary>
        public static GameObject BuildTranslationTooltip(Transform parent, Vector2 pos, string hint = "")
        {
            var size = new Vector2(280, 70);
            var bubble = Panel("TranslationTooltip", parent, CardCream, pos, size);
            Bevel(parent, pos, size, thickness: 2f);
            Label(bubble.transform, hint, 24, Vector2.zero, size - new Vector2(20, 10), InkText);
            var tailY = pos.y - size.y * 0.5f - 6f;
            Decor(Panel("TailA", parent, CardCream, new Vector2(pos.x, tailY     ), new Vector2(18, 4)));
            Decor(Panel("TailB", parent, CardCream, new Vector2(pos.x, tailY -  4), new Vector2(12, 4)));
            Decor(Panel("TailC", parent, CardCream, new Vector2(pos.x, tailY -  8), new Vector2(6,  4)));
            bubble.SetActive(false);
            return bubble;
        }
    }
}
