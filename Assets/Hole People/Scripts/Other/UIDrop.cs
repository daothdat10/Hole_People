using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(CanvasGroup))]
public class UIDrop : MonoBehaviour, IDropHandler
{
    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag != null)
        {
            eventDrop?.Invoke(eventData.pointerDrag.gameObject);
            if (eventData.pointerDrag.GetComponent<UIDrag>() != null)
            {
                eventData.pointerDrag.GetComponent<UIDrag>().CallOnDrop(gameObject);
            }
        }
    }

    private Action<GameObject> eventDrop;
    public void SetUpEventDrop(Action<GameObject> _eventDrop)
    {
        eventDrop = _eventDrop;
    }
}
