using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PopUp_OutOff : Dialog
{
    [SerializeField] private UIButton btnContinue;
    [SerializeField] private UIButton btnClose;
    [SerializeField] private CanvasGroup canvasGroup;

    private void Start()
    {
        btnContinue.SetUpEvent(OnContinue);
        btnClose.SetUpEvent(OnHide);
    }

    public void CallStart()
    {
        canvasGroup.alpha = 0.0f;

        canvasGroup.DOFade(1, 0.25f).OnComplete(() =>
        {

        });
    }

    public void OnContinue()
    {
        LevelControl.Instance.PeningGame = false;
        LevelControl.Instance.GamePlaying = true;
        GameControl.Instance.isGamePlay = true;
       
        LevelControl.Instance.ContinueGame();
    }

    public void OnHide()
    {

        DialogManager.Instance.CloseDialog<PopUp_OutOff>();
        Dialog dialog = DialogManager.Instance.OpenDialog<Popup_heart>(null, null);
        ((Popup_heart)dialog).CallStart(HeartType.Lose);
    }

}
