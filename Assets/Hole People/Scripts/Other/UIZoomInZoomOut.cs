using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

[RequireComponent(typeof(CanvasGroup))]
public class UIZoomInZoomOut : MonoBehaviour, IPointerDownHandler, IBeginDragHandler, IEndDragHandler, IDragHandler
{
    [SerializeField] private Canvas canvas;

    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;
    [SerializeField] private float min, max;
    [SerializeField] private Image img;
    private float dX;
    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
    }

    private void Start()
    {
        dX = rectTransform.anchoredPosition.x;
    }

    public void SetCanvas(Canvas _canvas)
    {
        canvas = _canvas;
        if (img != null)
        {
            img.color = ColorsGame.colWhite05;
            canvasGroup.alpha = 0.5f;
        }
        IsTouch = false;
    }

    private bool IsTouch;

    public void OnPointerDown(PointerEventData eventData)
    {
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        canvasGroup.alpha = 1f;
        canvasGroup.blocksRaycasts = false;
        if (img != null)
        {
            img.color = Color.white;
        }
        IsTouch = true;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.alpha = 0.5f;
        canvasGroup.blocksRaycasts = true;
        if (img != null)
        {
            img.color = ColorsGame.colWhite05;
        }
        IsTouch = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (canvas == null) Debug.LogError("Canvas Null: Please Call Method SetCanvas");
        else
        {
            rectTransform.anchoredPosition += eventData.delta / canvas.scaleFactor;
            rectTransform.anchoredPosition = Module.ReturnVector2(dX, Mathf.Clamp(rectTransform.anchoredPosition.y, min, max));
            eventChangeHandle?.Invoke(GetProgress());
        }
    }

    public float GetProgress()
    {
        return (rectTransform.anchoredPosition.y - min) / (max - min);
    }

    public void SetProgress(float progress)
    {
        rectTransform.anchoredPosition = Module.ReturnVector2(dX, min + (max - min) * progress);
    }

    public System.Action<float> eventChangeHandle;

    public bool CheckTouch()
    {
        return IsTouch;
    }
}
