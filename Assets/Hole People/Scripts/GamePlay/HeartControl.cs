using System;
using UnityEngine;

public class HeartControl : MonoBehaviour
{
    public static HeartControl Intance;

    [Header("Setting")]
    private int Max = 5;
    [SerializeField] private int timePerHeart = 1800;

    public event Action OnHeartChanged;
    public event Action OnTimerTick;

    public void Start()
    {
        Intance = this;
    }

    public void CallStart()
    {
        if (!PlayerPrefs.HasKey(TagsGame.LastTime))
        {
            PlayerPrefs.SetString(TagsGame.LastTime,DateTime.Now.ToString("O"));
        }
    }

    private void Update()
    {
        if (GameConfig.Data.Heart < Max)
        {
            CalculateHeart();
            OnTimerTick?.Invoke();
        }
    }

    public void UseHeart()
    {
        if (GameConfig.Data.Heart > 0)
        {
            GameConfig.Data.Heart--;

            if (GameConfig.Data.Heart < Max)
                PlayerPrefs.SetString(TagsGame.LastTime, DateTime.Now.ToString("O"));
            OnHeartChanged?.Invoke();
        }
    }

    public void CalculateHeart()
    {
        if (GameConfig.Data.Heart >= Max) return;

        string lastTimeStr = PlayerPrefs.GetString(TagsGame.LastTime);
        if (string.IsNullOrEmpty(lastTimeStr)) return;

        if (!DateTime.TryParse(lastTimeStr, out DateTime lastTime))
            lastTime = DateTime.Now;

        int totalsecond = (int)(DateTime.Now - lastTime).TotalSeconds;

        if (totalsecond >= timePerHeart) {
            int recovered = totalsecond / timePerHeart;
            GameConfig.Data.Heart += recovered;
            if(GameConfig.Data.Heart >= Max)
            {
                GameConfig.Data.Heart = Max;
                PlayerPrefs.SetString(TagsGame.LastTime, DateTime.Now.ToString("O"));
            }
            else
            {
                int remain = totalsecond % timePerHeart;
                PlayerPrefs.SetString(TagsGame.LastTime,DateTime.Now.AddSeconds(-remain).ToString("O"));
            }

            OnHeartChanged?.Invoke();

        }
    }

    public int GetNextHeart()
    {
        if (GameConfig.Data.Heart >= Max) return 0;

        string lastTimeStr = PlayerPrefs.GetString(TagsGame.LastTime);
        if (!DateTime.TryParse(lastTimeStr, out DateTime lastTime))
            return 0;
        int totalsecond = (int)(DateTime.Now-lastTime).TotalSeconds;

        return Mathf.Max(0,timePerHeart-totalsecond);
    }

    public int GetHeart()=> GameConfig.Data.Heart;

    public string GetTime()
    {
        if (GameConfig.Data.Heart >= Max)
            return "Full";
        int remain = GetNextHeart();
        TimeSpan t = TimeSpan.FromSeconds(remain);
        return $"{t.Minutes:D2}:{t.Seconds:D2}";


    }

}
