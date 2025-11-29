using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public LevelUIData levelUIData;
    private void Awake()
    {
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
    private void Start()
    {
        CallStart();
    }

    private void CallStart()
    {
        LoadingDataConfig();

        StartCoroutine(LoadThumb());


        PoolingGame.Instance.CallStart(() =>
        {
            LevelControl.Instance.CallStart(GameConfig.Data.CurrentLevel, () => { });
        });



        Popup_Splash.Instance.CallStart(5, () =>
        {
            HeartControl.Intance.CallStart();
            GameControl.Instance.CallStart();
            if (HeartControl.Intance.GetHeart() > 0)
            {
                UIMainMenu.Instance.OnHide();
                UIControl.Instance.CallStart();
            }
            else
            {
                UIMainMenu.Instance.CallStart();
                UIControl.Instance.OnHide();
            }


            SoundManager.Instance.CallStart();
            StartCoroutine(CheckLoadingDone());
        });
    }

    private void LoadingDataConfig()
    {
        DataConfig config = CustomFile<DataConfig>.Load("Config", "DataConfig");
        GameConfig.Data = new DataConfig();
        if (config == null)
        {
            GameConfig.Data.Coin = 0;
            GameConfig.Data.Heart = 5;
            GameConfig.Data.CurrentLevel = 0;
            GameConfig.Data.WaitCount = 0;
            GameConfig.Data.SuckCount = 0;
            GameConfig.Data.UFOCount = 0;
            GameConfig.Data.RemoveAds = false;
            GameConfig.Data.TimeLoading = 4;
            GameConfig.Data.VolumeMusic = true;
            GameConfig.Data.VolumeSound = true;
            GameConfig.Data.VolumeVibration = true;
        }
        else
        {
            GameConfig.Data.Coin = config.Coin;
            GameConfig.Data.Heart = config.Heart;
            GameConfig.Data.CurrentLevel = config.CurrentLevel;
            GameConfig.Data.WaitCount = config.WaitCount;
            GameConfig.Data.SuckCount = config.SuckCount;
            GameConfig.Data.UFOCount = config.UFOCount;
            GameConfig.Data.RemoveAds = config.RemoveAds;
            GameConfig.Data.TimeLoading = config.TimeLoading;
            GameConfig.Data.VolumeMusic = config.VolumeMusic;
            GameConfig.Data.VolumeSound = config.VolumeSound;
            GameConfig.Data.VolumeVibration = config.VolumeVibration;
        }
    }

    WaitForSeconds wait05Second = new WaitForSeconds(0.5f);
    private IEnumerator CheckLoadingDone()
    {
        while (true)
        {
            if (DonePooing && LevelControl.Instance.SetupLeveled && thumbsLoaded)
            {
                Popup_Splash.Instance.gameObject.SetActive(false);
                LevelControl.Instance.StartGame();
                break;
            }
            yield return wait05Second;
        }
    }

    public bool DonePooing { get; set; } = false;

    public void SaveData()
    {
        CustomFile<DataConfig>.Save(GameConfig.Data, "Config", "DataConfig");
    }

    private void OnApplicationQuit()
    {
        SaveData();
    }

#if UNITY_ANDROID
    void OnApplicationFocus(bool focus)
    {
        if (focus != true)
        {
            SaveData();
        }
        else
        {
        }
    }
#endif

#if UNITY_EDITOR || UNITY_IOS
    void OnApplicationPause(bool pause)
    {
        if (pause == true)
        {
            SaveData();
        }
        else
        {
        }
    }
#endif

    public bool IsCheat;

    public void DelayAction(System.Action done)
    {
        DOVirtual.DelayedCall(1, () => { done?.Invoke(); });
    }

    public List<Material> listColor;
    public List<Material> listColorHole;
    public int Lose = 900;
    public int Heart = 900;
    public int AddWait = 900;
    public int Suck = 1200;
    public int UFO = 1200;

    public Sprite sprHard;
    public Sprite sprVeryHard;

    public bool thumbsLoaded { get; set; } = false;
    private IEnumerator LoadThumb()
    {
        sprHard = Resources.Load<Sprite>("Thumb/Hard");
        yield return null;

        sprVeryHard = Resources.Load<Sprite>("Thumb/VeryHard");
        yield return null;

        thumbsLoaded = true;
        NotifyThumbnailsLoaded();
    }


    public Sprite LoadThumbnailIndex(int index)
    {
        LevelUI data = levelUIData.Data.Find(x => x.Level == index);
        if (data != null)
        {
            if (data.Normal)
            {

                return null;
            }
            else if (data.Hard)
            {
                return sprHard;
            }
            else if (data.VeryHard)
            {
                return sprVeryHard;
            }
        }
        bool fallBackUnlocked = index <= GameConfig.Data.CurrentLevel;
        return null;
    }


    private void NotifyThumbnailsLoaded()
    {
        Level[] levels = FindObjectsOfType<Level>();
        for (int i = 0; i < levels.Length; i++)
        {
            levels[i].UpdateThumbnail();
        }
    }

}
