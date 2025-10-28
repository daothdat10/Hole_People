using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

[RequireComponent(typeof(CanvasGroup))]
public class UIScrollHandle : MonoBehaviour, IBeginDragHandler, IEndDragHandler, IDragHandler
{
    public System.Action<float, float> OnMoveDirection;
    public System.Action<float, float> OnMoveVelocityDirection;
    public System.Action OnEventBeginDrag;
    [SerializeField] private Canvas canvas;
    private CanvasGroup canvasGroup;
    private Vector2 direction;
    private void Start()
    {
        canvasGroup = GetComponent<CanvasGroup>();
    }
    public void OnBeginDrag(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = false;
        OnEventBeginDrag?.Invoke();
    }

    public void OnDrag(PointerEventData eventData)
    {
        direction = eventData.delta / canvas.scaleFactor;
        OnMoveDirection?.Invoke(direction.x, direction.y);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        direction = eventData.delta / canvas.scaleFactor;
        canvasGroup.blocksRaycasts = true;
        OnMoveVelocityDirection?.Invoke(direction.x, direction.y);
    }
}
