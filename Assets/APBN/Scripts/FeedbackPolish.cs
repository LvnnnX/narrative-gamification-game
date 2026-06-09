using System.Collections;
using TMPro;
using UnityEngine;

namespace APBN
{
    public static class FeedbackPolish
    {
        public static void Correct(TMP_Text feedbackText)
        {
            Play(feedbackText, true);
        }

        public static void Wrong(TMP_Text feedbackText)
        {
            Play(feedbackText, false);
        }

        private static void Play(TMP_Text feedbackText, bool correct)
        {
            if (feedbackText == null) return;
            var runner = feedbackText.GetComponent<FeedbackPolishRunner>();
            if (runner == null) runner = feedbackText.gameObject.AddComponent<FeedbackPolishRunner>();
            runner.Play(correct);
        }
    }

    public class FeedbackPolishRunner : MonoBehaviour
    {
        private Coroutine routine;

        public void Play(bool correct)
        {
            if (routine != null) StopCoroutine(routine);
            routine = StartCoroutine(correct ? CorrectRoutine() : WrongRoutine());
        }

        private IEnumerator CorrectRoutine()
        {
            var rt = transform as RectTransform;
            if (rt == null) yield break;
            var baseScale = rt.localScale;
            float t = 0f;
            while (t < 0.28f)
            {
                t += Time.deltaTime;
                float k = Mathf.Sin((t / 0.28f) * Mathf.PI);
                rt.localScale = baseScale * (1f + 0.08f * k);
                yield return null;
            }
            rt.localScale = baseScale;
            routine = null;
        }

        private IEnumerator WrongRoutine()
        {
            var rt = transform as RectTransform;
            if (rt == null) yield break;
            var basePos = rt.anchoredPosition;
            float t = 0f;
            while (t < 0.24f)
            {
                t += Time.deltaTime;
                float k = Mathf.Sin(t * 80f) * (1f - t / 0.24f);
                rt.anchoredPosition = basePos + new Vector2(k * 12f, 0f);
                yield return null;
            }
            rt.anchoredPosition = basePos;
            routine = null;
        }
    }
}
