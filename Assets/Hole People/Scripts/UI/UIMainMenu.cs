using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIMainMenu : MonoBehaviour
{
    public static UIMainMenu Instance;

    [SerializeField] private UIButton btnPlay;
    [SerializeField] private UIButton btnShop;
    [SerializeField] private UIButton btnSetting;
    [SerializeField] private RectTransform rectContent;

    [SerializeField] private List<LevelManager> levelManager;
    private int totalLevel;
    public LevelUIData levelUIData;

    [SerializeField] private Text numHeart;
    [SerializeField] private Text timeHeart;
    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        btnPlay.SetUpEvent(PlayGame);

    }

    public void CallStart()
    {

        gameObject.SetActive(true);
        HeartControl.Intance.OnHeartChanged += NumHeart;
        HeartControl.Intance.OnTimerTick += TimeHeart;
        Init();
        UpdateLevel();
        NumHeart();
        TimeHeart();
        
        
    }

    public void NumHeart()
    {
        numHeart.text = string.Concat(HeartControl.Intance.GetHeart());
    }

    public void TimeHeart()
    {
        timeHeart.text = string.Concat(HeartControl.Intance.GetTime());
    }

    public void OnHide()
    {
        gameObject.SetActive(false);
        HeartControl.Intance.OnHeartChanged -= NumHeart;
        HeartControl.Intance.OnTimerTick -= TimeHeart;
    }

    private void Init()
    {
        totalLevel = levelUIData != null ? levelUIData.Data.Count : 100;

        rectContent.sizeDelta = new Vector2(rectContent.sizeDelta.x, rectContent.sizeDelta.y);
    }
    public void UpdateLevel()
    {

        float startY = 350;
        int levelCurrent = GameConfig.Data.CurrentLevel;

        for (int i = 0; i < levelManager.Count; i++)
        {
            int levelIndex = levelCurrent + i;

            if (levelIndex >= 0 && levelIndex < totalLevel)
            {
                levelManager[i].gameObject.SetActive(true);

                RectTransform rect = levelManager[i].GetRect();

               
                
                    rect.anchoredPosition = new Vector2(rect.anchoredPosition.x, startY * i - 1350f);
                

                levelManager[i].CallStart(levelIndex);
            }
            else
            {
                levelManager[i].gameObject.SetActive(false);
            }
        }

    }

    public void PlayGame()
    {
        GameControl.Instance.NextLevel();
    }
}
