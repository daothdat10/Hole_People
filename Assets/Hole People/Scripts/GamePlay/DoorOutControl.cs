using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DoorOutControl : MonoBehaviour
{
    [SerializeField] private Renderer render;
    [SerializeField] private Renderer renderHole;
    private ColorType colorType;
    private DoorType doorType;
    private SlotType slotType;
    public List<StickManControl> listStickMan = new List<StickManControl>();
    public Transform trfUFO;
    public int i, j;
    public bool isPush;
    
    private int slot;
    private int slotTxt;
    [SerializeField] private TextMeshPro txtNum;
    public bool isDropping;
   
    public void CallStart(DoorOutGridData data, int i, int j)
    {
        Init(i, j);
        listStickMan.Clear();
        //decreaseQueue.Clear();
        previousStickmanCount = 0; 
        trfUFO.transform.localScale = Vector3.zero;
        colorType = data.colorType;
       
        slotType = data.slotType;
        slot = InitSlot();
        DOTween.Kill(txtNum);
        slotTxt = InitSlot();
        txtNum.text = slotTxt.ToString();

        isPush = false;
        isDropping = false;
        //isDecreasing=false;
        render.material = GameManager.Instance.listColor[(int)colorType];
        renderHole.material = GameManager.Instance.listColorHole[(int)colorType];
        
    }

   /* private Queue<int> decreaseQueue = new Queue<int>();
    private bool isDecreasing = false;*/

    public void UpDateTxtNum()
    {
        int startValue = slotTxt;
        int endValue = slotTxt - 1;
        slotTxt = endValue;
        txtNum.text = string.Concat( slotTxt);
       /* decreaseQueue.Enqueue(1);

        if (!isDecreasing)
            StartCoroutine(ProcessDecreaseQueue());*/
    }

   /* private IEnumerator ProcessDecreaseQueue()
    {
        isDecreasing = true;

        while (decreaseQueue.Count > 0)
        {
            decreaseQueue.Dequeue();

            int startValue = int.Parse(txtNum.text);
            int endValue = startValue - 1;

            DOVirtual.Int(startValue, endValue, 0.25f, value =>
            {
                txtNum.text = value.ToString();
            }).SetTarget(txtNum);


            yield return new WaitForSeconds(0.15f);
        }

        isDecreasing = false;
    }
*/


    public void Init(int _i, int _j)
    {
        this.i = _i;
        this.j = _j;
    }

    public int GetSlot()
    {
        return slot;
    }

    public int InitSlot()
    {
        switch (slotType)
        {
            case SlotType.Slot16:
                return 16;
            case SlotType.Slot32:
                return 32;
        }
        return 16;
    }

    public ColorType GetColor()
    {
        return colorType;
    }

    public DoorType GetDoorType()
    {
        return doorType;
    }
    // Trong class DoorOutControl
    public bool IsFull()
    {
        return listStickMan.Count >= slot;
    }
    public void AddStickman(StickManControl stickman)
    {
        UpDateTxtNum();
        
        listStickMan.Add(stickman);

        if (listStickMan.Count >= slot)
        {
            return;
        }
    }

    public void OnHide()
    {
        
        gameObject.SetActive(false);
    }


    public void PushContron()
    {
        if (isDropping) return;
        isDropping = true;

        trfUFO.DOScale(Vector3.one, 0.2f).SetEase(Ease.OutBack);
        StartCoroutine(DropBatchRoutine());
    }

    private int previousStickmanCount = 0;
    public bool hasDropped = false;

    private IEnumerator DropBatchRoutine()
    {
        isDropping = true;
        transform.DOScale(Vector3.one * 1.1f, 0.25f).SetEase(Ease.OutBounce);
        List<StickManControl> newStickmen = new List<StickManControl>();

        for (int i = previousStickmanCount; i < listStickMan.Count; i++)
        {
            if (listStickMan[i].gameObject.activeInHierarchy && !newStickmen.Contains(listStickMan[i]))
                newStickmen.Add(listStickMan[i]);
        }

        previousStickmanCount = listStickMan.Count;

        if (newStickmen.Count == 0)
        {
            isDropping = false;
            yield break;
        }

        foreach (var stick in newStickmen)
        {
            if (!stick.gameObject.activeInHierarchy) continue;


            /* if (stick.transform.localScale.sqrMagnitude > 0.001f)
                 continue;*/

            stick.transform.SetParent(this.transform);

            Vector3 startOffset = new Vector3(
                Module.EasyRandom(-0.25f, 0.25f),
                -1f,
                Module.EasyRandom(-0.1f, 0.15f)
            );
            stick.transform.localPosition = trfUFO.localPosition + startOffset;

            Vector3 endOffset = new Vector3(
                Module.EasyRandom(-0.5f, 0.5f),
                Module.EasyRandom(-8f, -12f),
                Module.EasyRandom(-0.1f, 0.25f)
            );

            // Drop từng stickman riêng
            stick.transform
                .DOLocalMove(trfUFO.localPosition + endOffset, 0.35f)
                .SetEase(Ease.OutQuad)
                .OnComplete(() =>
                {
                    stick.On = false;
                    stick.gameObject.SetActive(false);

                });
            SoundManager.Instance.PlayFx(5);
            stick.transform.DOScale(Vector3.one, 0.1f).SetEase(Ease.OutSine);

            yield return new WaitForSeconds(0.05f);
        }
        transform.DOScale(Vector3.one, 0.25f).SetEase(Ease.InBounce);
        

        bool hasUndropped = false;
        for (int i = 0; i < listStickMan.Count; i++)
        {
            
            if (listStickMan[i].isPushDoorOut && listStickMan[i].gameObject.activeInHierarchy && listStickMan[i].isOutCell)
            {

                hasUndropped = true;
                break;
            }
        }

        if (hasUndropped)
        {
            StartCoroutine(DropBatchRoutine());
        }
        yield return new WaitForSeconds(1f);
        trfUFO.DOScale(Vector3.zero, 0.3f).SetEase(Ease.InQuint).OnComplete(() =>
        {
            isDropping = false;
            isPush = true;
            if (listStickMan.Count >= GetSlot())
            {
                OnHide();
                DOVirtual.DelayedCall(0.01f, () =>
                {
                    if (LevelControl.Instance.CheckWin())
                        LevelControl.Instance.OnWin();
                    LevelControl.Instance.MovePos();
                });
            }
        });

    }




    private void OnEnable()
    {
        LevelControl.OnSendStickman += HandleReceivedStickman;
    }

    private void OnDisable()
    {
        LevelControl.OnSendStickman -= HandleReceivedStickman;
    }

    /// <summary>
    /// Request stickman từ WaitControl
    /// Chỉ request nếu door đang active và cần thêm stickman
    /// </summary>
    public void RequestStickman()
    {
        if (listStickMan.Count >= GetSlot()) return;
        if (isDropping) return;
        int columnCount = LevelControl.Instance.GridDoorOut.GetLength(1);

        bool isInRow1 = false;
        for (int col = 0; col < columnCount; col++)
        {
            if (this == LevelControl.Instance.GridDoorOut[0, col])
            {
                isInRow1 = true;
                break;
            }
        }

        if (!isInRow1)
            return;

        LevelControl.RaiseRequestStickman(colorType, this);
    }



    private void HandleReceivedStickman(StickManControl stick, DoorOutControl door)
    {
        if (door != this) return;
        stick.anim.SetTrigger("Run");
        if (isDropping) return;
        if (stick.GetColor() != door.GetColor()) return;
        if (listStickMan.Count > GetSlot()) return;

        if (!listStickMan.Contains(stick))
        {
            AddStickman(stick);
        }

        stick.transform.SetParent(door.transform);

        Sequence sq = DOTween.Sequence();

        Vector3 randomOffset = new Vector3(
            Random.Range(-0.5f, 0.5f),
            0,
            Random.Range(-0.5f, 0.5f)
        );

        Vector3 dir = (stick.transform.localPosition - Vector3.zero).normalized;
        Vector3 start = Vector3.zero + dir * 2.1f + randomOffset;

        Vector3 midOffset = new Vector3(
            Random.Range(-0.5f, 0.5f),
            15,
            Random.Range(-0.5f, 0.5f)
        );

        Vector3 mid = (start + Vector3.zero) / 2f + midOffset;

        Vector3 endOffset = new Vector3(0, -7, Random.Range(0, 0.5f));
        Vector3 end = Vector3.zero + endOffset;

        // --- bước 1: chạy vào vị trí bắt đầu ---
        sq.Append(stick.transform.DOLocalMove(start, 0.3f).SetEase(Ease.InOutSine)
            .OnUpdate(() =>
            {
                Vector3 lookDir = door.transform.position - stick.transform.position;
                lookDir.y = 0;
                if (lookDir != Vector3.zero)
                {
                    Quaternion targetRot = Quaternion.Euler(
                        stick.transform.rotation.eulerAngles.x,
                        Quaternion.LookRotation(lookDir).eulerAngles.y,
                        stick.transform.rotation.eulerAngles.z
                    );
                    stick.transform.rotation = targetRot;
                }
            })
        );

        stick.anim.SetTrigger("Jump");

        // --- bước 2: bay theo Lerp (thay cho DOLocalPath) ---
        float duration = 1f;
        float t = 0f;
        sq.Append(
            DOTween.To(() => t, x => {
                t = x;
                // Lerp 3 điểm tạo đường cong mềm (parabolic)
                Vector3 a = Vector3.Lerp(start, mid, t);
                Vector3 b = Vector3.Lerp(mid, end, t);
                stick.transform.localPosition = Vector3.Lerp(a, b, t);
            }, 1f, duration)
            .SetEase(Ease.OutQuad)
        );

        // --- hoàn tất ---
        sq.OnComplete(() =>
        {
            isPush = true;
            stick.gameObject.SetActive(false);

            if (listStickMan.Count >= GetSlot())
            {
                OnHide();

                if (LevelControl.Instance.CheckWin())
                    LevelControl.Instance.OnWin();

                LevelControl.Instance.MovePos();
            }
        });
    }




}
