using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace APBN
{
    [RequireComponent(typeof(Image))]
    public class SlotGlow : MonoBehaviour
    {
        private Image img;
        private Color baseColor;
        private Coroutine pulseRoutine;

        private void Awake()
        {
            img = GetComponent<Image>();
            baseColor = img.color;
        }

        public void OnDragEnter()
        {
            if (pulseRoutine != null) StopCoroutine(pulseRoutine);
            pulseRoutine = StartCoroutine(PulseTo(Color.white, 0.12f));
        }

        public void OnDragExit()
        {
            if (pulseRoutine != null) StopCoroutine(pulseRoutine);
            pulseRoutine = StartCoroutine(PulseTo(baseColor, 0.15f));
        }

        private IEnumerator PulseTo(Color target, float duration)
        {
            var start = img.color;
            var t = 0f;
            while (t < duration)
            {
                t += Time.deltaTime;
                img.color = Color.Lerp(start, target, t / duration);
                yield return null;
            }
            img.color = target;
        }
    }
}
