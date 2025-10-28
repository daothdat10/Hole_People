using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UITextLocalize : MonoBehaviour
{
    private Text txt;
    [SerializeField] private string Key;
    [SerializeField] private string Bonus;
    [SerializeField] private Outline outline;
    private void OnEnable()
    {
        if (txt == null) txt = GetComponent<Text>();
        if (Key == null || Key == "") Key = txt.text;
        LocalizeManager.Event_Localize += EventChange;
        EventChange();
    }

    private void OnDisable()
    {
        LocalizeManager.Event_Localize -= EventChange;
    }

    private void OnDestroy()
    {
        LocalizeManager.Event_Localize -= EventChange;
    }

    private void EventChange()
    {
        if (LocalizeManager.Instance == null) return;
        Font font = null;
        txt.text = LocalizeManager.Instance.GetTextByKey(Key, ref font) + Bonus;
        txt.font = font;
        if (outline != null)
        {
            if (LocalizeManager.Instance.GetTypeLocalize() == LocalizeType.EN) outline.effectDistance = Module.ReturnVector2(4, -4);
            else outline.effectDistance = Module.ReturnVector2(2, -2);
        }
    }
}
