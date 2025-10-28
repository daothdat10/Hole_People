using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class Popup_Splash : MonoBehaviour
{
    public static Popup_Splash Instance;

    private void Awake()
    {
        Instance = this;
    }
    private System.Action eventDone;
    [SerializeField] private Image imgProcess;
    public void CallStart(float time, System.Action _eventDone)
    {
        imgProcess.fillAmount = 0;
        imgProcess.DOFillAmount(1, time).SetEase(Ease.Linear).SetAutoKill();
        eventDone = _eventDone;
        Invoke(nameof(LoadEvent), time);
    }

    private void LoadEvent()
    {
        eventDone?.Invoke();
        DOVirtual.DelayedCall(1, () => { gameObject.SetActive(false); });
    }
}
