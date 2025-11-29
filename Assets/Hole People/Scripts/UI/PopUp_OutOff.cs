using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PopUp_OutOff : Dialog
{
    [SerializeField] private UIButton btnContinue;
    [SerializeField] private UIButton btnClose;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private Text txtNumHeart;
    [SerializeField] private Text txtTimeHeart;
    [SerializeField] private Text txtCoin;
    [SerializeField] private Image imgBuyCoin;
    [SerializeField] private Image IconBuyCoin;
    [SerializeField] private Material matGrey;
    [SerializeField] private CanvasGroup canvasBtn;
    private void Start()
    {
        btnContinue.SetUpEvent(OnChangCoin);
        btnClose.SetUpEvent(OnHide);
        
        Module.Event_NoticeCoin += OnChangCoin;
    }

    public void CallStart()
    {
        HeartControl.Intance.OnHeartChanged += NumHeart;
        HeartControl.Intance.OnTimerTick += TimeHeart;
        canvasGroup.alpha = 0.0f;
        canvasBtn.alpha = 0.0f;
        Material mat = GameConfig.Data.Coin >= GameManager.Instance.Lose ? null : matGrey;
        imgBuyCoin.material = mat;
        imgBuyCoin.material = mat;
        txtCoin.text = string.Concat(GameConfig.Data.Coin);
        canvasGroup.DOFade(1, 0.25f).OnComplete(() =>
        {
            NumHeart();
            TimeHeart();
            canvasBtn.DOFade(1, 0.15f);


        });
    }

    public void NumHeart()
    {
        txtNumHeart.text = string.Concat(HeartControl.Intance.GetHeart());
    }
    public void TimeHeart()
    {
        txtTimeHeart.text = string.Concat(HeartControl.Intance.GetTime());
    }

    public void OnChangCoin()
    {
        if (imgBuyCoin.material == matGrey) return;
        int oldCoin = GameConfig.Data.Coin;
        int newCoin = Mathf.Max(0, oldCoin - GameManager.Instance.Lose);

      
        GameConfig.Data.Coin = newCoin;

        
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
            OnContinue();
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
        HeartControl.Intance.OnHeartChanged -= NumHeart;
        HeartControl.Intance.OnTimerTick -= TimeHeart;
        Module.Event_NoticeCoin -= OnChangCoin;
        DialogManager.Instance.CloseDialog<PopUp_OutOff>();
        Dialog dialog = DialogManager.Instance.OpenDialog<Popup_heart>(null, null);
        ((Popup_heart)dialog).CallStart(HeartType.Lose);
    }

}
