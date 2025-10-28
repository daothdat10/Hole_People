
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.Events;

public class UIHandle : MonoBehaviour, IPointerUpHandler, IPointerDownHandler, IPointerClickHandler
{
    private Transform parent;

    public RectTransform rectTransform
    {
        get { return transform.GetComponent<Image>().rectTransform; }
    }

    private void Start()
    {
        parent = this.transform.parent;
    }

    private System.Action eventUp;
    public void OnPointerUp(PointerEventData data)
    {
        eventUp?.Invoke();
        transform.localScale = Vector3.one;
    }

    private System.Action eventDown;
    public void OnPointerDown(PointerEventData data)
    {
        eventDown?.Invoke();
        transform.localScale = Vector3.one * 1.1f;
    }

    public void SetUpEventUp(System.Action _eventUp)
    {
        eventUp = _eventUp;
    }

    public void SetUpEventDown(System.Action _eventDown)
    {
        eventDown = _eventDown;
    }

    private System.Action eventClick;
    public void SetUpEventClick(System.Action _eventClick)
    {
        eventClick = _eventClick;
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        eventClick?.Invoke();
    }
}
