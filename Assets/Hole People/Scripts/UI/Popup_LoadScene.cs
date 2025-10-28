using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class Popup_LoadScene : MonoBehaviour
{
    public static Popup_LoadScene Instance;
    [SerializeField] private CanvasGroup canvas;
    //[SerializeField] private Material matEffect;
    private void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
        wait = new WaitUntil(() => IsDone);
        gameObject.SetActive(false);
    }
    public bool IsDone { get; set; } = false;
    public System.Action eventShowDone;
    private LoadSceneType LoadType;
    public void CallStart(LoadSceneType LoadType)
    {
        this.LoadType = LoadType;
        gameObject.SetActive(true);
        IsDone = false;
        StartCoroutine(Loading());
    }
    WaitUntil wait;
    WaitForSeconds waitTime = new WaitForSeconds(1.5f);
    private IEnumerator Loading()
    {
        canvas.alpha = 0;
        canvas.DOFade(1, 0.5f);
        yield return waitTime;
        eventShowDone?.Invoke();
        yield return wait;
        canvas.DOFade(0, 0.5f).OnComplete(OnCompleteMatEffectBrushSize0To18000);
    }

    private void OnCompleteMatEffectBrushSize0To18000()
    {
        gameObject.SetActive(false);
        if (LoadType == LoadSceneType.LoadLevel) LevelControl.Instance.StartGame();
    }
}

public enum LoadSceneType
{
    LoadLevel,
    OutHome
}