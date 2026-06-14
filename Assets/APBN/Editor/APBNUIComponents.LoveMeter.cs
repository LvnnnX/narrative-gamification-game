// ----------------------------------------------------------------------------
// APBNUIComponents.LoveMeter.cs
// "Canang Love Meter" widget at top-right corner of the runtime HUD.
//
// Sprite-based:
//   - Background: love_container.png
//   - Foreground stage: love_stage_1..5.png (big visual swapped at runtime
//     by ChapterRuntime based on Affinity.Ayu)
//   - 5 horizontal pip indicators at bottom: love_stage_on.png /
//     love_stage_off.png, each toggled per stage.
//
// Visibility is controlled at runtime — hidden when Affinity.Ayu == 0,
// visible (with stage = clamp(Affinity.Ayu, 1, 5)) once the player has
// scored at least one successful interaction with Ayu.
// ----------------------------------------------------------------------------

using UnityEngine;
using UnityEngine.UI;

namespace APBN.EditorTools
{
    public static partial class APBNUIComponents
    {
        public class LoveMeterRefs
        {
            public GameObject root;
            public Image containerImage;
            public Image stageImage;
            public Image[] pipImages;     // 5 pips, left to right
        }

        public static LoveMeterRefs BuildLoveContainer(Transform parent, Vector2 pos, Vector2 size)
        {
            var containerSprite = Resources.Load<Sprite>("APBN/UI/love_container");
            var defaultStage    = Resources.Load<Sprite>("APBN/UI/love_stage_1");
            var pipOff          = Resources.Load<Sprite>("APBN/UI/love_stage_off");

            // ---- Root: container sprite ----
            var root = new GameObject("LoveContainer",
                typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            root.transform.SetParent(parent, false);
            var rt = (RectTransform)root.transform;
            rt.sizeDelta = size;
            rt.anchoredPosition = pos;

            var bg = root.GetComponent<Image>();
            if (containerSprite != null)
            {
                bg.sprite = containerSprite;
                bg.type = Image.Type.Simple;
                bg.preserveAspect = false;
                bg.color = Color.white;
                bg.raycastTarget = false;
            }
            else
            {
                bg.color = new Color(0.10f, 0.06f, 0.04f, 0.85f);
                Debug.LogWarning("[APBN] love_container.png not found at " +
                    "Assets/Resources/APBN/UI/love_container.png");
            }

            // ---- Stage sprite (the big flower) — fixed size + position
            // per user spec.
            var stageGo = new GameObject("LoveStage",
                typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            stageGo.transform.SetParent(root.transform, false);
            var sRt = (RectTransform)stageGo.transform;
            sRt.sizeDelta = new Vector2(250f, 125f);
            sRt.anchoredPosition = new Vector2(0f, 10f);

            var stageImg = stageGo.GetComponent<Image>();
            stageImg.sprite = defaultStage;
            stageImg.type = Image.Type.Simple;
            stageImg.preserveAspect = true;
            stageImg.color = Color.white;
            stageImg.raycastTarget = false;
            if (defaultStage == null)
            {
                Debug.LogWarning("[APBN] love_stage_1.png not found at " +
                    "Assets/Resources/APBN/UI/love_stage_1.png");
            }

            // ---- 5 horizontal pip indicators at bottom of container ----
            // Default sprite = OFF; runtime swaps the first N to ON based on
            // Affinity.Ayu (clamped 0..5).
            const int   pipCount   = 5;
            const float pipSize    = 28f;
            const float pipGap     = 10f;
            const float bottomPad  = 24f;     // distance from container bottom edge

            float totalW   = pipCount * pipSize + (pipCount - 1) * pipGap;
            float startX   = -totalW * 0.5f + pipSize * 0.5f;
            float pipY     = -size.y * 0.5f + bottomPad + pipSize * 0.5f;

            var pips = new Image[pipCount];
            for (int i = 0; i < pipCount; i++)
            {
                var pipGo = new GameObject("Pip" + (i + 1),
                    typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                pipGo.transform.SetParent(root.transform, false);
                var pRt = (RectTransform)pipGo.transform;
                pRt.sizeDelta = new Vector2(pipSize, pipSize);
                pRt.anchoredPosition = new Vector2(startX + i * (pipSize + pipGap), pipY);

                var pImg = pipGo.GetComponent<Image>();
                pImg.sprite = pipOff;
                pImg.type = Image.Type.Simple;
                pImg.preserveAspect = true;
                pImg.color = Color.white;
                pImg.raycastTarget = false;
                pips[i] = pImg;
            }
            if (pipOff == null)
            {
                Debug.LogWarning("[APBN] love_stage_off.png not found at " +
                    "Assets/Resources/APBN/UI/love_stage_off.png");
            }

            // Hidden by default — runtime turns it on when Affinity.Ayu > 0.
            root.SetActive(false);

            return new LoveMeterRefs
            {
                root = root,
                containerImage = bg,
                stageImage = stageImg,
                pipImages = pips,
            };
        }
    }
}
