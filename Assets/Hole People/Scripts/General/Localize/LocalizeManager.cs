using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LocalizeManager : MonoBehaviour
{
    #region Singleton
    public static LocalizeManager Instance;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    #endregion

    #region Data
    private Dictionary<string, List<string>> Localize;
    private LocalizeType TypeLocalize;
    public LocalizeType GetTypeLocalize() { return TypeLocalize; }
    [SerializeField] private Font fontEN;
    [SerializeField] private Font font;
    public Font GetFontByType()
    {
        if (TypeLocalize == LocalizeType.EN) return fontEN;
        else return font;
    }
    #endregion

    #region Init
    private void Start()
    {
        if (PlayerPrefs.GetInt(TagsGame.Localize, -1) == -1)
        {
            if (Application.systemLanguage == SystemLanguage.Vietnamese) TypeLocalize = LocalizeType.VN;
            else if (Application.systemLanguage == SystemLanguage.Korean) TypeLocalize = LocalizeType.KR;
            else if (Application.systemLanguage == SystemLanguage.Japanese) TypeLocalize = LocalizeType.JP;
            else TypeLocalize = LocalizeType.EN;
        }
        else
        {
            TypeLocalize = (LocalizeType)PlayerPrefs.GetInt(TagsGame.Localize);
        }
        StartCoroutine(LoadLocalize());
    }
    private IEnumerator LoadLocalize()
    {
        string json = Resources.Load<TextAsset>("Localize").text;
        LocalizeModel model = new LocalizeModel();
        JsonUtility.FromJsonOverwrite(json, model);
        Localize = new Dictionary<string, List<string>>();
        for (int  i = 0; i < model.Localize.Count; i++)
        {
            if (!Localize.ContainsKey(model.Localize[i].English))
            {
                Localize.Add(model.Localize[i].English, new List<string>() { model.Localize[i].English , model.Localize[i].KR, model.Localize[i].JP, model.Localize[i].VN });
            }
                
            if ((i + 1) % 10 == 0) yield return null;
        }
        SetLocalizeType(TypeLocalize);
    }
    #endregion

    #region Event
    public string GetTextByKey(string Key, ref Font font)
    {
        if (TypeLocalize == LocalizeType.EN) font = this.fontEN;
        else font = this.font;
        if (Localize == null)
        {
            return Key;
        }
        if (Localize.ContainsKey(Key))
        {
            return Localize[Key][(int)TypeLocalize];
        }
        else
        {
            return Key;
        }
    }
    public static event Module.NoParamEvent Event_Localize;
    public void SetLocalizeType(LocalizeType Type)
    {
        this.TypeLocalize = Type;
        if (Event_Localize != null)
        {
            Event_Localize.Invoke();
        }
        PlayerPrefs.SetInt(TagsGame.Localize, (int)Type);
    }
    #endregion

    #region Test
    #endregion
}

[System.Serializable]
public class LocalizeModel
{
    public List<LocalizeData> Localize;
}

[System.Serializable]
public class LocalizeData
{
    public string English;
    public string KR;
    public string JP;
    public string VN;
}

public enum LocalizeType
{
    EN,
    KR,
    JP,
    VN
}