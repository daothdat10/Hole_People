using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class UILoadingLocalize : MonoBehaviour
{
    [SerializeField] private string Bonus;
    [SerializeField] private Text txt;
    void Start()
    {
        DOVirtual.DelayedCall(0.1f, () =>
        {
            if (LocalizeManager.Instance.GetTypeLocalize() == LocalizeType.EN)
            {
                txt.text = "Loading" + Bonus;
            }
            else if (LocalizeManager.Instance.GetTypeLocalize() == LocalizeType.KR)
            {
                txt.text = "로딩 중" + Bonus;
            }
            else if (LocalizeManager.Instance.GetTypeLocalize() == LocalizeType.JP)
            {
                txt.text = "読み込み" + Bonus;
            }
            else if (LocalizeManager.Instance.GetTypeLocalize() == LocalizeType.VN)
            {
                txt.text = "Đang tải" + Bonus;
            }
            txt.font = LocalizeManager.Instance.GetFontByType();
        });
    }
}
