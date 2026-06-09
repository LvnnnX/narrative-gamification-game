using System.Collections;
using UnityEngine;

namespace APBN
{
    public static class TransitionPolish
    {
        public static void Pulse(GameObject target)
        {
            if (target == null) return;
            var runner = target.GetComponent<TransitionPulseRunner>();
            if (runner == null) runner = target.AddComponent<TransitionPulseRunner>();
            runner.Play();
        }
    }

    public class TransitionPulseRunner : MonoBehaviour
    {
        private Coroutine routine;

        public void Play()
        {
            if (!isActiveAndEnabled || !gameObject.activeInHierarchy) return;
            if (routine != null) StopCoroutine(routine);
            routine = StartCoroutine(PulseRoutine());
        }

        private IEnumerator PulseRoutine()
        {
            var rt = transform as RectTransform;
            if (rt == null) yield break;
            var baseScale = rt.localScale;
            rt.localScale = baseScale * 0.96f;
            float t = 0f;
            while (t < 0.25f)
            {
                t += Time.deltaTime;
                float k = Mathf.SmoothStep(0f, 1f, t / 0.25f);
                rt.localScale = Vector3.Lerp(baseScale * 0.96f, baseScale, k);
                yield return null;
            }
            rt.localScale = baseScale;
            routine = null;
        }
    }
}
