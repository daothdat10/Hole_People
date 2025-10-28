using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PopUp_Win : Dialog
{
    [SerializeField] private UIButton btnClaim;
    [SerializeField] private CanvasGroup canvasClaim;
    [SerializeField] private Image sprIcon;
    [SerializeField] private Image sprIconShadow;
    [SerializeField] List<Sprite> listIcon;
    [SerializeField] List<Sprite> listIconShadow;
    [SerializeField] private Text txtFeature;
    [SerializeField] private Text txtCoin;
    [SerializeField] private CanvasGroup canvas;
    [SerializeField] private RectTransform rectFeature;
    private int coin;
    [SerializeField] private RectTransform listCoin;
    [SerializeField] private RectTransform targetCoin;
    [SerializeField] private List<RectTransform> rectCoins;
    public List<Vector2> beginRectCoin = new List<Vector2>();

    private void Start()
    {
        Module.Event_NoticeCoin += OnChangeCoin;
        btnClaim.SetUpEvent(MotionCoin);

        for (int i = 0; i < rectCoins.Count; i++)
        {
            beginRectCoin.Add(rectCoins[i].anchoredPosition3D);
        }


    }
    public void CallStart(int coin, FeatureType feature, int currentFeature, int NextFeature)
    {
        this.coin = coin;

       
        
        listCoin.gameObject.SetActive(false);
        
        txtCoin.text = string.Concat(GameConfig.Data.Coin);
        canvas.alpha = 0;
        canvasClaim.alpha = 0;
        rectFeature.anchoredPosition3D -= new Vector3(100, 500f,0);
        btnClaim.transform.DOScale(Vector3.zero, 0);
        rectFeature.rotation = Quaternion.Euler(0, 0, 180);
        rectFeature.transform.localScale = Vector3.zero;
        
        //MotionCoin

        if (NextFeature >= 100)
        {
            NextFeature = 100;
        }
        if (NextFeature > 100)
        {
            currentFeature = 100;
            NextFeature = 0;
        }
        bool isNewFeature = currentFeature > NextFeature;

        int startValue = isNewFeature ? 0 : currentFeature;
        txtFeature.text = startValue + "%";

        if(feature == FeatureType.Hidden)
        {
            sprIcon.sprite = listIcon[(int)feature];
            sprIconShadow.sprite = listIconShadow[(int)feature];
            txtFeature.text = currentFeature + "%";
            sprIcon.fillAmount = currentFeature / 100f;
        }
        if (feature == FeatureType.Tunned)
        {
            sprIcon.sprite = listIcon[(int)feature];
            sprIconShadow.sprite = listIconShadow[(int)feature];
            txtFeature.text = currentFeature + "%";
            sprIcon.fillAmount = currentFeature / 100f;
        }
        if (feature == FeatureType.Frozen)
        {
            sprIcon.sprite = listIcon[(int)feature];
            sprIconShadow.sprite = listIconShadow[(int)feature];
            txtFeature.text = currentFeature + "%";
            sprIcon.fillAmount = currentFeature / 100f;
        }
        if (feature == FeatureType.Locked)
        {
            sprIcon.sprite = listIcon[(int)feature];
            sprIconShadow.sprite = listIconShadow[(int)feature];
            txtFeature.text = currentFeature + "%";
            sprIcon.fillAmount = currentFeature / 100f;
        }
        if (feature == FeatureType.Barrier)
        {
            sprIcon.sprite = listIcon[(int)feature];
            sprIconShadow.sprite = listIconShadow[(int)feature];
            txtFeature.text = currentFeature + "%";
            sprIcon.fillAmount = currentFeature / 100f;
        }
        if (feature == FeatureType.Closed)
        {
            sprIcon.sprite = listIcon[(int)feature];
            sprIconShadow.sprite = listIconShadow[(int)feature];
            txtFeature.text = currentFeature + "%";
            sprIcon.fillAmount = currentFeature / 100f;
        }
        /*sprIcon.SetNativeSize();
        sprIconShadow.SetNativeSize();*/
        canvas.DOFade(1, 0.25f).OnComplete(() =>
        {
            Sequence sq = DOTween.Sequence();
            canvasClaim.DOFade(1, 0.35f);
            canvasClaim.interactable = false;
            canvasClaim.blocksRaycasts = false;
            // Tất cả chạy cùng lúc
            sq.Append(rectFeature.DOAnchorPos3D(rectFeature.anchoredPosition3D + new Vector3(100, 500f, 0), 0.5f)
                .SetEase(Ease.OutBack));
            sq.Join(btnClaim.transform.DOScale(Vector3.one, 0.25f).SetEase(Ease.OutBounce));
            sq.Join(rectFeature.DOScale(Vector3.one * 1.1f, 0.5f)
                .SetEase(Ease.OutBack));
            sq.Join(rectFeature.DORotate(new Vector3(0, 0, 360), 0.5f)
                .SetEase(Ease.OutQuad));

            // Pop nhẹ lại về scale 1
            sq.Append(rectFeature.DOScale(Vector3.one, 0.2f)
                .SetEase(Ease.OutBounce));

            sq.OnComplete(() =>
            {
                canvasClaim.interactable = true;
                canvasClaim.blocksRaycasts = true;
                int val = startValue;

                sprIcon.fillAmount = startValue / 100f;

                sprIcon.DOFillAmount(NextFeature / 100f, 1f);

                DOTween.To(() => val, x =>
                {
                    val = x;
                    txtFeature.text = val + "%";
                   
                }, NextFeature, 1).OnComplete(() =>
                {
                    canvasClaim.interactable = true;
                    canvasClaim.blocksRaycasts = true;
                    if (NextFeature == 100)
                    {
                        if (feature == FeatureType.Hidden)
                        {
                            sprIcon.sprite = listIcon[(int)feature];
                        }
                        if (feature == FeatureType.Tunned)
                        {
                            sprIcon.sprite = listIcon[(int)feature];
                        }
                        if (feature == FeatureType.Frozen)
                        {
                            sprIcon.sprite = listIcon[(int)feature];
                        }
                        if (feature == FeatureType.Locked)
                        {
                            sprIcon.sprite = listIcon[(int)feature];
                        }
                        if (feature == FeatureType.Barrier)
                        {
                            sprIcon.sprite = listIcon[(int)feature];
                        }
                        if (feature == FeatureType.Closed)
                        {
                            sprIcon.sprite = listIcon[(int)feature];
                        }
                    }
                });
            });
        });

    }
    public void OnHide()
    {
        Module.Event_NoticeCoin -= OnChangeCoin;
        DialogManager.Instance.CloseDialog<PopUp_Win>();
    }
    private void OnChangeCoin()
    {
        GameConfig.Data.Coin += coin;
        txtCoin.text = string.Concat(GameConfig.Data.Coin);
    }

    public void MotionCoin()
    {
        // Reset vị trí coin nhỏ
        for (int i = 0; i < rectCoins.Count; i++)
        {
            rectCoins[i].anchoredPosition = Vector3.zero;
            rectCoins[i].gameObject.SetActive(true);
        }

        listCoin.gameObject.SetActive(true);

        Sequence sq = DOTween.Sequence();

        // --- Pha 1: coin bay ra vị trí ban đầu ---
        for (int i = 0; i < rectCoins.Count; i++)
        {
            sq.Join(rectCoins[i].DOAnchorPos3D(beginRectCoin[i], 0.5f)
                .SetEase(Ease.OutQuad));
        }

        // --- Pha 2: bay về target ---
        sq.AppendInterval(0.05f); // một chút delay cho đẹp
        sq.AppendCallback(() =>
        {
            for (int i = 0; i < rectCoins.Count; i++)
            {
                rectCoins[i].DOMove(targetCoin.position, 0.35f)
                    .SetEase(Ease.InCubic);
            }
        });

        // --- Pha 3: sau khi coin tới nơi thì ẩn coin và tăng coin thật ---
        sq.AppendInterval(0.4f);
        sq.AppendCallback(() =>
        {
            foreach (var r in rectCoins)
                r.gameObject.SetActive(false);

            // --- Tăng coin dần ---
            int oldCoin = GameConfig.Data.Coin;
            int newCoin = oldCoin + coin;
            float duration = 0.6f;

            DOTween.To(() => oldCoin, x =>
            {
                oldCoin = x;
                txtCoin.text = oldCoin.ToString();
            },
            newCoin, duration)
            .SetEase(Ease.OutQuad)
            .OnComplete(() =>
            {
                // cập nhật dữ liệu thật
                GameConfig.Data.Coin = newCoin;
              
            });
        });
        sq.OnComplete(() =>
        {
            GameControl.Instance.NextLevel();
            OnHide();
        });
    }



}
