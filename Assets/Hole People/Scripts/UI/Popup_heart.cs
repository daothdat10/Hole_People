using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public enum HeartType
{
    Setting,
    Lose,
        Buy
}
public class Popup_heart : Dialog
{
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private Text txtTitle;
    [SerializeField] private Text txtDescription;
    [SerializeField] private Text txtBtn;
    [SerializeField] private UIButton btnClose;
    [SerializeField] private UIButton btnRetry;
    private void Start()
    {
       
    }

    public void CallStart(HeartType heartType)
    {
        canvasGroup.alpha = 0;
        canvasGroup.DOFade(1, 0.25f).OnComplete(() =>
        {
            if(heartType == HeartType.Setting)
            {
                btnClose.SetUpEvent(BackSetting);
                btnRetry.SetUpEvent(OnHome);
                txtTitle.text = "You will lose 1life!";
                txtBtn.text = "HOME";
                txtDescription.text = "";
               
            }
            if(heartType == HeartType.Lose)
            {
                btnClose.SetUpEvent(OnHome);
                btnRetry.SetUpEvent(OnRetry);
                txtTitle.text = "LEVEL "+(GameConfig.Data.CurrentLevel+1);
                txtBtn.text = "Retry";
                txtDescription.text = "FAILED!";
            }
        });
    }

    public void OnHome()
    {
       GameControl.Instance.GoToHome();
        HeartControl.Intance.UseHeart();
        OnHide();
    }

    public void OnRetry()
    {
        GameControl.Instance.Retry();
        HeartControl.Intance.UseHeart();
        OnHide();
    }
    public void OnHide()
    {
        DialogManager.Instance.CloseDialog<Popup_heart>();
        
    }

    public void BackSetting()
    {
        OnHide();
        Dialog dialog = DialogManager.Instance.OpenDialog<PopUp_Setting>(null,null);
        ((PopUp_Setting)dialog).CallStart();
    }
}
