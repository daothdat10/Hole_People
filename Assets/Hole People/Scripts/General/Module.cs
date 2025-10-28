using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System;
using System.Text;
using Newtonsoft.Json;

/// <summary>
/// Đây là class chung cho cả game
/// Những thông số nào cần static sẽ để ở đây
/// </summary>
public static class Module
{
    #region CustomString
    // Chuyển số thành text
    public static string NumberCustomToString(float _number)
    {
        string str = "";
        if (_number < 10000)
            str = _number.ToString("00");
        else if (10000 <= _number && _number < 1000000)
            str = (_number / 1000).ToString("0.#") + "K";
        else if (1000000 <= _number && _number < 1000000000)
            str = (_number / 1000000).ToString("0.##") + "M";
        else
            str = (_number / 1000000000).ToString("0.##") + "B";
        return str;
    }

    //Chuyển time s => form
    public static string SecondCustomToTime(int _second)
    {
        string str = "";
        int second = 0;
        int minute = 0;
        second = _second % 60;
        if (second > 59) second = 59;
        minute = (int)(_second / 60);

        str = minute.ToString("00") + ":" + second.ToString("00");
        return str;
    }
    public static string SecondCustomToTime2(int _second)
    {
        string str = "";
        int second = 0;
        int minute = 0;
        int hour = 0;
        second = _second % 60;
        if (second > 59) second = 59;
        minute = (int)(Mathf.Floor(_second / 60) % 60);
        hour = (int)(_second / 3600);


        str = hour.ToString("00") + " : " + minute.ToString("00") + " : " + second.ToString("00");
        return str;
    }

    public static string SecondCustomToTime3(int _second)
    {
        string str = "";
        int second = 0;
        int minute = 0;
        second = _second % 60;
        if (second > 59) second = 59;
        minute = (int)(_second / 60);

        str = minute + " : " + second.ToString("00");
        return str;
    }

    public static string SecondCustomToTimeMS(int _second)
    {
        string str = "";
        int second = 0;
        int minute = 0;
        second = _second % 60;
        if (second > 59) second = 59;
        minute = (int)(_second / 60);

        str = minute + "M " + second.ToString("00") + "S";
        return str;
    }
    public static string SecondCustomToTimeHM(int _second)
    {
        string str = "";
        int m = 0;
        int h = 0;
        m = _second % (60 * 60);
        if (m > 59) m = 59;
        h = (int)(_second / (60 * 60));

        str = h + "H " + m.ToString("00") + "M";
        return str;
    }
    public static string SecondCustomToTimeDH(int _second)
    {
        string str = "";
        int h = 0;
        int d = 0;
        h = _second % (60 * 60 * 24);
        if (h > 23) h = 23;
        d = (int)(_second / (60 * 60 * 24));

        str = d + "D " + h.ToString("00") + "H";
        return str;
    }

    public static bool CheckFirstDay()
    {
        string time = PlayerPrefs.GetString("NewDay");
        if (time == "") time = DateTime.UtcNow.ToString();
        return !CheckNewDay(time);
    }
    #endregion

    #region Internet 
    public static bool isNetworking()
    {
        bool result = true;
        if (Application.internetReachability == NetworkReachability.NotReachable)
            result = false;
        return result;
    }

    #endregion

    #region Events
    //Delegate
    public delegate void NoParamEvent();
    public delegate void OneStringParamEvent(string value);

    //Events

    public static event NoParamEvent Event_NoticeCoin;
    public static void Action_NoticeCoin()
    {
        if (Event_NoticeCoin != null)
            Event_NoticeCoin();
    }

    public static event NoParamEvent Event_MusicAction;
    public static void Action_EventMusicAction()
    {
        if (Event_MusicAction != null)
            Event_MusicAction();
    }

    public static event NoParamEvent Event_SoundAction;
    public static void Action_EventSoundAction()
    {
        if (Event_SoundAction != null)
            Event_SoundAction();
    }
    #endregion

    #region Quick Resource
    public static int DrCoin
    {
        get
        {
            if (GameConfig.Data == null) return 0;
            return GameConfig.Data.Coin;
        }
        set
        {
            if (GameConfig.Data != null) GameConfig.Data.Coin = value;
            Action_NoticeCoin();
        }
    }
    #endregion

    #region InGame
    public static void SetRect(RectTransform trs, float left, float top, float right, float bottom)
    {
        trs.offsetMin = new Vector2(left, bottom);
        trs.offsetMax = new Vector2(-right, -top);
    }

    public static Vector2 ConvertPosToAnchorPos(RectTransform canvas, Camera camera, Vector3 position)
    {
        Vector2 temp = camera.WorldToViewportPoint(position);

        temp.x *= canvas.sizeDelta.x;
        temp.y *= canvas.sizeDelta.y;


        temp.x -= canvas.sizeDelta.x * canvas.pivot.x;
        temp.y -= canvas.sizeDelta.y * canvas.pivot.y;

        return temp;
    }

    public static Vector3 ConvertUIOverlayToPos3DCamera2D(Camera camera, RectTransform posUI, float height)
    {
        Ray ray = camera.ScreenPointToRay(posUI.position);
        float dX = ray.origin.x + ray.direction.x * ((height - ray.origin.y) / ray.direction.y);
        float dZ = ray.origin.z + ray.direction.z * ((height - ray.origin.y) / ray.direction.y);
        return ReturnVector3(dX, height, dZ);
    }

    public static Vector3 ReturnVector3(float x, float y, float z)
    {
        return Vector3.right * x + Vector3.up * y + Vector3.forward * z;
    }
    public static Vector3 ReturnVector3(float x, float y)
    {
        return Vector3.right * x + Vector3.up * y;
    }

    public static Vector2 ReturnVector2(float x, float y)
    {
        return Vector2.right * x + Vector2.up * y;
    }

    public static bool CheckNewDay(string Time)
    {
        if (Time == "" || Time == null) return true;
        DateTime date = Convert.ToDateTime(Time);
        if (date.Year == DateTime.UtcNow.Year && date.Month == DateTime.UtcNow.Month && date.Day == DateTime.UtcNow.Day) return false;
        return true;
    }

    public static int GetTimeTotalSecond(string LastTime, string NextTime)
    {
        DateTime ngaymuon = Convert.ToDateTime(LastTime);
        DateTime ngaytra = Convert.ToDateTime(NextTime);
        TimeSpan Time = ngaytra - ngaymuon;
        return (int)Time.TotalSeconds;
    }

    public static int GetTimeTotalDay(string LastTime, string NextTime)
    {
        DateTime ngaymuon = Convert.ToDateTime(LastTime);
        DateTime ngaytra = Convert.ToDateTime(NextTime);
        TimeSpan Time = ngaytra - ngaymuon;
        return (int)Time.TotalDays;
    }

    public static int GetTimeTotalDay2(string LastTime, string NextTime)
    {
        DateTime ngaymuon = Convert.ToDateTime(LastTime);
        DateTime ngaytra = Convert.ToDateTime(NextTime);
        TimeSpan Time = ngaytra.Date - ngaymuon.Date;
        return (int)Time.TotalDays;
    }

    public static bool CheckLongScreen()
    {
        return true;
        return ((float)Screen.width / (float)Screen.height) <= (3f / 4f);
    }

    public static float RoundToNearestBetween(float value, float a, float b)
    {
        float distanceToA = Mathf.Abs(value - a);
        float distanceToB = Mathf.Abs(value - b);

        return (distanceToA < distanceToB) ? a : b;
    }
    #endregion

    #region Random

    private static System.Random mRandom = new System.Random();
    public static int EasyRandom(int range)
    {
        return mRandom.Next(range);
    }

    public static int EasyRandom(int min, int max)//không bao gồm max
    {
        return mRandom.Next(min, max);
    }

    public static float EasyRandom(float min, float max)
    {
        return UnityEngine.Random.RandomRange(min, max);
    }

    public static void RandomList<T>(ref List<T> list)
    {
        System.Random rng = new System.Random();
        int n = list.Count;
        for (int i = n - 1; i > 0; i--)
        {
            int j = rng.Next(i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }
    #endregion

    #region Purchase
    private static Dictionary<string,string> currencyToCultureMap = new Dictionary<string, string>
        {
            { "USD", "en-US" }, // Đô la Mỹ
            { "EUR", "fr-FR" }, // Euro (Pháp)
            { "GBP", "en-GB" }, // Bảng Anh
            { "JPY", "ja-JP" }, // Yên Nhật
            { "VND", "vi-VN" }, // Việt Nam Đồng
            { "CNY", "zh-CN" }, // Nhân dân tệ (Trung Quốc)
            { "KRW", "ko-KR" }, // Won (Hàn Quốc)
            { "THB", "th-TH" }, // Baht Thái
            { "IDR", "id-ID" }, // Rupiah Indonesia
            { "MYR", "ms-MY" }, // Ringgit Malaysia
            { "INR", "hi-IN" }, // Rupee Ấn Độ
            { "RUB", "ru-RU" }, // Rúp Nga
            { "CAD", "en-CA" }, // Đô la Canada
            { "AUD", "en-AU" }, // Đô la Úc
            { "SGD", "en-SG" }, // Đô la Singapore
            { "PHP", "tl-PH" }, // Peso Philippines
            { "HKD", "zh-HK" }, // Đô la Hồng Kông
            { "TWD", "zh-TW" }, // Đài tệ (Đài Loan)
            { "SAR", "ar-SA" }, // Riyal Ả Rập Xê Út
            { "AED", "ar-AE" }, // Dirham UAE
            { "BRL", "pt-BR" }, // Real Brazil
            { "MXN", "es-MX" }, // Peso Mexico
            { "ZAR", "en-ZA" }  // Rand Nam Phi
        };
    public static string GetCultureFromCurrency(string currencyCode)
    {
        return currencyToCultureMap.TryGetValue(currencyCode, out string culture) ? culture : "en-US";
    }
    #endregion
}

public static class CustomFile<T>
{
    public static void Save(T data, string folder, string file)
    {
        // get the data path of this save data
        string dataPath = GetFilePath(folder, file);

        string jsonData = JsonConvert.SerializeObject(data);
        byte[] byteData;

        byteData = Encoding.ASCII.GetBytes(jsonData);

        // create the file in the path if it doesn't exist
        // if the file path or name does not exist, return the default SO
        if (!Directory.Exists(Path.GetDirectoryName(dataPath)))
        {
            Directory.CreateDirectory(Path.GetDirectoryName(dataPath));
        }

        // attempt to save here data
        try
        {
            // save datahere
            File.WriteAllBytes(dataPath, byteData);
            Debug.Log("Save data to: " + dataPath);
        }
        catch (Exception e)
        {
            // write out error here
            Debug.LogError("Failed to save data to: " + dataPath);
            Debug.LogError("Error " + e.Message);
        }

#if UNITY_EDITOR
        UnityEditor.AssetDatabase.Refresh();
#endif
    }
    // <summary>
    /// Load all data at a specified file and folder location
    /// </summary>
    public static T Load(string folder, string file)
    {
        // get the data path of this save data
        string dataPath = GetFilePath(folder, file);

        // if the file path or name does not exist, return the default SO
        if (!Directory.Exists(Path.GetDirectoryName(dataPath)))
        {
            Debug.LogWarning("File or path does not exist! " + dataPath);
            return default(T);
        }

        // load in the save data as byte array
        byte[] jsonDataAsBytes = null;

        try
        {
            jsonDataAsBytes = File.ReadAllBytes(dataPath);
            Debug.Log("<color=green>Loaded all data from: </color>" + dataPath);
        }
        catch (Exception e)
        {
            Debug.LogWarning("Failed to load data from: " + dataPath);
            Debug.LogWarning("Error: " + e.Message);
            return default(T);
        }

        if (jsonDataAsBytes == null)
            return default(T);

        // convert the byte array to json
        string jsonData;

        // convert the byte array to json
        jsonData = Encoding.ASCII.GetString(jsonDataAsBytes);

        // convert to the specified object type
        T returnedData = JsonConvert.DeserializeObject<T>(jsonData);

        // return the casted json object to use
        return (T)Convert.ChangeType(returnedData, typeof(T));
    }

    /// <summary>
    /// Create file path for where a file is stored on the specific platform given a folder name and file name
    /// </summary>
    public static string GetFilePath(string FolderName, string FileName = "")
    {
        string filePath;
#if UNITY_EDITOR_OSX || UNITY_STANDALONE_OSX
        // mac
        filePath = Path.Combine(Application.streamingAssetsPath, ("data/" + FolderName));

        if (FileName != "")
            filePath = Path.Combine(filePath, (FileName + ".txt"));
#elif UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN
        // windows
        filePath = Path.Combine(Application.dataPath, ("_Main/Datas/" + FolderName));

        if (FileName != "")
            filePath = Path.Combine(filePath, (FileName + ".txt"));
#elif UNITY_ANDROID
        // android
        filePath = Path.Combine(Application.persistentDataPath, ("data/" + FolderName));

        if(FileName != "")
            filePath = Path.Combine(filePath, (FileName + ".txt"));
#elif UNITY_IOS
        // ios
        filePath = Path.Combine(Application.persistentDataPath, ("data/" + FolderName));

        if(FileName != "")
            filePath = Path.Combine(filePath, (FileName + ".txt"));
#endif
        return filePath;
    }
}

public static class GameConfig
{
    public static DataConfig Data;
}

public class DataConfig
{
    public int Coin;
    public bool RemoveAds;
    public int CurrentLevel;
    public int WaitCount;
    public int SuckCount;
    public int UFOCount;
    public int Heart;
    public string LastHeartTime; 

    public float TimeLoading = 4f;
    public bool VolumeMusic = true;
    public bool VolumeSound = true;
    public bool VolumeVibration = true;
}