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

        private void Awake()
        {
            rect = transform as RectTransform;
            canvas = GetComponentInParent<Canvas>();
            group = GetComponent<CanvasGroup>() ?? gameObject.AddComponent<CanvasGroup>();
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (locked) return;
            startPos = rect.anchoredPosition;
            group.blocksRaycasts = false;
            transform.SetAsLastSibling();   // render above sibling tray items while dragging
            rect.localScale = Vector3.one * 1.1f;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (locked) return;
            rect.anchoredPosition += eventData.delta / canvas.scaleFactor;
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            group.blocksRaycasts = true;
            if (!locked)
            {
                rect.anchoredPosition = startPos;
                rect.localScale = Vector3.one;   // settle back if it wasn't dropped on a valid slot
            }
        }

        public void LockTo(RectTransform slot)
        {
            locked = true;
            rect.SetParent(slot, false);
            rect.anchoredPosition = Vector2.zero;
            group.blocksRaycasts = true;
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
                rect.localScale = Vector3.one * s;
                yield return null;
            }
            rect.localScale = Vector3.one;
        }

        public IEnumerator SpawnBounce()
        {
            rect.localScale = Vector3.zero;
            var t = 0f;
            var d = 0.28f;
            while (t < d)
            {
                t += Time.deltaTime;
                var v = t / d;
                var s = 1f + 0.3f * (1f - v) * Mathf.Sin(v * Mathf.PI * 2f);
                rect.localScale = Vector3.one * Mathf.Max(s, 0.01f);
                yield return null;
            }
            rect.localScale = Vector3.one;
        }

        public IEnumerator Shake()
        {
            for (int i = 0; i < 6; i++)
            {
                var r = (i % 2 == 0 ? 1 : -1) * (6 - i);
                rect.localRotation = Quaternion.Euler(0, 0, r);
                yield return new WaitForSeconds(0.04f);
            }
            rect.localRotation = Quaternion.identity;
        }
    }
}
