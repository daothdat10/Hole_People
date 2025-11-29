using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PopUp_BuyBooster : Dialog
{
    public UIButton btnBuy;
    public UIButton btnClose;
    [SerializeField] private Image imgBooster;
    [SerializeField] private Image imgBtn;
    [SerializeField] private Material marGrey;
    [SerializeField] private List<Sprite> listSprite;
    private BoosterType boosterType;

    private void Start()
    {
        Module.Event_NoticeCoin += OnChangeCoin;
        btnBuy.SetUpEvent(BuyBooster);
        btnClose.SetUpEvent(OnHide);
    }

    public void CallStart(BoosterType boosterType)
    {
        LevelControl.Instance.PeningGame = true;
        LevelControl.Instance.GamePlaying = false;
        GameControl.Instance.isGamePlay = false;

        this.boosterType = boosterType;
        if (boosterType == BoosterType.Wait)
        {
            imgBooster.sprite = listSprite[(int)boosterType];
            imgBtn.material = GameConfig.Data.Coin > GameManager.Instance.AddWait ? null : marGrey;


        }
        else if (boosterType == BoosterType.Suck)
        {
            imgBooster.sprite = listSprite[(int)boosterType];
            imgBtn.material = GameConfig.Data.Coin > GameManager.Instance.Suck ? null : marGrey;

        }
        else if (boosterType == BoosterType.UFO)
        {
            imgBooster.sprite = listSprite[(int)boosterType];
            imgBtn.material = GameConfig.Data.Coin > GameManager.Instance.UFO ? null : marGrey;

        }
    }
    private void OnHide()
    {
        LevelControl.Instance.PeningGame = false;
        LevelControl.Instance.GamePlaying = true;
        GameControl.Instance.isGamePlay = true;
        Module.Event_NoticeCoin -= OnChangeCoin;
        DialogManager.Instance.CloseDialog<PopUp_BuyBooster>();
    }
    public void BuyBooster()
    {
        if (imgBtn.material == marGrey)
            return;

        OnChangeCoin();
        UIControl.Instance.ActionShowBooster(boosterType, true);
     
        OnHide();
    }


    public void OnChangeCoin()
    {
        if (boosterType == BoosterType.Wait)
        {
            GameConfig.Data.Coin -= GameManager.Instance.AddWait;
            GameConfig.Data.WaitCount += 3;
        }
        if (boosterType == BoosterType.Suck)
        {
            GameConfig.Data.Coin -= GameManager.Instance.Suck;
            GameConfig.Data.SuckCount += 3;
        }
        if (boosterType == BoosterType.UFO)
        {
            GameConfig.Data.Coin -= GameManager.Instance.UFO;
            GameConfig.Data.UFOCount += 3;
        }
    }

}
