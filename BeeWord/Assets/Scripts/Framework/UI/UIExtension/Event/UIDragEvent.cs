using UnityEngine.EventSystems;

namespace SP.Framework
{
    public class UIDragEvent : UITouchEvent, IDragHandler
    {
        public void OnDrag(PointerEventData eventData)
        {
            if (!enable)
            {
                return;
            }
            if (currentPointerId != eventData.pointerId)
            {
                return;
            }
            callback?.Invoke(UITouchEventType.Drag, eventData.position.x, eventData.position.y);
        }        
    }
}
