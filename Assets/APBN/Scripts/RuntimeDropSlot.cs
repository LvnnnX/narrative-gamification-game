using UnityEngine;
using UnityEngine.EventSystems;

namespace APBN
{
    public class RuntimeDropSlot : MonoBehaviour, IDropHandler, IPointerEnterHandler, IPointerExitHandler
    {
        private ChapterRuntime runtime;
        private string expectedId;
        private bool filled;
        private SlotGlow glow;

        public void Init(ChapterRuntime runtime, string expectedId)
        {
            this.runtime = runtime;
            this.expectedId = expectedId;
            glow = GetComponent<SlotGlow>();
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (!filled) glow?.OnDragEnter();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (!filled) glow?.OnDragExit();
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
