using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

namespace APBN
{
    public class DraggableItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        public string itemId;
        private RectTransform rect;
        private Canvas canvas;
        private CanvasGroup group;
        private Vector2 startPos;
        private bool locked;

        /// <summary>
        /// RectTransform accessor that self-initializes. Album cards are built
        /// while puzzleRoot is still inactive, so Awake() may not have run when
        /// a spawn/animation coroutine first touches the transform. Resolving
        /// lazily here keeps every code path NRE-safe.
        /// </summary>
        private RectTransform Rect => rect != null ? rect : (rect = transform as RectTransform);

        private void Awake()
        {
            rect = transform as RectTransform;
            canvas = GetComponentInParent<Canvas>();
            group = GetComponent<CanvasGroup>() ?? gameObject.AddComponent<CanvasGroup>();
        }

        private CanvasGroup Group => group != null
            ? group
            : (group = GetComponent<CanvasGroup>() ?? gameObject.AddComponent<CanvasGroup>());

        private Canvas Canvas => canvas != null ? canvas : (canvas = GetComponentInParent<Canvas>());

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (locked) return;
            startPos = Rect.anchoredPosition;
            Group.blocksRaycasts = false;
            transform.SetAsLastSibling();   // render above sibling tray items while dragging
            Rect.localScale = Vector3.one * 1.1f;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (locked) return;
            var cv = Canvas;
            float scale = (cv != null && cv.scaleFactor != 0f) ? cv.scaleFactor : 1f;
            Rect.anchoredPosition += eventData.delta / scale;
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            Group.blocksRaycasts = true;
            if (!locked)
            {
                Rect.anchoredPosition = startPos;
                Rect.localScale = Vector3.one;   // settle back if it wasn't dropped on a valid slot
            }
        }

        public void LockTo(RectTransform slot)
        {
            locked = true;
            Rect.SetParent(slot, false);
            Rect.anchoredPosition = Vector2.zero;
            Group.blocksRaycasts = true;
            StartCoroutine(PopIn());
        }

        public IEnumerator PopIn()
        {
            var t = 0f;
            var d = 0.18f;
            while (t < d)
            {
                t += Time.deltaTime;
                var s = 1f + 0.25f * (1f - t / d) * Mathf.Sin(t / d * Mathf.PI);
                Rect.localScale = Vector3.one * s;
                yield return null;
            }
            Rect.localScale = Vector3.one;
        }

        public IEnumerator SpawnBounce()
        {
            Rect.localScale = Vector3.zero;
            var t = 0f;
            var d = 0.28f;
            while (t < d)
            {
                t += Time.deltaTime;
                var v = t / d;
                var s = 1f + 0.3f * (1f - v) * Mathf.Sin(v * Mathf.PI * 2f);
                Rect.localScale = Vector3.one * Mathf.Max(s, 0.01f);
                yield return null;
            }
            Rect.localScale = Vector3.one;
        }

        public IEnumerator Shake()
        {
            for (int i = 0; i < 6; i++)
            {
                var r = (i % 2 == 0 ? 1 : -1) * (6 - i);
                Rect.localRotation = Quaternion.Euler(0, 0, r);
                yield return new WaitForSeconds(0.04f);
            }
            Rect.localRotation = Quaternion.identity;
        }
    }
}
