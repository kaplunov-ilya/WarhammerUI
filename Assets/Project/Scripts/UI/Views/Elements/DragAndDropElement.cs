using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UI.Views.Elements
{
    public abstract class DragAndDropElement : MonoBehaviour,
                                             IBeginDragHandler,
                                             IEndDragHandler,
                                             IDragHandler,
                                             IPointerEnterHandler,
                                             IPointerExitHandler
    {
        
        protected event Action<DragAndDropElement, PointerEventData> OnStartDrag;
        protected event Action<PointerEventData> OnDragNow;
        protected event Action OnFinalDrag;
        
        protected event Action End;
        
        public void SetActions(Action<DragAndDropElement, PointerEventData> start, 
                               Action<PointerEventData> drag, 
                               Action endDrag,
                               Action end)
        {
            OnStartDrag = start;
            OnDragNow = drag;
            OnFinalDrag = endDrag;
            End = end;
        }
        
        public void OnBeginDrag(PointerEventData eventData)
        {
            OnStartDrag?.Invoke(this, eventData);
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            OnFinalDrag?.Invoke();
        }

        public void OnDrag(PointerEventData eventData)
        {
            OnDragNow?.Invoke(eventData);
        }

        public abstract void OnPointerEnter(PointerEventData eventData);

        public virtual void OnPointerExit(PointerEventData eventData)
        {
            End?.Invoke();
        }
    }
}