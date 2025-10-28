using System;
using UnityEngine;

public class HeartControl : MonoBehaviour
{
    public static HeartControl Intance;

    [Header("Heart Settings")]
    [SerializeField] private int Max = 5;           // Số tim tối đa
    [SerializeField] private int timePlus = 1800;   // Thời gian hồi 1 tim (30 phút)

    

    private void Start()
    {
        Intance = this;

    }
    public void CallStart()
    {

        if (string.IsNullOrEmpty(GameConfig.Data.LastHeartTime))
            GameConfig.Data.LastHeartTime = DateTime.Now.ToString();

        CalculatorHeart();
    }

    public event Action OnHeartChanged;
    public event Action OnTimerTick;

    private void Update()
    {
        // Không cập nhật UI ở đây nữa
        if (GameConfig.Data.Heart < Max)
        {
            CalculatorHeart();
            OnTimerTick?.Invoke();
        }
    }

    public void ReHeart()
    {
        if (GameConfig.Data.Heart > 0)
        {
            GameConfig.Data.Heart -= 1;
            if (GameConfig.Data.Heart < Max)
            {
                GameConfig.Data.LastHeartTime = DateTime.Now.ToString();
                CustomFile<DataConfig>.Save(GameConfig.Data, "Configs", "GameConfig");
            }
        }

        OnHeartChanged?.Invoke();
    }

    private void CalculatorHeart()
    {
        if (GameConfig.Data.Heart >= Max)
            return;

        int totalSeconds = Module.GetTimeTotalSecond(GameConfig.Data.LastHeartTime, DateTime.Now.ToString());
        if (totalSeconds >= timePlus)
        {
            int heartRecovered = totalSeconds / timePlus;
            GameConfig.Data.Heart += heartRecovered;

            if (GameConfig.Data.Heart >= Max)
            {
                GameConfig.Data.Heart = Max;
                GameConfig.Data.LastHeartTime = DateTime.Now.ToString();
            }
            else
            {
                int remainTime = totalSeconds % timePlus;
                GameConfig.Data.LastHeartTime = DateTime.Now.AddSeconds(-remainTime).ToString();
            }

           // CustomFile<DataConfig>.Save(GameConfig.Data, "Configs", "GameConfig");
        }
        OnHeartChanged?.Invoke();
    }

    public int GetRemainTimeForNextHeart()
    {
        if (GameConfig.Data.Heart >= Max)
            return 0;

        int totalSeconds = Module.GetTimeTotalSecond(GameConfig.Data.LastHeartTime, DateTime.Now.ToString());
        return Mathf.Max(0, timePlus - totalSeconds);
    }

    public string GetTime()
    {
        if (GameConfig.Data.Heart >= Max)
            return "Full";

        int remain = GetRemainTimeForNextHeart();
        return Module.SecondCustomToTime(remain);
    }

    public int GetHeart() => GameConfig.Data.Heart;
    public int GetMaxHeart() => Max;
}
