using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.ProBuilder.Shapes;

public class DoorInControl : MonoBehaviour
{
    public List<StickManControl> listStickman = new List<StickManControl>();

    [SerializeField] private Renderer render;
    [SerializeField] private Renderer renderKey;
    [SerializeField] private Transform trfDoorBlack;
    [SerializeField] private Renderer renderHole;
    [SerializeField] private Material matBalck;

    public Transform trfParenLock;
    public Transform trfKey;
    public Transform trfLock;

    public ColorType colorType;
    public SlotType slotType;
    public DoorType doorType;
    public Vector2Int currentCell;
    public int Id;
    private int slot;
    private bool isProcessing = false;
    private int localMovingCount = 0;

    public List<GameObject> listCellShadow = new List<GameObject>();
    public List<Renderer> listCellBlackRenderer = new List<Renderer>();
    public List<CellControl> listDoorCellObjects = new List<CellControl>();


    //=====================================================
    // INIT
    //=====================================================
    public void CallStart(DoorInGridData data)
    {
        listStickman.Clear();
        
        localMovingCount = 0;
        isProcessing = false;
        trfLock.SetParent(trfParenLock);
        trfKey.SetParent(trfParenLock);
        trfKey.transform.localPosition = new Vector3(0.28f, 0.717f, 0);
        trfKey.transform.localRotation = Quaternion.Euler(90, 0, 0);
        trfLock.transform.localRotation = Quaternion.Euler(0, 0, 0);
        trfLock.transform.localPosition = new Vector3(0, 0.717f, -0.67f);

        colorType = data.colorType;
        slotType = data.slotType;
        doorType = data.doorType;
        if (doorType == DoorType.Key) {
            Id = data.key.keyID;
            trfKey.gameObject.SetActive(true);
            trfLock.gameObject.SetActive(false);

        }else if (doorType == DoorType.Lock)
        {
            Id = data.lockKey.ID;
            trfKey.gameObject.SetActive(false);
            trfLock.gameObject.SetActive(true);
        }
        else
        {
            Id = 0;
            trfKey.gameObject.SetActive(false);
            trfLock.gameObject.SetActive(false);
        }
        render.sharedMaterial = GameManager.Instance.listColor[(int)colorType];
        renderHole.sharedMaterial = GameManager.Instance.listColorHole[(int)colorType];
        renderKey.sharedMaterial = GameManager.Instance.listColorHole[(int)data.key.keyColor];

        slot = InitSlot();
        SpawnDoorBlack();
        currentCell = LevelControl.Instance.GetNearestCell(transform.localPosition);
        SetDoorIn(currentCell);
        RegisterDoorArea();


    }



    public void ChangeColor()
    {


        render.sharedMaterial = matBalck;
        renderHole.sharedMaterial = matBalck;
    }

    public void ResetColor()
    {
        render.sharedMaterial = GameManager.Instance.listColor[(int)colorType];
        renderHole.sharedMaterial = GameManager.Instance.listColorHole[(int)colorType];
    }

    public void ChangeColorCell()
    {
        for (int i = 0; i < listCellBlackRenderer.Count; i++)
        {

            listCellBlackRenderer[i].sharedMaterial.color = new Color32(0x11, 0x25, 0x30, 0xFF);
        }
    }

    public void ResetColorCell()
    {
        for (int i = 0; i < listCellBlackRenderer.Count; i++)
        {

            listCellBlackRenderer[i].sharedMaterial.color = new Color32(0x1E, 0x71, 0x9D, 0xFF);
        }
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

        for (int i = 0; i < listCellShadow.Count; i++)
        {
            var shadow = listCellShadow[i];

            Vector2Int cellPos = LevelControl.Instance.GetNearestCell(shadow.transform.localPosition);

            if (!LevelControl.Instance.IsInsideGrid(cellPos))
                continue;

            int index = LevelControl.Instance.GridCell[cellPos.x, cellPos.y];
            if (index < 0 || index >= LevelControl.Instance.listCell.Count)
                continue;

            CellControl cell = LevelControl.Instance.listCell[index];

            cell.cellType = CellType.Door;
            listDoorCellObjects.Add(cell);
        }
    }


    private void SpawnDoorBlack()
    {
        float startX = transform.localPosition.x - 1.5f;
        float startY = transform.localPosition.z + 1.5f;


        int totalCells = 4 * 4; // 4x4 grid

        for (int index = 0; index < totalCells; index++)
        {
            int i = index / 4; // hàng
            int j = index % 4; // cột

            GameObject go = PoolingGame.Instance.SpawnCellShadow(LevelControl.Instance.trfCell);
            go.transform.localPosition = Module.ReturnVector3(startX + j, 0.1f, startY - i);

            Renderer[] childRenderers = go.GetComponentsInChildren<Renderer>(true);
            for (int k = 0; k < childRenderers.Length; k++)
            {
                listCellBlackRenderer.Add(childRenderers[k]);
            }

            listCellShadow.Add(go.gameObject);
        }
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
        PushStickmenOut();
        //StartCoroutine(DelayedPush());
       
    }

   /* private IEnumerator DelayedPush()
    {
        
        yield return new WaitUntil(() => AllStickmenArrived());
        PushStickmenOut();
    }

    private bool AllStickmenArrived()
    {
        
        foreach (var s in listStickman)
        {
            if (s != null && s.isMoving)
                return false;
        }
        return true;
    }*/


    
    public int GetID()
    {
        return Id;
    }
    public void SetDoorType(DoorType doorType)
    {
        this.doorType = doorType;
    }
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
        gameObject.SetActive(false);
        for(int i = 0; i < listCellShadow.Count; i++)
        {
            listCellShadow[i].gameObject.SetActive(false);
        }
        listCellBlackRenderer.Clear();
        listCellShadow.Clear();
      
        
    }

    private void OnMouseDown()
    {
        if (!LevelControl.Instance.GamePlaying) return;
        if (!GameControl.Instance.isGamePlay) return;
        if (LevelControl.Instance.PeningGame) return;
        if (UIControl.Instance.tut && !UIControl.Instance.useTutorial) return;
        if (UIControl.Instance.userUFO) return;
        

        if (doorType == DoorType.Lock) return;
        SoundManager.Instance.PlayFx(1);
        LevelControl.Instance.CheckKey(this);




        transform.DOScale(Vector3.one * 1.1f, 0.1f).SetEase(Ease.OutBounce).OnComplete(() =>
        {
            transform.DOScale(Vector3.one, 0.1f).SetEase(Ease.InBounce);
        });

        if (!isProcessing && !UIControl.Instance.isSuck && listStickman.Count==0)
        {
            StartCoroutine(ProcessOnce());
        }

        if (UIControl.Instance.isSuck)
        {
            if (!UIControl.Instance.tut && !UIControl.Instance.useTutorial)
            {
                GameConfig.Data.SuckCount--;
                
            }
            UIControl.Instance.OnShowSuck();
            UIControl.Instance.isSuck = false;
            UIControl.Instance.tut = false;
            LevelControl.Instance.UseSuck(this);
            LevelControl.Instance.ResetColorSuck();
            UIControl.Instance.useTutorial = false;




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
            if (stick.isSucking) continue;
            if (stick.stickManType == StickManType.Hidden) continue;
            if (stick.stickManType == StickManType.Frozen) continue;
            if (!stick.gameObject.activeInHierarchy) continue;
            if (listStickman.Contains(stick)) continue;
            bool isInTurned = LevelControl.Instance.listTurnned.Any(turned =>
    turned.listStickMan.Contains(stick));

            if (isInTurned)
                continue;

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
    public List<StickManControl> readyToPush;
    public void PushStickmenOut()
    {
       readyToPush = new List<StickManControl>();

        for (int i = listStickman.Count - 1; i >= 0; i--)
        {
            StickManControl s = listStickman[i];

            if (s == null)
            {
                listStickman.RemoveAt(i);
                continue;
            }

            if (s.transform.localScale.sqrMagnitude <= 0.001f && !s.isMoving )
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


    /*private void TryPushToDoorOut(List<StickManControl> readyToPush)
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
                    stick.isPushDoorOut = true;
                    door.AddStickman(stick);

                    readyToPush.RemoveAt(0);
                    RemoveStickMan(stick);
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
*/
    private void TryPushToDoorOut(List<StickManControl> readyToPush)
    {
        int width = LevelControl.Instance.widthDoorOut;
        int height = LevelControl.Instance.heightDoorOut;

        for (int col = 0; col < width; col++)
        {
            int row = 0;
            while (row < height)
            {
                DoorOutControl door = LevelControl.Instance.GridDoorOut[row, col];
                if (door == null)
                {
                    row++;
                    continue;
                }

                // Nếu màu khác thì break vòng row
                if (door.GetColor() != GetColor())
                    break;

                int available = door.GetSlot() - door.listStickMan.Count;
                if (available <= 0)
                {
                    row++;
                    continue;
                }

                int toAdd = Mathf.Min(available, readyToPush.Count);

                for (int k = 0; k < toAdd; k++)
                {
                    StickManControl stick = readyToPush[0];
                    stick.isPushDoorOut = true;
                    door.AddStickman(stick);

                    readyToPush.RemoveAt(0);
                    RemoveStickMan(stick);
                }

                if (toAdd > 0)
                {
                    door.trfUFO.gameObject.SetActive(true);
                    door.PushContron();
                }

                if (readyToPush.Count == 0)
                    return;

                row++;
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
                modifiedWaits.Add(waitTarget);
                RemoveStickMan(stick);
                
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

        for (int i = 0; i < listWait.Count; i++)
        {
            WaitControl wait = listWait[i];

            if (wait.listStickMan.Count > 0 && wait.listStickMan.Count < wait.GetSlot())
            {
                ColorType waitColor = wait.listStickMan[0].GetColor();
                if (waitColor == stickColor)
                    return wait;
            }
        }

        for (int i = 0; i < listWait.Count; i++)
        {
            WaitControl wait = listWait[i];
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
