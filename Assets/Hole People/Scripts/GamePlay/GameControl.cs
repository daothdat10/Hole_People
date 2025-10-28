using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class GameControl : Singleton<GameControl>
{
    public bool isGamePlay { get; set; }
    public void CallStart()
    {

    }

    public void GoToHome()
    {
        Popup_LoadScene.Instance.CallStart(LoadSceneType.OutHome);
        Popup_LoadScene.Instance.eventShowDone = () =>
        {
            UIControl.Instance.OnHide();
            UIMainMenu.Instance.CallStart();
            LevelControl.Instance.OnHide();
            Popup_LoadScene.Instance.IsDone = true;
        };
    }

    public void NextLevel()
    {
        Popup_LoadScene.Instance.CallStart(LoadSceneType.LoadLevel);
        Popup_LoadScene.Instance.eventShowDone = () =>
        {
            UIControl.Instance.CallStart();
            UIMainMenu.Instance.OnHide();
            LevelControl.Instance.CallStart(GameConfig.Data.CurrentLevel, () => { Popup_LoadScene.Instance.IsDone = true; });
        };
    }

    public void Retry()
    {
        Popup_LoadScene.Instance.CallStart(LoadSceneType.LoadLevel);
        Popup_LoadScene.Instance.eventShowDone = () =>
        {
            UIControl.Instance.CallStart();
            UIMainMenu.Instance.OnHide();
            LevelControl.Instance.CallStart(GameConfig.Data.CurrentLevel, () => { Popup_LoadScene.Instance.IsDone = true; });
        };
    }
}
