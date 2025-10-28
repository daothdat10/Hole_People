using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIScrollRect : ScrollRect
{
    public override void OnEndDrag(PointerEventData eventData)
    {
        base.OnEndDrag(eventData);
        eventEndDrag?.Invoke();
    }
    public System.Action eventEndDrag;

    public override void OnBeginDrag(PointerEventData eventData)
    {
        base.OnBeginDrag(eventData);
        eventBeginDrag?.Invoke();
    }
    public System.Action eventBeginDrag;

    public override void OnDrag(PointerEventData eventData)
    {
        base.OnDrag(eventData);
        eventDrag?.Invoke();
    }
    public System.Action eventDrag;
}
