using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace APBN
{
    public class CharacterView : MonoBehaviour
    {
        public string characterName;
        [SerializeField] private Image[] images;
        [SerializeField] private float transitionDuration = 0.18f;

        private Coroutine transition;

        private void Awake()
        {
            if (images == null || images.Length == 0) images = GetComponentsInChildren<Image>(true);
        }

        public void SetActiveSpeaker(bool active)
        {
            var targetAlpha = active ? 1f : 0.45f;
            var targetScale = active ? 1.08f : 1f;
            if (!gameObject.activeInHierarchy)
            {
                // can't run a coroutine on an inactive object; apply instantly
                ApplyState(targetAlpha, targetScale);
                return;
            }
            if (transition != null) StopCoroutine(transition);
            transition = StartCoroutine(Transition(targetAlpha, targetScale));
        }

        private IEnumerator Transition(float targetAlpha, float targetScale)
        {
            var startScale = transform.localScale.x;
            var startAlpha = (images != null && images.Length > 0) ? images[0].color.a : targetAlpha;
            float t = 0f;
            while (t < transitionDuration)
            {
                t += Time.deltaTime;
                var k = t / transitionDuration;
                ApplyState(Mathf.Lerp(startAlpha, targetAlpha, k), Mathf.Lerp(startScale, targetScale, k));
                yield return null;
            }
            ApplyState(targetAlpha, targetScale);
            transition = null;
        }

        private void ApplyState(float alpha, float scale)
        {
            transform.localScale = Vector3.one * scale;
            if (images == null) return;
            foreach (var image in images)
            {
                if (image == null) continue;
                var c = image.color;
                c.a = alpha;
                image.color = c;
            }
        }
    }
}
