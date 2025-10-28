using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Level : MonoBehaviour
{
    [SerializeField] private int _IndexLevel;
    [SerializeField] private Text txtLevel;
    [SerializeField] private Image imgLevel;
    public void CallStart(int Level)
    {
        _IndexLevel = Level;
        txtLevel.text = (Level+1).ToString();
        LoadThumbnail(Level);
    }

    private void LoadThumbnail(int levelIndex)
    {
        // Nếu GameManager chưa load xong thì reset ảnh
        if (!GameManager.Instance.thumbsLoaded)
        {
            imgLevel.sprite = null;
            SetImageAlpha(0f);
            return;
        }

        // Lấy sprite theo level
        Sprite thumbnailSprite = GameManager.Instance.LoadThumbnailIndex(levelIndex);

        if (thumbnailSprite != null)
        {
            imgLevel.sprite = thumbnailSprite;
            SetImageAlpha(1f); // Hard / VeryHard thì hiện rõ
        }
        else
        {
            imgLevel.sprite = null;
            SetImageAlpha(0f); // Normal thì mờ đi
        }
    }

    // Hàm phụ để đổi alpha ảnh
    private void SetImageAlpha(float alpha)
    {
        if (imgLevel == null) return;

        Color c = imgLevel.color;
        c.a = Mathf.Clamp01(alpha);
        imgLevel.color = c;
    }


    public void UpdateThumbnail()
    {
        LoadThumbnail(_IndexLevel);
    }
}
