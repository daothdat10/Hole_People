using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PopUp_BuyHeart : Dialog
{
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private CanvasGroup canvasBtn;
    [SerializeField] private UIButton btnBuy;
    [SerializeField] private UIButton btnClose;
    [SerializeField] private UIButton btnHeartFree;
    [SerializeField] private Image imgBuy;
    [SerializeField] private Image imgClose;
    [SerializeField] private Text txtTimeHearIn;
    [SerializeField] private Text txtTimeHearOut;
    [SerializeField] private Text txtNumHearOut;
    [SerializeField] private Text txtNumHearIn;
    [SerializeField] private Text txtCoin;
    [SerializeField] private Material matGray;


    private void Start()
    {
        Module.Event_NoticeCoin += OnBuy;
        HeartControl.Intance.OnHeartChanged += NumHeart;
        HeartControl.Intance.OnTimerTick += TimeHeart;
        btnBuy.SetUpEvent(OnChangeCoin);
        btnClose.SetUpEvent(OnHide);
    }

    public void CallStart()
    {
        canvasGroup.alpha = 0;
        canvasBtn.alpha = 0;

        imgBuy.material = GameConfig.Data.Coin >= GameManager.Instance.Heart ? null : matGray;

        OnChangeCoin();
        NumHeart();
        TimeHeart();

        canvasGroup.DOFade(1, 0.25f).OnComplete(() =>
        {
            canvasBtn.DOFade(1, 0.25f);
        });


    }
    
    public void NumHeart()
    {
        txtNumHearIn.text = string.Concat(HeartControl.Intance.GetHeart());
        txtNumHearOut.text = string.Concat(HeartControl.Intance.GetHeart());
    }

    public void TimeHeart()
    {
        txtTimeHearIn.text = string.Concat(HeartControl.Intance.GetTime());
        txtTimeHearOut.text = string.Concat(HeartControl.Intance.GetTime());
    }

    public void OnChangeCoin()
    {
        txtCoin.text = string.Concat(GameConfig.Data.Coin);
    }

    public void OnBuy()
    {
        int oldCoin = GameConfig.Data.Coin;
        int newCoin = Mathf.Max(0, oldCoin - GameManager.Instance.Heart);


        GameConfig.Data.Coin = newCoin;

        GameConfig.Data.Heart++;

        int displayCoin = oldCoin;
        DOTween.To(() => displayCoin, x =>
        {
            displayCoin = x;
            txtCoin.text = displayCoin.ToString("N0");
        }, newCoin, 0.6f)
        .SetEase(Ease.OutCubic)
        .OnStart(() =>
        {

            txtCoin.transform.DOPunchScale(Vector3.one * 0.2f, 0.3f, 4, 0.5f);
        }).OnComplete(() =>
        {
            OnHide();
        });
    }

    public void OnHide()
    {
        Module.Event_NoticeCoin -= OnBuy;
        HeartControl.Intance.OnHeartChanged -= NumHeart;
        HeartControl.Intance.OnTimerTick -= TimeHeart;
        DialogManager.Instance.CloseDialog<PopUp_BuyHeart>();
    }
    
}
