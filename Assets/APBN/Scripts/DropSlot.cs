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
            var puzzle = FindFirstObjectByType<PuzzleController>();
            if (item == null) return;
            if (item.itemId != expectedId)
            {
                puzzle?.ShowFeedback("Coba lagi. Dengarkan petunjuk Ayu pelan-pelan.");
                return;
            }

            puzzle?.ShowFeedback("Becik. Itu tempat yang tepat.");
            GetComponent<SlotHint>()?.Show();
            item.LockTo(transform as RectTransform);
            IsFilled = true;
            FindFirstObjectByType<PuzzleController>()?.CheckComplete();
        }
    }
}
