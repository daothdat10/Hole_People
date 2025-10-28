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
    // Trong DoorOutControl.cs
    public void CallStart(DoorOutGridData data, int i, int j)
    {
        listStickMan.Clear();
        previousStickmanCount = 0; // ✅ THÊM DÒNG NÀY
        trfUFO.gameObject.SetActive(false);
        colorType = data.colorType;
        doorType = data.doorType;
        slotType = data.slotType;
        slot = InitSlot();
        slotTxt = slot;
        txtNum.text = string.Concat(slot);
        isPush = false;
        isDropping = false; // ✅ THÊM DÒNG NÀY
        render.material = GameManager.Instance.listColor[(int)colorType];
        renderHole.material = GameManager.Instance.listColorHole[(int)colorType];
        Init(i, j);
    }

    private Queue<int> decreaseQueue = new Queue<int>();
    private bool isDecreasing = false;

    public void UpDateTxtNum()
    {
        int startValue = slotTxt;
        int endValue = slotTxt - 1;
        slotTxt = endValue;

        decreaseQueue.Enqueue(1);

        if (!isDecreasing)
            StartCoroutine(ProcessDecreaseQueue());
    }

    private IEnumerator ProcessDecreaseQueue()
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
            });

            yield return new WaitForSeconds(0.15f);
        }

        isDecreasing = false;
    }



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

    private int previousStickmanCount = 0; // Thêm biến này vào class

    private IEnumerator DropBatchRoutine()
    {
        // Chỉ lấy những stickman MỚI được thêm vào
        List<StickManControl> newStickmen = new List<StickManControl>();
        for (int i = previousStickmanCount; i < listStickMan.Count; i++)
        {
            if (listStickMan[i].gameObject.activeInHierarchy)
                newStickmen.Add(listStickMan[i]);
        }

        // Cập nhật số lượng hiện tại
        previousStickmanCount = listStickMan.Count;

        if (newStickmen.Count == 0)
        {
            isDropping = false;
            yield break;
        }

        int index = 0;
        while (index < newStickmen.Count)
        {
            int remainingCount = newStickmen.Count - index;
            int randomBatch = Module.EasyRandom(1, 7);
            int batchCount = Mathf.Min(randomBatch, remainingCount);

            Sequence dropSeq = DOTween.Sequence();

            for (int i = 0; i < batchCount; i++)
            {
                int currentIndex = index + i;
                if (currentIndex >= newStickmen.Count) break;

                StickManControl stick = newStickmen[currentIndex];
                if (stick == null) continue;

                stick.gameObject.SetActive(true);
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
                

                dropSeq.Join(
                    stick.transform.DOLocalMove(trfUFO.localPosition + endOffset, 0.2f)
                        .SetEase(Ease.InQuad)
                        .OnComplete(() => {
                            stick.gameObject.SetActive(false);
                        })
                );

                dropSeq.Join(
                    stick.transform.DOScale(Vector3.one, 0.1f).SetEase(Ease.OutSine)
                );
            }

            yield return dropSeq.WaitForCompletion();
            yield return new WaitForSeconds(0.1f);

            index += batchCount;
        }

        trfUFO.DOScale(Vector3.zero, 0.25f).SetEase(Ease.InBack).OnComplete(() =>
        {
            trfUFO.gameObject.SetActive(false);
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

        if (!listStickMan.Contains(stick)){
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
    Random.Range(3f, 4f),  
    Random.Range(-0.5f, 0.5f)
);

        Vector3 mid = (start + Vector3.zero) / 2f + midOffset;

        Vector3 endOffset = new Vector3(Random.Range(-0.5f, 0.5f), -7, Random.Range(-0.5f, 0.5f));
        Vector3 end = Vector3.zero + endOffset;

        Vector3[] curvePath = new Vector3[] { start, mid, end };

        sq.Append(stick.transform.DOLocalMove(start, 0.25f).SetEase(Ease.InOutSine)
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
       

        sq.Append(stick.transform.DOLocalPath(curvePath, 0.6f, PathType.CatmullRom)
            .SetEase(Ease.OutQuad)
            .SetOptions(false, AxisConstraint.None, AxisConstraint.None)
        );


        sq.OnComplete(() =>
        {
            isPush = true;
            stick.transform.DOScale(Vector3.zero, 0.25f).SetEase(Ease.OutCubic);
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
