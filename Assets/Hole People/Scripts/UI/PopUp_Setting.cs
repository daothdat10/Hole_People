using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PopUp_Setting : Dialog
{
    [SerializeField] private Image imgSound;
    [SerializeField] private List<Sprite> spriteMuteSounds;
    [SerializeField] private Image imgVib;
    [SerializeField] private List<Sprite> spriteMuteVibs;
    [SerializeField] private UIButton btnContinue;
    [SerializeField] private UIButton btnHome;
    [SerializeField] private UIButton btnSound;
    [SerializeField] private UIButton btnVib;
    [SerializeField] private CanvasGroup canvasGroup;

    private void Start()
    {
        btnContinue.SetUpEvent(OnHide);
        btnSound.SetUpEvent(OnSound);
        btnVib.SetUpEvent(OnVib);
        btnHome.SetUpEvent(OnHeart);
    }

    public void CallStart()
    {
        canvasGroup.alpha = 0;
        LevelControl.Instance.PeningGame = true;
        LevelControl.Instance.GamePlaying = false;
        GameControl.Instance.isGamePlay = false;
        canvasGroup.DOFade(1, 0.25f).OnComplete(() =>
        {

            if (GameConfig.Data.VolumeSound)
            {
                imgSound.sprite = spriteMuteSounds[0];
            }
            else
            {
                imgSound.sprite = spriteMuteSounds[1];
            }
            if (GameConfig.Data.VolumeVibration)
            {
                imgVib.sprite = spriteMuteVibs[0];
            }
            else
            {
                imgVib.sprite = spriteMuteVibs[1];
            }
        });

    }

    public void OnSound()
    {
        GameConfig.Data.VolumeSound = !GameConfig.Data.VolumeSound;
        GameConfig.Data.VolumeMusic = !GameConfig.Data.VolumeMusic;
        if (GameConfig.Data.VolumeSound)
        {
            imgSound.sprite = spriteMuteSounds[0];
        }
        else
        {
            imgSound.sprite = spriteMuteSounds[1];
        }
    }

    public void OnVib()
    {
        GameConfig.Data.VolumeVibration = !GameConfig.Data.VolumeVibration;

        if (GameConfig.Data.VolumeVibration)
        {
            imgVib.sprite = spriteMuteVibs[0];
        }
        else
        {
            imgVib.sprite = spriteMuteVibs[1];
        }
    }


    public void OnHide()
    {
        DialogManager.Instance.CloseDialog<PopUp_Setting>();
        LevelControl.Instance.PeningGame = false;
        LevelControl.Instance.GamePlaying = true;
        GameControl.Instance.isGamePlay = true;
    }

    public void OnHeart()
    {

        DialogManager.Instance.CloseDialog<PopUp_Setting>();
        Dialog dialog = DialogManager.Instance.OpenDialog<Popup_heart>(null, null);
        ((Popup_heart)dialog).CallStart(HeartType.Setting);

    }


}
