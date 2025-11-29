using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public enum BoosterType
{
    Wait,
    Suck,
    UFO
}
public class UIControl : MonoBehaviour
{
    public static UIControl Instance;
    [SerializeField] private Text txtLevel;
    [SerializeField] private UIButton btnRetry;
    [SerializeField] private UIButton btnSetting;

   
    [SerializeField] private RectTransform rectIconWaitMove;
    [SerializeField] private RectTransform rectIconSuckMove;
    [SerializeField] private RectTransform rectIconUFOMove;

    [SerializeField] private UIButton btnWait;
    [SerializeField] private RectTransform targetWait;
    [SerializeField] private RectTransform lockWait;
    [SerializeField] private RectTransform UnlockWait;
    [SerializeField] private RectTransform plusWait;
    [SerializeField] private RectTransform bgTxtWait;
    
    [SerializeField] private Text txtWait;

    [SerializeField] private UIButton btnSuck;
    [SerializeField] private RectTransform targetSuck;
    [SerializeField] private RectTransform lockSuck;
    [SerializeField] private RectTransform UnlockSuck;
    [SerializeField] private RectTransform plusSuck;
    [SerializeField] private RectTransform bgTxtSuck;

    [SerializeField] private Text txtSuck;
    public bool isSuck;

    [SerializeField] private UIButton btnUFO;
    [SerializeField] private RectTransform targetUFO;
    [SerializeField] private RectTransform lockUFO;
    [SerializeField] private RectTransform UnlockUFO;
    [SerializeField] private RectTransform plusUFO;
    [SerializeField] private RectTransform bgTxtUFO;

    [SerializeField] private Text txtUFO;
    public bool userUFO;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        Module.Event_NoticeCoin += OnChangeCoin;
        btnWait.SetUpEvent(OnWait);
        btnSuck.SetUpEvent(OnSuck);
        btnUFO.SetUpEvent(OnUFO);
        btnRetry.SetUpEvent(OnRetry);
        btnSetting.SetUpEvent(OnSetting);
    }
    private void OnChangeCoin()
    {
    }

    public void CallStart()
    {
        useTutorial = false;
        useTutorialUFO = false;
        stateTut = false;
        isSuck = false;
        userUFO = false;
        useWait = false;
        tut = false;
        gameObject.SetActive(true);
        OnChangeCoin();
        OnShowBoosters();
    }

    public void OnHide()
    {
        gameObject.SetActive(false);
    }

    public void OnRetry()
    {
        bool hasRetry = false;
        for (int i = 0; i < LevelControl.Instance.listStickMan.Count; i++) {

            if (LevelControl.Instance.listStickMan[i].On)
            {
                hasRetry = true; break;
            }
        }
        if (!hasRetry)
        {
            LevelControl.Instance.ResetColorSuck();
            LevelControl.Instance.ResetColorUFO();

            GameControl.Instance.Retry();
        }

    }

    public void OnSetting()
    {
        Dialog dialog = DialogManager.Instance.OpenDialog<PopUp_Setting>(null, null);
        ((PopUp_Setting)dialog).CallStart();
    }

    public void CheckShowPopupUnlockBooster()
    {
        if (GameManager.Instance.IsCheat) return;
        if(GameConfig.Data.CurrentLevel == 1 && PlayerPrefs.GetInt(TagsGame.ShowBoosterWait) == 0)
        {
            
            tut = true;
            Dialog dialog = DialogManager.Instance.OpenDialog<PopUp_Claim>(null, null);
            ((PopUp_Claim)dialog).CallStart(BoosterType.Wait);
        }
        if (GameConfig.Data.CurrentLevel == 3 && PlayerPrefs.GetInt(TagsGame.ShowBoosterSuck) == 0)
        {
            stateTut = true;
            tut = true;
            Dialog dialog = DialogManager.Instance.OpenDialog<PopUp_Claim>(null, null);
            ((PopUp_Claim)dialog).CallStart(BoosterType.Suck);
        }
        if (GameConfig.Data.CurrentLevel == 4 && PlayerPrefs.GetInt(TagsGame.ShowBoosterUFO) == 0)
        {
            stateTut = true;
            tut = true;
            Dialog dialog = DialogManager.Instance.OpenDialog<PopUp_Claim>(null, null);
            ((PopUp_Claim)dialog).CallStart(BoosterType.UFO);
        }

    }
    private bool useWait;
    public bool stateTut;
    private void OnWait()
    {
        if (!GameControl.Instance.isGamePlay) return;
        if (LevelControl.Instance.PeningGame) return;
        if (!LevelControl.Instance.GamePlaying) return;

        if (GameManager.Instance.IsCheat)
        {
            //UseWait
            LevelControl.Instance.UseWait();
        }
        else
        {
            OnShowTutorial(BoosterType.Wait,false);
            
            if (UnlockWait.gameObject.activeInHierarchy )
            {
                if (GameConfig.Data.WaitCount > 0)
                {
                    if (!useWait && !stateTut)
                    {
                        Debug.Log("ok");
                        useWait = true;
                        if (userUFO)
                        {
                            userUFO = false;
                            LevelControl.Instance.ResetColorUFO();
                        }
                        if (isSuck)
                        {
                            isSuck = false;
                            LevelControl.Instance.ResetColorSuck();
                        }
                        GameConfig.Data.WaitCount--;
                        LevelControl.Instance.UseWait();
                        OnShowWait();
                    }
                   
                }
                else
                {
                    if (!stateTut)
                    {

                        Dialog dialog = DialogManager.Instance.OpenDialog<PopUp_BuyBooster>(null, null);
                        ((PopUp_BuyBooster)dialog).CallStart(BoosterType.Wait);

                        OnShowWait();
                    }
                   

                }
            }
        }
    }
    public bool useTutorial;
    private void OnSuck()
    {
        if (!GameControl.Instance.isGamePlay) return;
        if (LevelControl.Instance.PeningGame) return;
        if (!LevelControl.Instance.GamePlaying) return;

        if (GameManager.Instance.IsCheat)
        {
            //UseWait
            isSuck = !isSuck;
            if (isSuck)
            {
                LevelControl.Instance.ChangerColorSuck();
            }
            else
            {
                LevelControl.Instance.ResetColorSuck();
            }
        }
        else
        {
            OnShowTutorial(BoosterType.Suck, false);
            
            if (UnlockSuck.gameObject.activeInHierarchy)
            {
                if (GameConfig.Data.SuckCount > 0 && !useTutorialUFO)
                {

                    if (tut)
                    {
                        Debug.Log("OK");
                        useTutorial = true;
                        isSuck = true;
                   
                        LevelControl.Instance.ChangerColorSuck();

                    }
                    else if (!tut && !stateTut)
                    {
                       
                            isSuck = !isSuck;
                    }
                    
                    if (isSuck && !tut )
                    {
                        if (userUFO )
                        {
                            
                            userUFO = false;
                            LevelControl.Instance.ResetColorUFO();
                        }
                        LevelControl.Instance.ChangerColorSuck();
                        
                    }
                    else if (!isSuck && !tut)
                    {
                        LevelControl.Instance.ResetColorSuck();
                    }
                    OnShowSuck();
                }
                else
                {
                    if (!stateTut)
                    {
                        Dialog dialog = DialogManager.Instance.OpenDialog<PopUp_BuyBooster>(null, null);
                        ((PopUp_BuyBooster)dialog).CallStart(BoosterType.Suck);

                        OnShowSuck();
                    }

                }
            }
        }

        
    }
    public bool useTutorialUFO;
    private void OnUFO() {

        if (!GameControl.Instance.isGamePlay) return;
        if (LevelControl.Instance.PeningGame) return;
        if (!LevelControl.Instance.GamePlaying) return;

        if (GameManager.Instance.IsCheat)
        {
            userUFO = !userUFO;
            if (userUFO)
            {
                LevelControl.Instance.ChangeColorUFO();
            }
            else
            {

                LevelControl.Instance.ResetColorUFO();
            }
            //LevelControl.Instance.UseUFO();
        }
        else
        {
            OnShowTutorial(BoosterType.UFO, false);
            
            if (UnlockUFO.gameObject.activeInHierarchy)
            {
                if (GameConfig.Data.UFOCount > 0)
                {
                    if (tut)
                    {
                        userUFO = true;
                        useTutorialUFO = true;
                        
                        LevelControl.Instance.ChangeColorUFO();

                    }
                    else if(!tut && !stateTut)
                    {
                        userUFO = !userUFO;
                    }

                    if (userUFO && !tut) {
                        if (isSuck)
                        {
                            isSuck = false;
                            LevelControl.Instance.ResetColorSuck();
                        }
                        LevelControl.Instance.ChangeColorUFO();
                    }
                    else if(!userUFO && !tut) 
                    {
                        
                        LevelControl.Instance.ResetColorUFO();
                    }

                   
                    OnShowUFO();
                }
                else
                {
                    if (!tut)
                    {
                        Dialog dialog = DialogManager.Instance.OpenDialog<PopUp_BuyBooster>(null, null);
                        ((PopUp_BuyBooster)dialog).CallStart(BoosterType.UFO);

                        OnShowUFO();
                    }
                   

                }
            }
        }
    }



    public void SetUpLevel(int level)
    {
        txtLevel.text = "LEVEL "+level;
        OnShowBoosters();
    }

    private void OnShowBoosters()
    {
        OnShowWait();
        OnShowSuck();
        OnShowUFO();
    }

    private void OnShowWait()
    {
        if (GameManager.Instance.IsCheat) {
            lockWait.gameObject.SetActive(false);
            
            UnlockWait.gameObject.SetActive(true);
            plusWait.gameObject.SetActive(false);
            txtWait.text = "99+";

        }
        else
        {
            if(GameConfig.Data.CurrentLevel <1 || (GameConfig.Data.CurrentLevel == 1 && PlayerPrefs.GetInt(TagsGame.ShowBoosterWait) == 0))
            {
                lockWait.gameObject.SetActive(true);
         
                UnlockWait.gameObject.SetActive(false) ;
                bgTxtWait.gameObject.SetActive(false);
                plusWait.gameObject.SetActive(false);
            }
            else
            {
                lockWait.gameObject.SetActive(false);
              
                UnlockWait.gameObject.SetActive(true) ;
                if (GameConfig.Data.WaitCount <= 0)
                {
                    bgTxtWait.gameObject.SetActive(false);
                    plusWait.gameObject.SetActive(true);
                }
                else
                {
                    plusWait.gameObject.SetActive(false );
                    bgTxtWait.gameObject.SetActive(true);
                    txtWait.text = GameConfig.Data.WaitCount <= 99 ? string.Concat(GameConfig.Data.WaitCount) : "99+";
                }
            }
        }
    }

    public void OnShowSuck()
    {
        if (GameManager.Instance.IsCheat)
        {
            lockSuck.gameObject.SetActive(false);
            UnlockSuck.gameObject.SetActive(true);
            plusSuck.gameObject.SetActive(false);
            txtSuck.text = "99+";
        }
        else
        {
            if (GameConfig.Data.CurrentLevel < 3 ||
                (GameConfig.Data.CurrentLevel == 3 && PlayerPrefs.GetInt(TagsGame.ShowBoosterSuck) == 0))
            {
                lockSuck.gameObject.SetActive(true);
                UnlockSuck.gameObject.SetActive(false);
                bgTxtSuck.gameObject.SetActive(false);
                plusSuck.gameObject.SetActive(false);
            }
            else if (GameConfig.Data.SuckCount == 0)
            {
                lockSuck.gameObject.SetActive(false);
                UnlockSuck.gameObject.SetActive(true);
                bgTxtSuck.gameObject.SetActive(false);
                plusSuck.gameObject.SetActive(true);
            }
            else
            {
                lockSuck.gameObject.SetActive(false);
                UnlockSuck.gameObject.SetActive(true);
                plusSuck.gameObject.SetActive(false);
                bgTxtSuck.gameObject.SetActive(true);
                txtSuck.text = GameConfig.Data.SuckCount <= 99 ? GameConfig.Data.SuckCount.ToString() : "99+";
            }
        }
    }


    public void OnShowUFO()
    {
        if (GameManager.Instance.IsCheat)
        {
            lockUFO.gameObject.SetActive(false);
          
            UnlockUFO.gameObject.SetActive(true);
            plusUFO.gameObject.SetActive(false);
            txtUFO.text = "99+";

        }
        else
        {
            if (GameConfig.Data.CurrentLevel < 4 || (GameConfig.Data.CurrentLevel == 4 && PlayerPrefs.GetInt(TagsGame.ShowBoosterUFO) == 0))
            {
                lockUFO.gameObject.SetActive(true);
                
                UnlockUFO.gameObject.SetActive(false);
                bgTxtUFO.gameObject.SetActive(false);
                plusUFO.gameObject.SetActive(false);
            }
            else if (GameConfig.Data.UFOCount == 0)
            {
                lockUFO.gameObject.SetActive(false);
               
                UnlockUFO.gameObject.SetActive(true);
                bgTxtUFO.gameObject.SetActive(false);
                plusUFO.gameObject.SetActive(true);
                
                
            }
            else
            {
                lockUFO.gameObject.SetActive(false);
                plusUFO.gameObject.SetActive(false);
                bgTxtUFO.gameObject.SetActive(true);
                UnlockUFO.gameObject.SetActive(true);
                txtUFO.text = GameConfig.Data.UFOCount <= 99 ? string.Concat(GameConfig.Data.UFOCount) : "99+";
            }
        }
    }

   

    public void ActionShowBooster(BoosterType boostersType,bool isBuy)
    {
        
        if (boostersType == BoosterType.Wait) {
            rectIconWaitMove.anchoredPosition = Vector2.zero;
            rectIconWaitMove.localScale = Vector2.zero;

            Sequence sq = DOTween.Sequence();
            sq.Append(rectIconWaitMove.transform.DOScale(Vector3.one, 0.4f).SetEase(Ease.OutBack));
            sq.Append(rectIconWaitMove.DOMoveX(targetWait.position.x, 0.4f).SetEase(Ease.Linear).OnComplete(() => {
                rectIconWaitMove.localScale = Vector3.zero;
                if (!isBuy)
                {
                    
                    GameConfig.Data.WaitCount = 2;
                    lockWait.gameObject.SetActive(false);
                    UnlockWait.gameObject.SetActive(true);
                    plusWait.gameObject.SetActive(false);
                    txtWait.text = string.Concat(2);
                }
                else
                {
                    
                    OnShowWait();
                }
               
            }));

            
            sq.Join(rectIconWaitMove.DOMoveY(targetWait.position.y, 0.4f).SetEase(Ease.InCubic));

          
            sq.Append(targetWait.DOAnchorPosY(targetWait.anchoredPosition.y - 20, 0.1f));
            sq.Append(targetWait.DOAnchorPosY(targetWait.anchoredPosition.y, 0.1f));
            if (!isBuy)
            {
                sq.OnComplete(() => {
                    //ShowTutorial
                    PlayerPrefs.SetInt(TagsGame.ShowBoosterWait, 1);
                    OnShowTutorial(BoosterType.Wait, true);
                });
            }
            

        }
        if (boostersType == BoosterType.Suck)
        {
            rectIconSuckMove.anchoredPosition = Vector2.zero;
            rectIconSuckMove.localScale = Vector2.zero;

            Sequence sq = DOTween.Sequence();
            sq.Append(rectIconSuckMove.transform.DOScale(Vector3.one, 0.4f).SetEase(Ease.OutBack));
            sq.Append(rectIconSuckMove.DOMoveX(targetSuck.position.x, 0.4f).SetEase(Ease.Linear).OnComplete(() => {
                rectIconSuckMove.localScale = Vector3.zero;
                if (!isBuy)
                {
                   
                    GameConfig.Data.SuckCount = 2;
                    lockSuck.gameObject.SetActive(false);
                    UnlockSuck.gameObject.SetActive(true);
                    plusSuck.gameObject.SetActive(false);
                    txtSuck.text = string.Concat(2);
                }
                else
                {
                    OnShowSuck();
                }
                
            }));

            sq.Join(rectIconSuckMove.DOMoveY(targetSuck.position.y, 0.4f).SetEase(Ease.InCubic));
            

            sq.Append(targetSuck.DOAnchorPosY(targetSuck.anchoredPosition.y - 20, 0.1f));
            sq.Append(targetSuck.DOAnchorPosY(targetSuck.anchoredPosition.y, 0.1f));

            if (!isBuy)
            {
                sq.OnComplete(() => {
                    //ShowTutorial
                    GameConfig.Data.SuckCount--;
                    PlayerPrefs.SetInt(TagsGame.ShowBoosterSuck, 1);
                    OnShowTutorial(BoosterType.Suck, true);
                });
            }
            

        }
        if (boostersType == BoosterType.UFO)
        {
            rectIconUFOMove.anchoredPosition = Vector2.zero;
            rectIconUFOMove.localScale = Vector2.zero;

            Sequence sq = DOTween.Sequence();
            sq.Append(rectIconUFOMove.transform.DOScale(Vector3.one, 0.4f).SetEase(Ease.OutBack));
            sq.Append(rectIconUFOMove.DOMoveX(targetUFO.position.x, 0.4f).SetEase(Ease.Linear).OnComplete(() => {
                rectIconUFOMove.localScale = Vector3.zero;
                if (!isBuy) {
                    
                    GameConfig.Data.UFOCount = 2;
                    lockUFO.gameObject.SetActive(false);
                    UnlockUFO.gameObject.SetActive(true);
                    plusUFO.gameObject.SetActive(false);
                    txtUFO.text = string.Concat(2);
                }
                else
                {   
                    OnShowUFO();
                }
                
            }));

            sq.Join(rectIconUFOMove.DOMoveY(targetUFO.position.y, 0.4f).SetEase(Ease.InCubic));
          

            sq.Append(targetUFO.DOAnchorPosY(targetUFO.anchoredPosition.y - 20, 0.1f));
            sq.Append(targetUFO.DOAnchorPosY(targetUFO.anchoredPosition.y, 0.1f));
            if (!isBuy) {
                sq.OnComplete(() => {
                    //ShowTutorial
                    OnShowTutorial(BoosterType.UFO, true);
                    GameConfig.Data.UFOCount--;
                    PlayerPrefs.SetInt(TagsGame.ShowBoosterUFO, 1);
                });
            }
            

        }
       
    }

    [Header("Tutorial Booster")]
    [SerializeField] private RectTransform currentRectBooster;
    [SerializeField] private RectTransform tutRectBooster;
    [SerializeField] private RectTransform tutRectParentBooster;
    [SerializeField] private RectTransform rectBgTut;
    [SerializeField] private Text txtTut;
    [SerializeField] private RectTransform hand;
    public bool tut;

    public void OnShowTutorial(BoosterType boostersType,bool on)
    {
        tutRectBooster.gameObject.SetActive(on);
        
        if (on)
        {
            
            if (boostersType == BoosterType.Wait)
            {
                
                btnWait.rectTransform.SetParent(tutRectParentBooster);
                hand.transform.localPosition = btnWait.rectTransform.localPosition;
                rectBgTut.transform.localPosition = btnWait.rectTransform.localPosition;
                hand.anchoredPosition += Module.ReturnVector2(90, 100);
                rectBgTut.anchoredPosition += Module.ReturnVector2(60, 250);
                txtTut.text = "Add stickman slot";
                hand.transform.SetAsLastSibling();
            }
            if(boostersType == BoosterType.Suck)
            {
               
                btnSuck.rectTransform.SetParent(tutRectParentBooster);
                hand.transform.localPosition = btnSuck.rectTransform.localPosition;
                rectBgTut.transform.localPosition = btnSuck.rectTransform.localPosition;
                hand.anchoredPosition += Module.ReturnVector2(90, 100);
                rectBgTut.anchoredPosition += Module.ReturnVector2(60, 250);
                txtTut.text = "Click on the Hole to attract the stickman next to the Hole";
                hand.transform.SetAsLastSibling();
            }
            if(boostersType == BoosterType.UFO)
            {
               
                btnUFO.rectTransform.SetParent(tutRectParentBooster);
                hand.transform.localPosition = btnUFO.rectTransform.localPosition;
                rectBgTut.transform.localPosition = btnUFO.rectTransform.localPosition;
                hand.anchoredPosition += Module.ReturnVector2(90, 100);
                rectBgTut.anchoredPosition += Module.ReturnVector2(60, 250);
                txtTut.text = "Click on StickMan to call UFO to suck stickman and push him out of the hole";
                hand.transform.SetAsLastSibling();
            }
        }
        else
        {
            
            if (boostersType == BoosterType.Wait)
            {
                tut = false;
                btnWait.rectTransform.SetParent (currentRectBooster);
                tutRectBooster.gameObject.SetActive(false);
            }
            if(boostersType == BoosterType.Suck)
            {
             
                btnSuck.rectTransform.SetParent(currentRectBooster);
                tutRectBooster.gameObject.SetActive(false);
            }if(boostersType == BoosterType.UFO)
            {
               
                btnUFO.rectTransform.SetParent(currentRectBooster);
                tutRectBooster.gameObject.SetActive(false);
            }

        }
    }


}
