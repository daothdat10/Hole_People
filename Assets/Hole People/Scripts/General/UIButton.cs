
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.Events;

public class UIButton : MonoBehaviour, IPointerUpHandler, IPointerDownHandler, IPointerClickHandler
{
    private Transform parent;
    [SerializeField] private TypeButton Type;
    public RectTransform rectTransform
    {
        get { return transform.GetComponent<Image>().rectTransform; }
    }

    private void Start()
    {
        parent = this.transform.parent;
        localScale = this.transform.localScale;
        if (localScale.x <= 0.1f) localScale = Vector3.one;
    }

    private Animator animator;

    private Vector3 localScale = Vector3.one;

    public UnityEvent ClickEvent = new UnityEvent();

    public void OnPointerUp(PointerEventData data)
    {
        if (Type == TypeButton.Bubble) transform.localScale = localScale;
    }

    public void OnPointerDown(PointerEventData data)
    {
        if (Type == TypeButton.Bubble) transform.localScale = localScale * 1.1f;
        else if (Type == TypeButton.Animator)
        {
            if (animator == null) animator = GetComponent<Animator>();
            if (animator.GetCurrentAnimatorClipInfo(0)[0].clip.name != "action")
            {
                animator.Play("Base Layer.action");
            }
        }
    }

    public void OnPointerClick(PointerEventData data)
    {
        if (Type != TypeButton.Animator)
        {
            SoundManager.Instance.PlayClickButton();
            ClickEvent.Invoke();
        }
    }

    public void OnClick()
    {
        SoundManager.Instance.PlayClickButton();
        ClickEvent.Invoke();
    }


    public void SetUpEvent(UnityAction action)
    {
        ClickEvent.RemoveAllListeners();
        ClickEvent.AddListener(action);
    }

    public void ReturnParent()
    {
        this.transform.parent = parent;
    }

    public void OnShow()
    {

    }
}

public enum TypeButton
{
    Bubble,
    Lock,
    Animator
}