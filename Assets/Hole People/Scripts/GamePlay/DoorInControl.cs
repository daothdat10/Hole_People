using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorInControl : MonoBehaviour
{
    public List<StickManControl> listStickman = new List<StickManControl>();

    [SerializeField] private Renderer render;
    public ColorType colorType;
    public SlotType slotType;
    public Vector2Int currentCell;

    private int slot;
    private bool isProcessing = false;
    private int localMovingCount = 0;
    private float lastClickTime = 0f;
    private const float CLICK_COOLDOWN = 0.35f;

    [SerializeField] private Transform trfDoorBlack;
    [SerializeField] private Renderer renderHole;
    public List<Transform> listCellShadow = new List<Transform>();
    public List<CellControl> listDoorCellObjects = new List<CellControl>();


    //=====================================================
    // INIT
    //=====================================================
    public void CallStart(DoorInGridData data)
    {
        listStickman.Clear();
        ActiveCellShadow();
        localMovingCount = 0;
        isProcessing = false;
        lastClickTime = 0f;

        colorType = data.colorType;
        slotType = data.slotType;
        render.material = GameManager.Instance.listColor[(int)colorType];
        renderHole.material = GameManager.Instance.listColorHole[(int)colorType];
        slot = InitSlot();
        SpawnDoorBlack();
        currentCell = LevelControl.Instance.GetNearestCell(transform.localPosition);
        SetDoorIn(currentCell);
        RegisterDoorArea();
    }

    public int InitSlot()
    {
        switch (slotType)
        {
            case SlotType.Slot32: return 32;
            case SlotType.Slot16:
            default: return 16;
        }
    }

    public void RegisterDoorArea()
    {
        listDoorCellObjects.Clear();

        foreach (var shadow in listCellShadow)
        {
            if (shadow == null) continue;

            Vector2Int cellPos = LevelControl.Instance.GetNearestCell(shadow.localPosition);

            if (!LevelControl.Instance.IsInsideGrid(cellPos))
                continue;

            int index = LevelControl.Instance.GridCell[cellPos.x, cellPos.y];
            if (index < 0 || index >= LevelControl.Instance.listCell.Count)
                continue;

            CellControl cell = LevelControl.Instance.listCell[index];
            if (cell == null) continue;

            cell.cellType = CellType.Door;
            listDoorCellObjects.Add(cell);
        }
    }

    private void SpawnDoorBlack()
    {
        float startX = transform.localPosition.x - 1.5f;
        float startY = transform.localPosition.z + 1.5f;

        for (int i = 0; i < 4; i++)
        {
            for (int j = 0; j < 4; j++)
            {
                Transform go = Instantiate(trfDoorBlack, Vector3.zero, Quaternion.identity, LevelControl.Instance.trfCell);
                go.transform.localPosition = Module.ReturnVector3(startX + j, 0.1f, startY - i);
                listCellShadow.Add(go);
            }
        }
    }

    public void ActiveCellShadow()
    {
        for (int i = 0; i < listCellShadow.Count; i++)
        {
            if (listCellShadow[i] != null)
                Destroy(listCellShadow[i].gameObject);
        }
        listCellShadow.Clear();
    }

    //=====================================================
    // MOVING COUNT
    //=====================================================
    public void IncreaseLocalMoving()
    {
        localMovingCount++;
    }

    public void DecreaseLocalMoving()
    {
        localMovingCount--;
        localMovingCount = Mathf.Max(0, localMovingCount);

        if (localMovingCount <= 0)
        {
            StartCoroutine(DelayedPush());
        }
    }

    private IEnumerator DelayedPush()
    {
        yield return null;
        PushStickmenOut();
    }

    //=====================================================
    // GETTERS
    //=====================================================
    public int GetSlot() => slot;
    public ColorType GetColor() => colorType;

    //=====================================================
    // STICKMAN MANAGEMENT
    //=====================================================
    public void AddStickMan(StickManControl stickMan)
    {
        if (stickMan == null) return;
        if (!listStickman.Contains(stickMan))
            listStickman.Add(stickMan);
    }

    public void RemoveStickMan(StickManControl stickman)
    {
        if (stickman != null)
            listStickman.Remove(stickman);
    }

    public List<StickManControl> BreakOut()
    {
        return listStickman;
    }

    public void OnHide()
    {
        ActiveCellShadow();
        gameObject.SetActive(false);
    }

    //=====================================================
    // CLICK HANDLER
    //=====================================================
    private void OnMouseDown()
    {
        if (!LevelControl.Instance.GamePlaying) return;
        if (!GameControl.Instance.isGamePlay) return;
        if (LevelControl.Instance.PeningGame) return;
        if (UIControl.Instance.tut) return;
       

        // Kiểm tra cooldown để tránh click spam
        if (Time.time - lastClickTime < CLICK_COOLDOWN)
            return;

        // Animation click
        transform.DOScale(Vector3.one * 1.1f, 0.1f).SetEase(Ease.OutBounce).OnComplete(() =>
        {
            transform.DOScale(Vector3.one, 0.1f).SetEase(Ease.InBounce);
        });

        // Xử lý collect stickman
        if (!isProcessing && !UIControl.Instance.isSuck)
        {
            lastClickTime = Time.time;
            StartCoroutine(ProcessOnce());
        }

        // Xử lý suck
        if (UIControl.Instance.isSuck)
        {
            UIControl.Instance.isSuck = false;
            GameConfig.Data.SuckCount--;
            LevelControl.Instance.UseSuck(this);
        }
    }

    private IEnumerator ProcessOnce()
    {
        isProcessing = true;
        CollectStickmen();
        yield return null;
        isProcessing = false;
    }

    //=====================================================
    // COLLECT STICKMEN
    //=====================================================
    private void CollectStickmen()
    {
        List<StickManControl> candidates = new List<StickManControl>();
        List<StickManControl> allStickmen = LevelControl.Instance.listStickMan;

        // Tìm các stickman hợp lệ
        for (int i = 0; i < allStickmen.Count; i++)
        {
            StickManControl stick = allStickmen[i];

            if (stick == null) continue;
            if (GetColor() != stick.GetColor()) continue;
            if (stick.isMoving) continue;
            if (!stick.gameObject.activeInHierarchy) continue;
            if (listStickman.Contains(stick)) continue;

            candidates.Add(stick);
        }

        if (candidates.Count == 0)
            return;

        // Sắp xếp theo khoảng cách
        Vector3 doorPos = transform.localPosition;
        candidates.Sort((a, b) =>
        {
            float distA = Vector3.Distance(a.transform.localPosition, doorPos);
            float distB = Vector3.Distance(b.transform.localPosition, doorPos);
            return distA.CompareTo(distB);
        });

        // Thu thập stickman
        for (int i = 0; i < candidates.Count; i++)
        {
            if (listStickman.Count >= GetSlot())
                break;
           
            StickManControl stick = candidates[i];
            bool hasPath = stick.TryFindAndMove(doorPos, this);
            if (hasPath)
            {
                AddStickMan(stick);
            }
            
        }
    }

    public void PushStickmenOut()
    {
        List<StickManControl> readyToPush = new List<StickManControl>();

        for (int i = listStickman.Count - 1; i >= 0; i--)
        {
            StickManControl s = listStickman[i];

            if (s == null)
            {
                listStickman.RemoveAt(i);
                continue;
            }

            if (s.transform.localScale.sqrMagnitude <= 0.001f && !s.isMoving)
            {
                readyToPush.Add(s);
            }
        }

        if (readyToPush.Count == 0)
            return;

        TryPushToDoorOut(readyToPush);

        TryPushToWait(readyToPush);

        if (readyToPush.Count > 0)
        {
            LevelControl.Instance.OnLose(); 
        }
    }


    private void TryPushToDoorOut(List<StickManControl> readyToPush)
    {
        for (int col = 0; col < LevelControl.Instance.widthDoorOut; col++)
        {
            for (int row = 0; row < LevelControl.Instance.heightDoorOut; row++)
            {
                DoorOutControl door = LevelControl.Instance.GridDoorOut[row, col];
                if (door == null) continue;
                if (door.GetColor() != GetColor()) break;

                int available = door.GetSlot() - door.listStickMan.Count;
                if (available <= 0) continue;

                int toAdd = Mathf.Min(available, readyToPush.Count);

                for (int k = 0; k < toAdd; k++)
                {
                    StickManControl stick = readyToPush[0];
                    readyToPush.RemoveAt(0);
                    RemoveStickMan(stick);
                    door.AddStickman(stick);
                }

                if (toAdd > 0)
                {
                    door.trfUFO.gameObject.SetActive(true);
                    door.PushContron();
                }

                if (readyToPush.Count == 0)
                    return;
            }
        }
    }

    private void TryPushToWait(List<StickManControl> readyToPush)
    {
        HashSet<WaitControl> modifiedWaits = new HashSet<WaitControl>();

        for (int i = readyToPush.Count - 1; i >= 0; i--)
        {
            StickManControl stick = readyToPush[i];

            if (stick == null)
            {
                readyToPush.RemoveAt(i);
                continue;
            }

            if (!LevelControl.Instance.listStickMan.Contains(stick))
                continue;

            WaitControl waitTarget = FindAvailableWaitForStick(stick);
            if (waitTarget == null) continue;

            if (!waitTarget.listStickMan.Contains(stick))
            {
                waitTarget.AddStickMan(stick);
                RemoveStickMan(stick);
                modifiedWaits.Add(waitTarget);
                readyToPush.RemoveAt(i);
            }
        }

        foreach (WaitControl wait in modifiedWaits)
        {
            wait.DropWait();
        }
    }

    private WaitControl FindAvailableWaitForStick(StickManControl stick)
    {
        if (stick == null) return null;

        ColorType stickColor = stick.GetColor();
        List<WaitControl> listWait = LevelControl.Instance.listWait;

        // Tìm wait cùng màu và còn chỗ
        for (int i = 0; i < listWait.Count; i++)
        {
            WaitControl wait = listWait[i];
            if (wait == null) continue;
            if (wait.listStickMan.Count == 0) continue;

            if (wait.listStickMan.Count < wait.GetSlot())
            {
                ColorType waitColor = wait.listStickMan[0].GetColor();
                if (waitColor == stickColor)
                    return wait;
            }
        }

        // Tìm wait trống
        for (int i = 0; i < listWait.Count; i++)
        {
            WaitControl wait = listWait[i];
            if (wait == null) continue;
            if (wait.listStickMan.Count == 0)
                return wait;
        }

        return null;
    }

    //=====================================================
    // VALIDATION
    //=====================================================
    public bool HasAnyValidDirection()
    {
        if (listStickman.Count == 0)
            return false;

        // Kiểm tra DoorOut
        for (int col = 0; col < LevelControl.Instance.widthDoorOut; col++)
        {
            for (int row = 0; row < LevelControl.Instance.heightDoorOut; row++)
            {
                DoorOutControl door = LevelControl.Instance.GridDoorOut[row, col];
                if (door == null) continue;
                if (door.GetColor() != GetColor()) break;

                int available = door.GetSlot() - door.listStickMan.Count;
                if (available > 0)
                    return true;
            }
        }

        // Kiểm tra Wait
        List<WaitControl> listWait = LevelControl.Instance.listWait;
        for (int i = 0; i < listWait.Count; i++)
        {
            WaitControl wait = listWait[i];
            if (wait == null) continue;

            if (wait.listStickMan.Count == 0)
                return true;

            if (wait.listStickMan.Count < wait.GetSlot() &&
                wait.listStickMan[0].GetColor() == GetColor())
                return true;
        }

        return false;
    }

    //=====================================================
    // LOSE HANDLING
    //=====================================================
    public void DropLose()
    {
        LevelControl.Instance.ufoLose.gameObject.SetActive(true);

        for (int i = 0; i < listStickman.Count; i++)
        {
            StickManControl stick = listStickman[i];
            if (stick == null) continue;
            if (stick.isWait) continue;

            stick.transform.localScale = Vector3.one;
            stick.gameObject.SetActive(true);

            Vector3 drop = new Vector3(
                Module.EasyRandom(-2f, 2f),
                2.4f,
                Module.EasyRandom(15f, 17f)
            );

            Sequence sq = DOTween.Sequence();
            sq.Append(stick.transform.DOLocalMove(new Vector3(0, 0, 16), 0.01f));
            sq.Append(stick.transform.DOLocalMove(drop, 0.2f)
                .SetEase(Ease.OutQuad)
                .OnComplete(() =>
                {
                    stick.anim.SetTrigger("Sit");
                    stick.transform.localRotation = Quaternion.Euler(0, 180, 0);
                }));
            sq.Join(stick.transform.DOLocalRotate(new Vector3(0, 130f, 0), 0));
        }
    }

    //=====================================================
    // GRID SETUP
    //=====================================================
    public void SetDoorIn(Vector2Int cell)
    {
        if (cell.x < 0 || cell.y < 0 ||
            cell.x >= LevelControl.Instance.height ||
            cell.y >= LevelControl.Instance.width)
            return;

        int index = LevelControl.Instance.GridCell[cell.x, cell.y];

        if (index >= 0 && index < LevelControl.Instance.listCell.Count)
        {
            var targetCell = LevelControl.Instance.listCell[index];
            targetCell.cellType = CellType.Door;
        }

        LevelControl.Instance.GridCell[cell.x, cell.y] = LevelControl.Instance.listCell.FindIndex(
            c => c.transform.localPosition == transform.localPosition
        );
    }
}