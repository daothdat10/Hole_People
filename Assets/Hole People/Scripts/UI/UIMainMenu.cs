using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIMainMenu : MonoBehaviour
{
    public static UIMainMenu Instance;

    [SerializeField] private UIButton btnPlay;
    [SerializeField] private UIButton btnShop;
    [SerializeField] private UIButton btnHome;
    [SerializeField] private UIButton btnSetting;
    [SerializeField] private UIButton btnSoundSetting;
    [SerializeField] private UIButton btnSoundVib;
    [SerializeField] private RectTransform rectContent;

    [SerializeField] private List<LevelManager> levelManager;
    private int totalLevel;
    public LevelUIData levelUIData;

    [SerializeField] private Text numHeart;
    [SerializeField] private Text timeHeart;
    [SerializeField] private Text txtCoin;
    [SerializeField] private Animator anim;
    [SerializeField] private Transform stickman;

    [SerializeField] private RectTransform iconHome;
    [SerializeField] private RectTransform bgIconHome;
    [SerializeField] private RectTransform iconSetting;
    [SerializeField] private RectTransform bgIconSetting;
    [SerializeField] private RectTransform iconShop;
    [SerializeField] private RectTransform bgIconShop;

    [SerializeField] private Image imgSoundSetting;
    [SerializeField] private RectTransform iconSoundSetting;

    [SerializeField] private Image imgVibSetting;
    [SerializeField] private RectTransform iconVibSetting;

    [SerializeField] private RectTransform levelUI;
    [SerializeField] private RectTransform UISetting;
    [SerializeField] private Transform lvMap;
    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        btnPlay.SetUpEvent(PlayGame);
        btnHome.SetUpEvent(OnHome);
        btnSetting.SetUpEvent(OnSetting);
        btnShop.SetUpEvent(OnShop); 
        btnSoundSetting.SetUpEvent(OnSoundSetting);
        btnSoundVib.SetUpEvent(OnVibSetting);
        Module.Event_NoticeCoin += OnChangeCoin;
        

    }

    public void CallStart()
    {
        if (GameConfig.Data.VolumeSound)
        {
            imgSoundSetting.fillAmount = 1;
            iconSoundSetting.anchorMin = new Vector2(1f, iconSoundSetting.anchorMin.y);
            iconSoundSetting.anchorMax = new Vector2(1f, iconSoundSetting.anchorMax.y);
            iconSoundSetting.anchoredPosition = new Vector3(-50f,0,0);

        }
        else
        {
            imgSoundSetting.fillAmount = 0;
            iconSoundSetting.anchorMin = new Vector2(0f, iconSoundSetting.anchorMin.y);
            iconSoundSetting.anchorMax = new Vector2(0f, iconSoundSetting.anchorMax.y);
        }
        if (GameConfig.Data.VolumeVibration)
        {
            imgVibSetting.fillAmount = 1;
            iconVibSetting.anchorMin = new Vector2(1f, iconSoundSetting.anchorMin.y);
            iconVibSetting.anchorMax = new Vector2(1f, iconSoundSetting.anchorMax.y);
            iconVibSetting.anchoredPosition = new Vector3(-50f, 0, 0);
        }
        else
        {
            imgVibSetting.fillAmount = 0;
            iconVibSetting.anchorMin = new Vector2(0f, iconSoundSetting.anchorMin.y);
            iconVibSetting.anchorMax = new Vector2(0f, iconSoundSetting.anchorMax.y);
            iconVibSetting.anchoredPosition = new Vector3(50f, 0, 0);
        }
        levelUI.gameObject.SetActive(true);
        UISetting.gameObject.SetActive(false);
        HeartControl.Intance.OnHeartChanged += NumHeart;
        HeartControl.Intance.OnTimerTick += TimeHeart;
        iconHome.anchoredPosition = new Vector3(0, 70f, 0);
        bgIconHome.gameObject.SetActive(true);
        iconSetting.anchoredPosition = Vector3.zero;
        bgIconSetting.gameObject.SetActive(false);
        iconShop.anchoredPosition = Vector3.zero;
        bgIconShop.gameObject.SetActive(false);

        lvMap.gameObject.SetActive(true);
        gameObject.SetActive(true);
        Init();
        UpdateLevel();
        NumHeart();
        TimeHeart();
        OnChangeCoin();
        stickman.transform.localPosition = Module.ReturnVector3(0.216f, -1.44f, 0);

    }

    public void OnChangeCoin()
    {
        txtCoin.text = string.Concat(GameConfig.Data.Coin);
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

        lvMap.gameObject.SetActive(false);
        HeartControl.Intance.OnHeartChanged -= NumHeart;
        HeartControl.Intance.OnTimerTick -= TimeHeart;
        Module.Event_NoticeCoin -= OnChangeCoin;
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

    public void OnHome()
    {
        if (!bgIconHome.gameObject.activeInHierarchy)
        {
            levelUI.gameObject.SetActive(true);

            UISetting.gameObject.SetActive(false);
            iconHome.DOAnchorPos(new Vector3(0, 70f, 0),0.25f).SetEase(Ease.InOutSine);
            bgIconHome.gameObject.SetActive(true);
            iconSetting.DOAnchorPos(Vector3.zero, 0.25f).SetEase(Ease.InOutSine);
            bgIconSetting.gameObject.SetActive(false);
            iconShop.DOAnchorPos(Vector3.zero, 0.25f).SetEase(Ease.InOutSine);
            bgIconShop.gameObject.SetActive(false);
        }
    }

    public void OnSetting()
    {
        if (!bgIconSetting.gameObject.activeInHierarchy)
        {
            levelUI.gameObject.SetActive(false);

            UISetting.gameObject.SetActive(true);
            iconSetting.DOAnchorPos(new Vector3(0, 70f, 0), 0.25f).SetEase(Ease.InOutSine);
            bgIconSetting.gameObject.SetActive(true);
            iconHome.DOAnchorPos(Vector3.zero, 0.25f).SetEase(Ease.InOutSine);
            bgIconHome.gameObject.SetActive(false);
            iconShop.DOAnchorPos(Vector3.zero, 0.25f).SetEase(Ease.InOutSine);
            bgIconShop.gameObject.SetActive(false);
        }
    }

    public void OnShop()
    {
        if (!bgIconShop.gameObject.activeInHierarchy)
        {
            iconShop.DOAnchorPos(new Vector3(0, 70f, 0), 0.25f).SetEase(Ease.InOutSine);
            bgIconShop.gameObject.SetActive(true);
            iconHome.DOAnchorPos(Vector3.zero, 0.25f).SetEase(Ease.InOutSine);
            bgIconHome.gameObject.SetActive(false);
            iconSetting.DOAnchorPos(Vector3.zero, 0.25f).SetEase(Ease.InOutSine);
            bgIconSetting.gameObject.SetActive(false);
        }
    }


    public void OnSoundSetting()
    {
        GameConfig.Data.VolumeSound = !GameConfig.Data.VolumeSound;
        GameConfig.Data.VolumeMusic = !GameConfig.Data.VolumeMusic;
        if (GameConfig.Data.VolumeSound)
        {
            imgSoundSetting.fillAmount = 1;
            iconSoundSetting.anchorMin = new Vector2(1f, iconSoundSetting.anchorMin.y);
            iconSoundSetting.anchorMax = new Vector2(1f, iconSoundSetting.anchorMax.y);
            iconSoundSetting.anchoredPosition = new Vector3(-50f, 0, 0);
        }
        else
        {
            imgSoundSetting.fillAmount = 0;
            iconSoundSetting.anchorMin = new Vector2(0f, iconSoundSetting.anchorMin.y);
            iconSoundSetting.anchorMax = new Vector2(0f, iconSoundSetting.anchorMax.y);
            iconSoundSetting.anchoredPosition = new Vector3(50f, 0, 0);
        }
    }

    public void OnVibSetting()
    {

        GameConfig.Data.VolumeVibration = !GameConfig.Data.VolumeVibration;
        if (GameConfig.Data.VolumeVibration)
        {
            imgVibSetting.fillAmount = 1;
            iconVibSetting.anchorMin = new Vector2(1f, iconSoundSetting.anchorMin.y);
            iconVibSetting.anchorMax = new Vector2(1f, iconSoundSetting.anchorMax.y);
            iconVibSetting .anchoredPosition = new Vector3(-50f,0,0);
        }
        else
        {
            imgVibSetting.fillAmount = 0;
            iconVibSetting.anchorMin = new Vector2(0f, iconSoundSetting.anchorMin.y);
            iconVibSetting.anchorMax = new Vector2(0f, iconSoundSetting.anchorMax.y);
            iconVibSetting.anchoredPosition = new Vector3(50f, 0, 0);
        }
    }


    public void PlayGame()
    {
        if (HeartControl.Intance.GetHeart() > 0)
        {
            anim.SetTrigger("takla");
            stickman.transform.DOLocalMove(new Vector3(stickman.transform.localPosition.x, -4, 0), 0.5f).SetEase(Ease.OutQuad).OnComplete(() =>
            {
                GameControl.Instance.NextLevel();
            });
           
        }
        else
        {
            Dialog dialog = DialogManager.Instance.OpenDialog<PopUp_BuyHeart>(null, null);
            ((PopUp_BuyHeart)dialog).CallStart();
            
        }
        
    }
}
