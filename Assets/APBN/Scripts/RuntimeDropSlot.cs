using UnityEngine;
using UnityEngine.EventSystems;

namespace APBN
{
    public class RuntimeDropSlot : MonoBehaviour, IDropHandler
    {
        private ChapterRuntime runtime;
        private string expectedId;
        private bool filled;

        public void Init(ChapterRuntime runtime, string expectedId)
        {
            this.runtime = runtime;
            this.expectedId = expectedId;
        }

        public void OnDrop(PointerEventData eventData)
        {
            if (filled) return;
            var item = eventData.pointerDrag?.GetComponent<DraggableItem>();
            if (item == null) return;
            if (item.itemId != expectedId)
            {
                runtime.OnWrongDrop(item);
                return;
            }
            GetComponent<SlotHint>()?.Show();
            item.LockTo(transform as RectTransform);
            filled = true;
            runtime.OnCorrectDrop(expectedId);
        }
    }
}
