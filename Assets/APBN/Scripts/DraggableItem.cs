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
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (locked) return;
            rect.anchoredPosition += eventData.delta / canvas.scaleFactor;
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            group.blocksRaycasts = true;
            if (!locked) rect.anchoredPosition = startPos;
        }

        public void LockTo(RectTransform slot)
        {
            locked = true;
            rect.SetParent(slot, false);
            rect.anchoredPosition = Vector2.zero;
            group.blocksRaycasts = true;
        }
    }
}
