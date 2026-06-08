using UnityEngine;
using UnityEngine.EventSystems;

namespace APBN
{
    public class DropSlot : MonoBehaviour, IDropHandler
    {
        public string expectedId;
        public bool IsFilled { get; private set; }

        public void OnDrop(PointerEventData eventData)
        {
            if (IsFilled) return;
            var item = eventData.pointerDrag?.GetComponent<DraggableItem>();
            if (item == null || item.itemId != expectedId) return;

            item.LockTo(transform as RectTransform);
            IsFilled = true;
            FindFirstObjectByType<PuzzleController>()?.CheckComplete();
        }
    }
}
