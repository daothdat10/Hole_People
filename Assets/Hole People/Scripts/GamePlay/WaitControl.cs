using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Random = UnityEngine.Random;

public class WaitControl : MonoBehaviour
{
    [SerializeField] private List<Transform> point;
    public List<StickManControl> listStickMan = new List<StickManControl>();
    

    [SerializeField] private Transform trfUFO;
    public SlotType slotType;
    public int slot;

    public int slotTxtNum;
    public bool isDropping = false;
    public TextMeshPro txtNum;

    // Trong WaitControl.cs
    public void CallStart(WaitData data)
    {
        listStickMan.Clear();
        
        isDropping = false; 
        slotType = data.slotType;
        slot = InitSlot();
        slotTxtNum = slot;
        txtNum.text = string.Concat(slot);
        
        trfUFO.localScale = Vector3.zero; 
    }

    public void UpdateNumtxt()
    {
        slotTxtNum++;
        txtNum.text = string.Concat(slotTxtNum);
    }

    public void AddStickMan(StickManControl stickman)
    {
        if (listStickMan.Count >= point.Count)
        {
           
            return;
        }

        listStickMan.Add(stickman);
        stickman.transform.SetParent(this.transform);

    }


    public void RemoveStickMan(StickManControl stickman)
    {
        if (listStickMan.Contains(stickman))
            listStickMan.Remove(stickman);
    }

    public int GetSlot() => slot;

    public int InitSlot()
    {
        switch (slotType)
        {
            case SlotType.Slot16: return 16;
            case SlotType.Slot32: return 32;
            default: return 16;
        }
    }

    /// <summary>
    /// Gọi Drop - chạy ngay, không xếp hàng.
    /// </summary>
    public void DropWait()
    {
        Sequence sq = DOTween.Sequence();
        sq.Append(trfUFO.DOScale(Vector3.one, 0.15f).SetEase(Ease.OutBack));
        if (!isDropping)
        {
           
            StartCoroutine(DropWaitInternal());
        }

           


        sq.Append(trfUFO.DOScale(Vector3.zero, 0.25f).SetEase(Ease.InBack));
    }

    private IEnumerator DropWaitInternal()
    {
       

        isDropping = true;
        StartCoroutine(IESoundDrop(listStickMan.Count));
        Sequence sq = DOTween.Sequence();

        for (int i = 0; i < listStickMan.Count; i++)
        {
            StickManControl stick = listStickMan[i];
            if (stick.isWait)
            {
                continue;
            }

            Vector3 startPos = trfUFO.localPosition - Vector3.up * 1f;
            Vector3 endPos = point[Mathf.Min(i, point.Count - 1)].localPosition;

            stick.isWait = true;

            // dùng biến local tránh capture lỗi closure
            StickManControl currentStick = stick;
            Vector3 start = startPos;
            Vector3 end = endPos;

            sq.AppendCallback(() =>
            {

                slotTxtNum--;
                txtNum.text = string.Concat(slotTxtNum);

                currentStick.gameObject.SetActive(true);
                currentStick.transform.localPosition = start;
                currentStick.transform.localScale = Vector3.one;
                currentStick.transform.gameObject.SetActive(true);

                Sequence sqStick = DOTween.Sequence();

                sqStick.Append(currentStick.transform.DOLocalJump(end, 0.5f, 1, 0.25f)
                    .SetEase(Ease.OutQuad)
                    .OnComplete(() =>
                    {
                        currentStick.On = false;
                        currentStick.anim.SetTrigger("Idle");
                        currentStick.transform.localRotation = Quaternion.Euler(0, 0, 0);
                    }));

                sqStick.Join(currentStick.transform.DOLocalRotate(new Vector3(0, 130f, 0), 0));
            });

            //sq.AppendInterval(0.02f);
        }

        bool done = false;
        sq.OnComplete(() =>
        {
            done = true;
        });

        yield return new WaitUntil(() => done);

        yield return new WaitForSeconds(0.1f);
        isDropping = false;


        // Kiểm tra có stick mới chưa drop không
        bool hasUndroppedStick = false;
        foreach (var stick in listStickMan)
        {
            if (!stick.isWait)
            {
                hasUndroppedStick = true;
                break;
            }
        }

        if (hasUndroppedStick && !isDropping)
        {         
            StartCoroutine(DelayDropCheck());
        }

    }
    private IEnumerator DelayDropCheck()
{
    yield return new WaitForSeconds(0.1f);
    if (!isDropping)
        DropWait();
}

    private IEnumerator IESoundDrop(int count)
    {
        for (int i = 0; i < count; i++)
        {
            SoundManager.Instance.PlayFx(5);
            yield return new WaitForSeconds(0.03f);
        }
    }

    private void OnEnable()
    {
        LevelControl.OnRequestStickman += HandleStickmanRequest;
    }

    private void OnDisable()
    {
        LevelControl.OnRequestStickman -= HandleStickmanRequest;
    }

    /// <summary>
    /// Xử lý request từ DoorOut - Gửi tất cả stickman cùng màu
    /// </summary>
    private void HandleStickmanRequest(ColorType color, DoorOutControl door)
    {
        if (!LevelControl.Instance.GamePlaying) return;
        if (LevelControl.Instance.PeningGame) return;
        if (!GameControl.Instance.isGamePlay) return;

        int available = door.GetSlot() - door.listStickMan.Count;
        if (available <= 0) return;

        int sentCount = 0;
       
        for (int i = listStickMan.Count - 1; i >= 0; i--)
        {
            if (sentCount >= available) break;

            var stick = listStickMan[i];
            
            if (stick.GetColor() == color)
            {
                listStickMan.RemoveAt(i);
                slotTxtNum++;
                
                txtNum.text = string.Concat(slotTxtNum);
                
               
                    LevelControl.RaiseSendStickman(stick, door);
                
                
                sentCount++;
            }
        }
    }
    
   

}
