using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class PopUp_Claim : Dialog
{
    [SerializeField] private UIButton btnClaim;
    [SerializeField] private Image sprIcon;
    [SerializeField] private List<Sprite> listIcon;
    [SerializeField] private Text txtNameBooster;
    private BoosterType boosterType;

    private void Start()
    {

        btnClaim.SetUpEvent(ClaimBooster);
    }

    public void CallStart(BoosterType boosterType)
    {
        LevelControl.Instance.PauseGame();
        SoundManager.Instance.PlayFx(6);
        this.boosterType = boosterType;
        if (boosterType == BoosterType.Wait) {
            sprIcon.sprite = listIcon[(int)boosterType];
        }
        if(boosterType == BoosterType.Suck)
        {
            sprIcon.sprite = listIcon[(int)boosterType];
        }
        if(boosterType == BoosterType.UFO)
        {
            sprIcon.sprite = listIcon[(int)boosterType];
        }
        sprIcon.SetNativeSize();
    }

    public void OnHide()
    {
        LevelControl.Instance.Continue();
        DialogManager.Instance.CloseDialog<PopUp_Claim>();
       

    }

    public void ClaimBooster()
    {
        OnHide();
        UIControl.Instance.ActionShowBooster(boosterType,false);

    }
}
