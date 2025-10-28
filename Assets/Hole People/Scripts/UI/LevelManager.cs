using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    [SerializeField] private Level rectLV;
    [SerializeField] private RectTransform rect;

    public int LevelIndex { get; private set; }


    public void CallStart(int levelIndex)
    {
        LevelIndex = levelIndex;
        rect.gameObject.SetActive(true);
        rectLV.CallStart(levelIndex);
    }

    public void Onhide()
    {
        rectLV.gameObject.SetActive(false);
    }

    public RectTransform GetRect()
    {
        return rect;
    }

    public Level GetLevel()
    {
        return rectLV;
    }


}
