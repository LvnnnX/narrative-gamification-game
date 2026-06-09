using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace APBN
{
    /// <summary>
    /// Adds a quick press/release scale to any UI element. Designed to be attached
    /// at runtime (see ButtonFeel.AttachToAll) so no inspector wiring is needed.
    /// </summary>
    public class ButtonFeel : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        [SerializeField] private float pressedScale = 0.92f;
        [SerializeField] private float duration = 0.08f;

        private RectTransform rect;
        private Button button;
        private Vector3 baseScale = Vector3.one;
        private Coroutine routine;

        private void Awake()
        {
            rect = transform as RectTransform;
            button = GetComponent<Button>();
            if (rect != null) baseScale = rect.localScale;
            if (button != null) button.onClick.AddListener(PlayClick);
        }

        private void OnDestroy()
        {
            if (button != null) button.onClick.RemoveListener(PlayClick);
        }

        private void PlayClick() => SfxBus.Instance?.Click();

        public void OnPointerDown(PointerEventData eventData) => AnimateTo(baseScale * pressedScale);
        public void OnPointerUp(PointerEventData eventData) => AnimateTo(baseScale);
        public void OnPointerExit(PointerEventData eventData) => AnimateTo(baseScale);

        private void AnimateTo(Vector3 target)
        {
            if (rect == null) return;
            if (!gameObject.activeInHierarchy)
            {
                rect.localScale = target;
                return;
            }
            if (routine != null) StopCoroutine(routine);
            routine = StartCoroutine(Scale(target));
        }

        private IEnumerator Scale(Vector3 target)
        {
            var start = rect.localScale;
            float t = 0f;
            while (t < duration)
            {
                t += Time.deltaTime;
                rect.localScale = Vector3.Lerp(start, target, t / duration);
                yield return null;
            }
            rect.localScale = target;
            routine = null;
        }

        /// <summary>Attach a ButtonFeel to every Button under the given root that doesn't already have one.</summary>
        public static void AttachToAll(Transform root)
        {
            if (root == null) return;
            var buttons = root.GetComponentsInChildren<UnityEngine.UI.Button>(true);
            foreach (var b in buttons)
            {
                if (b.GetComponent<ButtonFeel>() == null)
                    b.gameObject.AddComponent<ButtonFeel>();
            }
        }
    }
}
