using System.Collections;
using UnityEngine;

namespace APBN
{
    [RequireComponent(typeof(CanvasGroup))]
    public class SmoothPanel : MonoBehaviour
    {
        [SerializeField] private float duration = 0.18f;
        private CanvasGroup group;
        private void Awake() => group = GetComponent<CanvasGroup>();
        public void Show()
        {
            gameObject.SetActive(true);
            StopAllCoroutines();
            StartCoroutine(Fade(1f));
        }
        public void Hide()
        {
            StopAllCoroutines();
            StartCoroutine(Fade(0f, true));
        }
        private IEnumerator Fade(float target, bool disable=false)
        {
            var start = group.alpha;
            var t = 0f;
            while (t < duration)
            {
                t += Time.deltaTime;
                group.alpha = Mathf.Lerp(start, target, t / duration);
                yield return null;
            }
            group.alpha = target;
            group.blocksRaycasts = target > 0.5f;
            if (disable) gameObject.SetActive(false);
        }
    }
}
