using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using UnityEditor.Rendering;
using System;
using DG.Tweening;
using System.Net;
using System.Linq;
using System.Drawing.Text;
using UnityEngine.ProBuilder.Shapes;


public class LevelControl : MonoBehaviour
{
    public static LevelControl Instance;
    public LevelModel resouce;
    public int[,] GridCell;
    public DoorOutControl[,] GridDoorOut;

    public bool[,] StickManOccupied;
    public bool[,] DoorInCell;

    [SerializeField] private CameraFit cam;
    public Transform ufoLose;
    public int width;
    public int widthDoorOut;
    public int height;
    public int heightDoorOut;
    private int currentLevel;
    public Transform trfCell;
    public List<CellControl> listCell = new List<CellControl>();
    public Transform trfStickMan;
    public List<StickManControl> listStickMan = new List<StickManControl>();
    [SerializeField] private Transform trfDoorIn;
    private List<DoorInControl> listDoorin = new List<DoorInControl>();
    [SerializeField] private Transform trfDoorOut;
    public List<DoorOutControl> listDoorout = new List<DoorOutControl>();
    [SerializeField] private Transform trfWait;
    public List<WaitControl> listWait = new List<WaitControl>();

    [SerializeField] private Transform trfWall;
    public List<GameObject> listWall = new List<GameObject>();

    [SerializeField] private Transform trfTurnned;
    public List<TurnnedControl> listTurnned = new List<TurnnedControl>();

    [SerializeField] private Transform trfFrozen;
    public List<FrozenFeature> listFrozen = new List<FrozenFeature>();



    public List<FeatureData> featureDatas = new List<FeatureData>();



    private void Awake()
    {
        Instance = this;
    }

    public void CallStart(int IndexLevel, System.Action eventDone)
    {
        currentLevel = IndexLevel;
        string levelName = "Level" + (IndexLevel + 1);
        resouce = Resources.Load<LevelModel>("Levels/" + levelName);
        if (resouce == null)
        {
            resouce = Resources.Load<LevelModel>("Levels/Level1");
        }
        this.width = resouce.gridData.width;
        this.widthDoorOut = resouce.gridData.widthDoorOut;
        this.height = resouce.gridData.height;
        this.heightDoorOut = resouce.gridData.heightDoorOut;


        SetUpLevel(eventDone);
    }

    public bool PeningGame { get; set; } = false;
    public bool GamePlaying { get; set; } = false;
    public bool SetupLeveled { get; set; } = false;

    public void PauseGame()
    {
        LevelControl.Instance.PeningGame = true;
        LevelControl.Instance.GamePlaying = false;
        GameControl.Instance.isGamePlay = false;
    }

    public void Continue()
    {
        LevelControl.Instance.PeningGame = false;
        LevelControl.Instance.GamePlaying = true;
        GameControl.Instance.isGamePlay = true;
    }

    private void SetUpLevel(System.Action eventDone)
    {
        gameObject.SetActive(true);
        SetupLeveled = false;
        GamePlaying = false;
        ClearGame();
        StartCoroutine(IESetUpLevel(eventDone));
    }

    private IEnumerator IESetUpLevel(System.Action eventDone)
    {
        
        isMovingDoors = false;
        GridCell = new int[height, width];
        StickManOccupied = new bool[height, width];
        DoorInCell = new bool[height, width];
        GridDoorOut = new DoorOutControl[heightDoorOut, widthDoorOut];
        LevelControl.Instance.isFrozen = false;
        float startX = -width / 2f + 0.5f;
        float startY = height / 2f - 0.5f;
        ufoLose.gameObject.SetActive(false);

        for (int i = 0; i < resouce.gridData.listCell.Count; i++)
        {
            CellControl go = PoolingGame.Instance.SpawnCell(trfCell);

            int row = resouce.gridData.listCell[i].i;
            int col = resouce.gridData.listCell[i].j;

            go.transform.localPosition = Module.ReturnVector3(startX + col, 0, startY - row);
            go.name = row + " " + col;
            go.CallStart(resouce.gridData.listCell[i]);
            go.Init(row, col);

            listCell.Add(go);

            if (row >= 0 && row < height && col >= 0 && col < width)
            {
                GridCell[row, col] = i;
            }


        }

        for (int i = 0; i < resouce.gridData.listDoorOut.Count; i++)
        {
            int row = resouce.gridData.listDoorOut[i].i;
            int col = resouce.gridData.listDoorOut[i].j;

            if (row < 0 || row >= heightDoorOut || col < 0 || col >= widthDoorOut)
            {
                Debug.LogError($"DoorOut index out of bounds: row={row}, col={col}, heightDoorOut={heightDoorOut}, widthDoorOut={widthDoorOut}");
                continue;
            }

            DoorOutControl go = PoolingGame.Instance.SpawnDoorOut(trfDoorOut);
            go.name = row + " " + col;
            go.transform.localPosition = Module.ReturnVector3(
                resouce.gridData.listDoorOut[i].posX,
                resouce.gridData.listDoorOut[i].posY,
                resouce.gridData.listDoorOut[i].posZ
            );
            go.CallStart(resouce.gridData.listDoorOut[i], row, col);
            GridDoorOut[row, col] = go;
            listDoorout.Add(go);

        }

        for (int i = 0; i < resouce.gridData.listDoorIn.Count; i++)
        {
            DoorInControl go = PoolingGame.Instance.SpawnDoorIn(trfDoorIn);
            go.transform.localPosition = Module.ReturnVector3(
                resouce.gridData.listDoorIn[i].posX,
                resouce.gridData.listDoorIn[i].posY,
                resouce.gridData.listDoorIn[i].posZ
            );
            go.CallStart(resouce.gridData.listDoorIn[i]);
            listDoorin.Add(go);

        }

        for (int i = 0; i < resouce.gridData.listWait.Count; i++)
        {
            WaitControl go = PoolingGame.Instance.SpawnWait(trfWait);
            go.transform.localPosition = Module.ReturnVector3(
                resouce.gridData.listWait[i].posX,
                resouce.gridData.listWait[i].posY,
                resouce.gridData.listWait[i].posZ
            );
            go.CallStart(resouce.gridData.listWait[i]);
            listWait.Add(go);

        }


        for (int i = 0; i < resouce.gridData.listWall.Count; i++)
        {
            GameObject go = PoolingGame.Instance.SpawnWall(trfWall);
            go.transform.localPosition = Module.ReturnVector3(
                resouce.gridData.listWall[i].posX,
                resouce.gridData.listWall[i].posY,
                resouce.gridData.listWall[i].posZ
            );

            listWall.Add(go);

        }

        for (int i = 0; i < resouce.gridData.listTurnned.Count; i++)
        {
            TurnnedControl go = PoolingGame.Instance.SpawnTurnned(trfTurnned);
            go.transform.localPosition = Module.ReturnVector3(
                resouce.gridData.listTurnned[i].posX,
                resouce.gridData.listTurnned[i].posY,
                resouce.gridData.listTurnned[i].posZ
            );
            go.transform.localRotation = Quaternion.Euler(
                resouce.gridData.listTurnned[i].rotX,
                resouce.gridData.listTurnned[i].rotY,
                resouce.gridData.listTurnned[i].rotZ
            );
            go.CallStart(resouce.gridData.listTurnned[i]);
            listTurnned.Add(go);

        }
        // Setup stickman
        for (int i = 0; i < resouce.gridData.listStickMan.Count; i++)
        {
            StickManControl go = PoolingGame.Instance.SpawnStickMan(trfStickMan);
            
            go.transform.localPosition = Module.ReturnVector3(
                resouce.gridData.listStickMan[i].posX,
                resouce.gridData.listStickMan[i].posY,
                resouce.gridData.listStickMan[i].posZ
            );
            go.transform.localRotation = Quaternion.identity;
            go.name = "StickMan: " + i;
            go.CallStart(resouce.gridData.listStickMan[i]);
            listStickMan.Add(go);

        }

        cam.Init(width, height);

       /* List<Transform> targets = new List<Transform>();

        foreach (var block in listCell)
            targets.Add(block.transform);

        foreach (var doorIn in listDoorout)
            targets.Add(doorIn.transform);
        foreach (var doorWait in listWait)
            targets.Add(doorWait.transform);

        if (cam != null)
        {
            cam.CameraFits(targets, 1.2f);

        }*/
       yield return null;
        for (int i = 0; i < resouce.gridData.listFrozen.Count; i++)
        {
            FrozenFeature go = PoolingGame.Instance.SpawnFrozen(trfFrozen);
            go.transform.localPosition = Module.ReturnVector3(
                resouce.gridData.listFrozen[i].posX,
                resouce.gridData.listFrozen[i].posY,
                resouce.gridData.listFrozen[i].posZ
            );
            go.transform.localRotation = Quaternion.identity;
            go.CallStart(resouce.gridData.listFrozen[i]);
            listFrozen.Add(go);

        }
        yield return null;
        SetupLeveled = true;
        eventDone?.Invoke();
    }

    public void StartGame()
    {
        PeningGame = false;
        GamePlaying = true;
        GameControl.Instance.isGamePlay = true;
        UIControl.Instance.CheckShowPopupUnlockBooster();
        UIControl.Instance.SetUpLevel(currentLevel + 1);
    }

    private void ClearGame()
    {

        if (UFOBooster != null)
        {
            UFOBooster.transform.localPosition = new Vector3(-17f, 5f, 0f);
            UFOBooster.transform.localScale = Vector3.one * 2;
            UFOBooster.SetActive(false);
        }


        if (ufoLose != null)
        {
            ufoLose.gameObject.SetActive(false);
        }

        for (int i = 0; i < listDoorin.Count; i++)
        {
            if (listDoorin[i] != null)
            {
                listDoorin[i].listStickman.Clear();


                listDoorin[i].OnHide();
            }
        }
        listDoorin.Clear();


        for (int i = 0; i < listDoorout.Count; i++)
        {
            if (listDoorout[i] != null)
            {
                
                listDoorout[i].listStickMan.Clear();
                listDoorout[i].gameObject.SetActive(false);
            }
        }
        listDoorout.Clear();

        for (int i = 0; i < listWait.Count; i++)
        {
            if (listWait[i] != null)
            {
                listWait[i].listStickMan.Clear();
                listWait[i].gameObject.SetActive(false);
            }
        }
        listWait.Clear();


        for (int i = 0; i < listCell.Count; i++)
        {
            
            listCell[i].gameObject.SetActive(false);
            
        }
        listCell.Clear();


        for (int i = 0; i < listStickMan.Count; i++)
        {
            
            
            
            listStickMan[i].gameObject.SetActive(false);
        }
        listStickMan.Clear();

        for (int i = 0; i < listWall.Count; i++)
        {
            listWall[i].gameObject.SetActive(false);
        }
        listWall.Clear();


        for (int i = 0; i < listTurnned.Count; i++)
        {
            listTurnned[i].gameObject.SetActive(false);
        }
        listTurnned.Clear();

        for (int i = 0; i < listFrozen.Count; i++)
        {
            listFrozen[i].gameObject.SetActive(false);
        }
        listFrozen.Clear();
    }

    public void OnHide()
    {
        GamePlaying = false;
        PeningGame = true;
        gameObject.SetActive(false);
    }

    public void OnWin()
    {
        if (PeningGame) return;
        if (!GamePlaying) return;

        GamePlaying = false;
        PeningGame = true;

        FeatureType featureType = FeatureType.Hidden;
        int currentFeature = 0;
        int nextFeature = 0;

        for (int i = 0; i < featureDatas.Count; i++)
        {
            if (GameConfig.Data.CurrentLevel < featureDatas[i].level)
            {
                featureType = featureDatas[i].featureType;
                int pre = i == 0 ? 0 : featureDatas[i - 1].level;
                int CountLevel = featureDatas[i].level - pre;

                int currentLevelInRange = GameConfig.Data.CurrentLevel - pre;
                currentFeature = (int)(((float)currentLevelInRange / (float)CountLevel) * 100);
                nextFeature = (int)(((float)(currentLevelInRange + 1) / (float)CountLevel) * 100);
                break;
            }
        }

        GameConfig.Data.CurrentLevel++;

        Dialog dialog = DialogManager.Instance.OpenDialog<PopUp_Win>(null, null);
        ((PopUp_Win)dialog).CallStart(10, featureType, currentFeature, nextFeature);

    }
    public bool IsInsideGrid(Vector2Int cell)
    {
        return cell.x >= 0 && cell.x < height &&
               cell.y >= 0 && cell.y < width;
    }

    public bool CheckWin()
    {

        bool allHidden = true;

        for (int i = 0; i < listDoorout.Count; i++)
        {
            if (listDoorout[i] != null && listDoorout[i].gameObject.activeInHierarchy)
            {
                allHidden = false;
                break;
            }
        }

        if (allHidden)
        {
            Debug.Log("🎉 WIN!");
        }

        return allHidden;
    }


    public void OnLose()
    {

        if (PeningGame) return;
        if (!GamePlaying) return;
        GamePlaying = false;
        PeningGame = true;
        for (int i = 0; i < listDoorin.Count; i++)
        {
            listDoorin[i].DropLose();
        }

        StartCoroutine(IELose());

    }
    public bool HasAnyStickmanMoving()
    {
        foreach (var stick in listStickMan)
        {
            if (stick != null && stick.isMoving)
            {
                return true;
            }
        }
        return false;
    }
    private IEnumerator IELose()
    {
        yield return null;
        Dialog dialog = DialogManager.Instance.OpenDialog<PopUp_OutOff>(null, null);
        ((PopUp_OutOff)dialog).CallStart();
    }

    public bool CheckLose()
    {
        // Kiểm tra có stickman đang chờ không
        bool hasWaitingStickman = false;

        // Vòng lặp for thứ nhất
        for (int i = 0; i < LevelControl.Instance.listDoorin.Count; i++)
        {
            

            if (LevelControl.Instance.listDoorin[i].listStickman.Count > 0)
            {
                hasWaitingStickman = true;
                break;
            }
        }

        if (!hasWaitingStickman)
        {
            return false;
        }

        // Vòng lặp for thứ hai
        for (int i = 0; i < LevelControl.Instance.listDoorin.Count; i++)
        {
            

            if (LevelControl.Instance.listDoorin.Count > 0)
            {
              
                if (LevelControl.Instance.listDoorin[i].HasAnyValidDirection())
                {
                    return false;
                }
            }
        }

        
        return true;
    }

    public Vector2Int GetNearestCell(Vector3 worldPos)
    {
        float halfWidth = LevelControl.Instance.width / 2f;
        float halfHeight = LevelControl.Instance.height / 2f;


        float localX = worldPos.x + halfWidth - 0.5f;
        float localZ = halfHeight - worldPos.z - 0.5f;

        int j = Mathf.RoundToInt(localX);
        int i = Mathf.RoundToInt(localZ);

        i = Mathf.Clamp(i, 0, LevelControl.Instance.height - 1);
        j = Mathf.Clamp(j, 0, LevelControl.Instance.width - 1);

        return new Vector2Int(i, j);
    }




    public Vector3 GetCellWorldPosition(Vector2Int cell)
    {
        float startX = -LevelControl.Instance.width / 2f + 0.5f;
        float startY = LevelControl.Instance.height / 2f - 0.5f;
        return new Vector3(startX + cell.y, 0, startY - cell.x);
    }

    public bool IsCellFree(Vector2Int cell)
    {

        if (cell.x < 0 || cell.y < 0 || cell.x >= LevelControl.Instance.height || cell.y >= LevelControl.Instance.width)
            return false;


        int index = LevelControl.Instance.GridCell[cell.x, cell.y];
        if (index < 0 || index >= LevelControl.Instance.listCell.Count)
            return false;

        CellControl cellControl = LevelControl.Instance.listCell[index];
        if (cellControl == null)
            return false;

        return cellControl.CanWalk && !LevelControl.Instance.StickManOccupied[cell.x, cell.y];
    }
    public static event Action<ColorType, DoorOutControl> OnRequestStickman;
    public static event Action<StickManControl, DoorOutControl> OnSendStickman;


    public static void RaiseRequestStickman(ColorType colorType, DoorOutControl door)
    {
        OnRequestStickman?.Invoke(colorType, door);
    }

    public static void RaiseSendStickman(StickManControl stickman, DoorOutControl door)
    {
        OnSendStickman?.Invoke(stickman, door);
    }

    public void ContinueGame()
    {
        DialogManager.Instance.CloseDialog<PopUp_OutOff>();
        LevelControl.Instance.ufoLose.gameObject.SetActive(false);

        var sentThisRound = new HashSet<StickManControl>();

        var eligibleStickmen = new List<StickManControl>();
        for (int i = 0; i < listStickMan.Count; i++)
        {
            var stick = listStickMan[i];

            if (stick.isOutCell && stick.gameObject.activeInHierarchy)
            {
                eligibleStickmen.Add(stick);
            }
        }

        if (eligibleStickmen.Count > 0)
        {
            for (int d = 0; d < listDoorout.Count; d++)
            {
                var door = listDoorout[d];
                if (!door.gameObject.activeInHierarchy) continue;

                int slotCount = door.GetSlot();


                if (door.listStickMan.Count >= slotCount) continue;

                for (int s = 0; s < eligibleStickmen.Count; s++)
                {
                    var stick = eligibleStickmen[s];


                    if (sentThisRound.Contains(stick)) continue;

                    if (door.GetColor() == stick.GetColor())
                    {
                        LevelControl.RaiseSendStickman(stick, door);

                        sentThisRound.Add(stick);

                        if (door.listStickMan.Count >= slotCount)
                        {
                            break;
                        }
                    }
                }
            }
        }

        if (sentThisRound.Count > 0)
        {
            for (int w = 0; w < listWait.Count; w++)
            {
                var waitCell = listWait[w];

                for (int i = waitCell.listStickMan.Count - 1; i >= 0; i--)
                {
                    var stick = waitCell.listStickMan[i];

                    if (sentThisRound.Contains(stick))
                    {
                        waitCell.UpdateNumtxt();
                        waitCell.listStickMan.RemoveAt(i);
                    }
                }
            }
        }

        for (int i = 0; i < listDoorin.Count; i++)
        {
            listDoorin[i].listStickman.Clear();
        }
    }



    public bool isMovingDoors = false;


    public void MovePos()
    {
        if (!LevelControl.Instance.GamePlaying) return;
        if (LevelControl.Instance.PeningGame) return;
        if (!GameControl.Instance.isGamePlay) return;
        //if (isMovingDoors) return;
        if (heightDoorOut <= 1) return;
        StartCoroutine(MovePosCoroutine());
        
    }

    private IEnumerator MovePosCoroutine()
    {
        isMovingDoors = true;

        for (int col = 0; col < widthDoorOut; col++)
        {
            List<DoorOutControl> doorsToMove = new List<DoorOutControl>();
            List<Vector3> targets = new List<Vector3>();

            for (int row = 0; row < heightDoorOut; row++)
            {
                var door = GridDoorOut[row, col];
                if (door == null || !door.gameObject.activeInHierarchy || row == 0)
                    continue;

                int emptyCount = 0;
                for (int checkRow = row - 1; checkRow >= 0; checkRow--)
                {
                    var checkDoor = GridDoorOut[checkRow, col];
                    if (checkDoor == null || !checkDoor.gameObject.activeInHierarchy)
                    {
                        emptyCount++;
                    }
                }

                if (emptyCount > 0)
                {
                    Vector3 target = door.transform.localPosition - Vector3.forward * 4f * emptyCount;

                    int newRow = row - emptyCount;

                    GridDoorOut[row, col] = null;
                    if (newRow >= 0 && newRow < heightDoorOut)
                    {
                        GridDoorOut[newRow, col] = door;
                        door.i = newRow;
                        door.j = col;
                    }

                    doorsToMove.Add(door);
                    targets.Add(target);
                }
            }

            if (doorsToMove.Count > 0)
            {
                bool allComplete = false;
                int completedCount = 0;

                for (int k = 0; k < doorsToMove.Count; k++)
                {
                    var door = doorsToMove[k];
                    var target = targets[k];

                    door.transform.DOLocalMove(target, 0.2f).SetEase(Ease.Linear).OnComplete(() =>
                    {
                        completedCount++;
                        if (completedCount >= doorsToMove.Count)
                        {
                            SoundManager.Instance.PlayFx(2);
                            allComplete = true;
                        }

                            
                    });
                }

                yield return new WaitUntil(() => allComplete);
            }

            yield return null;
        }
        yield return StartCoroutine(AutoRequestUntilMismatch());
        isMovingDoors = false;
    }

    private IEnumerator AutoRequestUntilMismatch()
    {
        bool anySent = true;
        int loopCount = 0;

        while (anySent && loopCount < 30)
        {
            anySent = false;
            loopCount++;

            for (int col = 0; col < widthDoorOut; col++)
            {
                var door = GridDoorOut[0, col];
                if (!door.gameObject.activeInHierarchy)
                    continue;

                bool hasSameColor = false;

                foreach (var wait in listWait)
                {
                    foreach (var stick in wait.listStickMan)
                    {
                        if (!wait.isDropping && stick.isWait && stick.GetColor() == door.GetColor())
                        {
                            hasSameColor = true;
                            break;
                        }
                    }
                    if (hasSameColor) break;
                }

                if (hasSameColor && !door.IsFull())
                {
                    door.RequestStickman();
                    anySent = true;
                }
            }

            if (anySent)
                yield return new WaitForSeconds(0.5f);
        }
    }


    public void UseWait()
    {
        PoolingGame.Instance.WaitBooster(trfWait);
    }


    public void ChangerColorSuck()
    {
        for (int i = 0; i < listCell.Count; i++)
        {
            listCell[i].ChangeColor();
        }
        for (int i = 0; i < listStickMan.Count; i++)
        {
            listStickMan[i].ChangeColor();
        }
        for (int i = 0; i < listDoorin.Count; i++)
        {
            listDoorin[i].ChangeColorCell();
        }
        if (listTurnned.Count > 0)
        {
            for (int i = 0; i < listTurnned.Count; i++)
            {
                listTurnned[i].ChangeColor();
            }
        }
    }

    public void ResetColorSuck()
    {
        for (int i = 0; i < listCell.Count; i++)
        {
            listCell[i].ResetColor();
        }
        for (int i = 0; i < listStickMan.Count; i++)
        {
            if(listStickMan[i].stickManType != StickManType.Hidden)
                listStickMan[i].ResetColor();
        }
        for (int i = 0; i < listDoorin.Count; i++)
        {
            listDoorin[i].ResetColorCell();
        }
        if (listTurnned.Count > 0)
        {
            for (int i = 0; i < listTurnned.Count; i++)
            {
                listTurnned[i].ResetColor();
            }
        }
    }
    public void UseSuck(DoorInControl doorIn)
    {
        UIControl.Instance.tut = false;
        Vector2Int doorCell = GetNearestCell(doorIn.transform.localPosition);
        Vector3 doorPosition = doorIn.transform.localPosition;

        int range = 4; // vùng 8x8
        int startX = Mathf.Max(0, doorCell.x - range);
        int endX = Mathf.Min(height, doorCell.x + range);
        int startY = Mathf.Max(0, doorCell.y - range);
        int endY = Mathf.Min(width, doorCell.y + range);

        Dictionary<Vector2Int, StickManControl> stickManByCell = new Dictionary<Vector2Int, StickManControl>();
        for (int s = 0; s < listStickMan.Count; s++)
        {
            var stick = listStickMan[s];
            if (!stick.gameObject.activeInHierarchy) continue;
            if (stick.stickManType == StickManType.Hidden || stick.stickManType == StickManType.Frozen || stick.GetIsInTurnned()) continue;

            Vector2Int stickCell = GetNearestCell(stick.transform.localPosition);
            stickManByCell[stickCell] = stick;
        }

        for (int i = startX; i < endX; i++)
        {
            for (int j = startY; j < endY; j++)
            {
                if (!StickManOccupied[i, j]) continue;

                Vector2Int cellPos = new Vector2Int(i, j);
                if (stickManByCell.TryGetValue(cellPos, out StickManControl stick))
                {
                    stick.SetStickManCell(cellPos, false);
                    stick.isSucking = true;
                    doorIn.AddStickMan(stick);
                    stick.anim.SetTrigger("Run");

                    Transform stickTransform = stick.transform;
                    Vector3 startPos = stickTransform.localPosition;

                    Vector3 direction = doorPosition - startPos;
                    Vector3 normalizedDirection = direction.normalized;

                    float stopDistance = 2f; 
                    Vector3 stopPoint = doorPosition - (normalizedDirection * stopDistance);

  
                    Vector3 midPoint = (startPos + stopPoint) / 2f + Vector3.up * 15f;

                    Sequence moveSequence = DOTween.Sequence();

                    if (LevelControl.Instance.isFrozen)
                    {
                        LevelControl.Instance.BreakFrozen();
                    }
                    moveSequence.Append(
                        stickTransform.DOLocalMove(stopPoint, 0.25f)
                            .SetEase(Ease.InOutSine)
                    );

                   
                    moveSequence.AppendCallback(() =>
                    {
                        stickTransform.localPosition = stopPoint;
                        stick.anim.SetTrigger("Jump");
                    });

                 
                    float jumpTime = 0.5f;
                    Vector3 jumpStart = stopPoint;
                    Vector3 jumpEnd = doorPosition - Vector3.up * 5f;

                    moveSequence.Append(
                        DOVirtual.Float(0, 1, jumpTime, t =>
                        {
                            Vector3 a = Vector3.Lerp(jumpStart, midPoint, t);
                            Vector3 b = Vector3.Lerp(midPoint, jumpEnd, t);
                            stickTransform.localPosition = Vector3.Lerp(a, b, t);
                        })
                        .SetEase(Ease.OutQuad)
                    );


                    moveSequence.OnComplete(() =>
                    {
                        PushBoosterSuck(doorIn);
                        CheckAllHiddenStickmen();
                    });
                }
            }
        }
    }

    public void PushBoosterSuck(DoorInControl doorIn)
    {

        Dictionary<ColorType, List<DoorOutControl>> doorsByColor = new Dictionary<ColorType, List<DoorOutControl>>();
        for (int i = 0; i < listDoorout.Count; i++)
        {
            if (!listDoorout[i].gameObject.activeInHierarchy) continue;

            ColorType color = listDoorout[i].GetColor();
            if (!doorsByColor.ContainsKey(color))
            {
                doorsByColor[color] = new List<DoorOutControl>();
            }
            doorsByColor[color].Add(listDoorout[i]);
        }

        Dictionary<ColorType, List<StickManControl>> sticksByColor = new Dictionary<ColorType, List<StickManControl>>();
        for (int i = 0; i < doorIn.listStickman.Count; i++)
        {
            if (!doorIn.listStickman[i].gameObject.activeInHierarchy) continue;

            ColorType color = doorIn.listStickman[i].GetColor();
            if (!sticksByColor.ContainsKey(color))
            {
                sticksByColor[color] = new List<StickManControl>();
            }
            sticksByColor[color].Add(doorIn.listStickman[i]);
        }

        HashSet<DoorOutControl> activatedDoors = new HashSet<DoorOutControl>();

        List<ColorType> colors = new List<ColorType>(sticksByColor.Keys);


        for (int c = 0; c < colors.Count; c++)
        {
            if (!doorsByColor.ContainsKey(colors[c])) continue;

            List<StickManControl> sticks = sticksByColor[colors[c]];
            List<DoorOutControl> doors = doorsByColor[colors[c]];
            int currentDoorIndex = 0;


            for (int i = 0; i < sticks.Count; i++)
            {
                while (currentDoorIndex < doors.Count)
                {

                    if (doors[currentDoorIndex].listStickMan.Contains(sticks[i]))
                    {
                        break;
                    }

                    if (!doors[currentDoorIndex].IsFull())
                    {
                        doors[currentDoorIndex].AddStickman(sticks[i]);
                        activatedDoors.Add(doors[currentDoorIndex]);
                        break;
                    }

                    currentDoorIndex++;
                }

                if (currentDoorIndex >= doors.Count)
                {
                    break;
                }
            }
        }
        UIControl.Instance.stateTut = false;
        List<DoorOutControl> doorList = new List<DoorOutControl>(activatedDoors);
        for (int i = 0; i < doorList.Count; i++)
        {
            doorList[i].PushContron();
        }

        doorIn.listStickman.Clear();

    }

    public void ChangeColorUFO()
    {
        for (int i = 0; i < listCell.Count; i++)
        {
            if (listCell[i].cellType != CellType.StickMan)
            {
                listCell[i].ChangeColor();
            }
        }
        for (int i = 0; i < listDoorin.Count; i++)
        {

           listDoorin[i].ChangeColor();
            listDoorin[i].ChangeColorCell();

        }
        if (listTurnned.Count > 0)
        {
            for(int i = 0;i < listTurnned.Count; i++)
            {
                listTurnned[i].ChangeColor();
            }
        }
    }

    public void ResetColorUFO()
    {
        for (int i = 0; i < listCell.Count; i++)
        {
            if (listCell[i].cellType != CellType.StickMan)
            {
                listCell[i].ResetColor();
            }
        }
        for (int i = 0; i < listDoorin.Count; i++)
        {

            listDoorin[i].ResetColor();
            listDoorin[i].ResetColorCell();

        }
        if (listTurnned.Count > 0)
        {
            for (int i = 0; i < listTurnned.Count; i++)
            {
                listTurnned[i].ResetColor();
            }
        }
    }

    [SerializeField] private GameObject UFOBooster;

    public void UseUFO(StickManControl stickMan)
    {
        UIControl.Instance.tut = false;
        UFOBooster.gameObject.SetActive(true);

        PeningGame = true;
        GamePlaying = false;
        GameControl.Instance.isGamePlay = false;

        UFOBooster.transform.localPosition = new Vector3(-17f, 5f, 0f);
        UFOBooster.transform.localScale = Vector3.one * 2;
        UFOBooster.transform.DOMove(new Vector3(0, 5, 0), 0.8f).SetEase(Ease.InOutSine).OnComplete(() =>
        {
            List<StickManControl> connectedSticks = new List<StickManControl>();
            Queue<StickManControl> queue = new Queue<StickManControl>();

            ColorType targetColor = stickMan.GetColor();
            Vector2Int[] directions = new Vector2Int[]
            {
            new Vector2Int(1, 0),
            new Vector2Int(-1, 0),
            new Vector2Int(0, 1),
            new Vector2Int(0, -1)
            };

            queue.Enqueue(stickMan);
            connectedSticks.Add(stickMan);

            while (queue.Count > 0)
            {
                StickManControl current = queue.Dequeue();
                Vector2Int currentCell = current.currentCell;

                for (int d = 0; d < directions.Length; d++)
                {
                    Vector2Int checkCell = currentCell + directions[d];

                    for (int i = 0; i < listStickMan.Count; i++)
                    {
                        StickManControl other = listStickMan[i];
                        
                        if (!other.gameObject.activeInHierarchy) continue;
                        if (other.GetColor() != targetColor) continue;
                        if (other == current) continue;
                        if (other.stickManType == StickManType.Hidden || other.stickManType == StickManType.Frozen || other.GetIsInTurnned()) continue;
                        if (other.currentCell == checkCell && !connectedSticks.Contains(other))
                        {
                            connectedSticks.Add(other);
                            queue.Enqueue(other);
                        }
                    }
                }
            }

            for (int i = 0; i < connectedSticks.Count; i++)
            {
                StickManControl stick = connectedSticks[i];
                Vector2Int stickCell = stick.currentCell;

                stick.SetStickManCell(stickCell, false);
            }

            Sequence sq = DOTween.Sequence();

            for (int i = 0; i < connectedSticks.Count; i++)
            {
                if (LevelControl.Instance.isFrozen)
                {
                    LevelControl.Instance.BreakFrozen();
                }
                connectedSticks[i].transform.SetParent(UFOBooster.transform);
                sq.Join(connectedSticks[i].transform.DOMove(Vector3.zero + Vector3.up * 5, 0.5f).SetEase(Ease.InOutSine));
                sq.Join(connectedSticks[i].transform.DOScale(Vector3.zero, 1f).SetEase(Ease.InOutSine));
            }
            SoundManager.Instance.PlayFx(3);
            sq.OnComplete(() =>
            {
                UFOBooster.transform.DOMove(new Vector3(0, 5, 14.5f), 0.8f).SetEase(Ease.InOutSine).OnComplete(() =>
                {
                    PushDoorUFO(connectedSticks);
                });
            });
        });
    }

    public void PushDoorUFO(List<StickManControl> stickman)
    {
        if (stickman.Count == 0) return;

        Dictionary<ColorType, List<DoorOutControl>> doorColor = new Dictionary<ColorType, List<DoorOutControl>>();
        for (int i = 0; i < listDoorout.Count; i++)
        {
            var door = listDoorout[i];
            if (!door.gameObject.activeInHierarchy) continue;

            ColorType color = door.GetColor();
            if (!doorColor.TryGetValue(color, out var doors))
            {
                doors = new List<DoorOutControl>();
                doorColor[color] = doors;
            }
            doors.Add(door);
        }

        Dictionary<ColorType, List<StickManControl>> stickColor = new Dictionary<ColorType, List<StickManControl>>();
        for (int i = 0; i < stickman.Count; i++)
        {
            var stick = stickman[i];

            //if (!stick.gameObject.activeInHierarchy) continue;

            ColorType color = stick.GetColor();
            if (!stickColor.TryGetValue(color, out var sticks))
            {
                sticks = new List<StickManControl>();
                stickColor[color] = sticks;
            }
            sticks.Add(stick);
        }

        HashSet<DoorOutControl> activatedDoors = new HashSet<DoorOutControl>();

        foreach (var kvp in stickColor)
        {
            ColorType color = kvp.Key;
            if (!doorColor.ContainsKey(color)) continue;

            List<StickManControl> sticks = kvp.Value;
            List<DoorOutControl> doors = doorColor[color];
            int doorIndex = 0;

            for (int s = 0; s < sticks.Count; s++)
            {
                var stick = sticks[s];
                stick.isUseUFO = true;
                if (!stick.gameObject.activeInHierarchy) continue;

                //  Tìm cửa cùng màu chưa đầy
                DoorOutControl targetDoor = null;
                int tries = 0;

                while (tries < doors.Count)
                {
                    if (!doors[doorIndex].IsFull())
                    {
                        targetDoor = doors[doorIndex];
                        break;
                    }

                    doorIndex = (doorIndex + 1) % doors.Count;
                    tries++;
                }

                if (!targetDoor.gameObject.activeInHierarchy) continue;

                targetDoor.AddStickman(stick);
                activatedDoors.Add(targetDoor);
            }
        }
        GameControl.Instance.isGamePlay = true;
        PeningGame = false;
        GamePlaying = true;
        UIControl.Instance.stateTut = false;
        UIControl.Instance.useTutorialUFO = false;
        foreach (var door in activatedDoors)
        {
            if (!door.gameObject.activeInHierarchy) continue;

            List<StickManControl> list = door.listStickMan;
            Vector3 basePos = door.transform.position;

            Sequence doorSequence = DOTween.Sequence();
           
            for (int j = 0; j < list.Count; j++)
            {
                var stick = list[j];
                if (!stick.gameObject.activeInHierarchy || stick.isMoving || stick.isWait) continue;

                stick.isMoving = true;

                Vector3 targetPos = basePos;
                CheckAllHiddenStickmen();
               
                doorSequence.AppendCallback(() =>
                {
                    stick.transform.DOScale(Vector3.one * 0.5f, 0.2f).SetEase(Ease.InOutSine);
                    stick.transform.DOMove(targetPos, 0.5f)
                        .SetEase(Ease.InOutSine)
                        .OnComplete(() =>
                        {
                            stick.isMoving = false;
                            stick.gameObject.SetActive(false);

                           
                        });
                });


                doorSequence.AppendInterval(0.1f);
            }
            
            doorSequence.AppendInterval(1.5f);
            doorSequence.OnComplete(() =>
            {
                UFOBooster.transform.DOMove(new Vector3(-17f, UFOBooster.transform.localPosition.y, UFOBooster.transform.localPosition.z), 0.5f);
                
                
                if (door.listStickMan.Count >= door.GetSlot())
                {
                    door.OnHide();

                    if (LevelControl.Instance.CheckWin())
                        LevelControl.Instance.OnWin();

                    LevelControl.Instance.MovePos();
                }
            });
        }

        stickman.Clear();
    }


    //Feature

    public void CheckAllHiddenStickmen()
    {
        for (int i = 0; i < listStickMan.Count; i++) {
            if (listStickMan[i].IsHidden())
            {
                listStickMan[i].TryRevealIfPathClear();
            }
        }
        /*foreach (var stick in listStickMan)
        {
            if (stick.IsHidden())
            {
                stick.TryRevealIfPathClear();
            }
        }*/
    }
    public bool isTurnned;
    public void CheckPoolTurnned()
    {
        for (int i = 0; i < listTurnned.Count; i++)
        {
            listTurnned[i].CheckSpawnStickMan();
        }
    }

    public bool isFrozen;
    private bool isSoundPlaying = false;

    public void BreakFrozen()
    {
        if (!isSoundPlaying)
        {
            isSoundPlaying = true;
            SoundManager.Instance.PlayFx(4);

            StartCoroutine(ResetSoundFlag(0.5f)); 
        }

        for (int i = 0; i < listFrozen.Count; i++)
        {
            listFrozen[i].ReduceSlot();
        }
    }

    private IEnumerator ResetSoundFlag(float delay)
    {
        yield return new WaitForSeconds(delay);
        isSoundPlaying = false;
    }


    public void CheckKey(DoorInControl doorIn)
    {
        StartCoroutine(IECheckKey(doorIn));
    }

    public IEnumerator IECheckKey(DoorInControl doorIn)
    {
        Sequence sq = DOTween.Sequence();

        if (doorIn.doorType == DoorType.Key)
        {
            for (int i = 0; i < listDoorin.Count; i++)
            {
                if (doorIn != listDoorin[i] && doorIn.GetID() == listDoorin[i].GetID() && doorIn.GetID() != 0)
                {
                   
                    doorIn.trfKey.SetParent(listDoorin[i].transform);
                    yield return new WaitForSeconds(2.5f);

                    // --- Phần đầu giữ nguyên ---
                    sq.Append(doorIn.trfKey.DOLocalMove(doorIn.trfKey.transform.localPosition+Vector3.up, 0.5f).SetEase(Ease.OutQuad));
                    
                    sq.Append(doorIn.trfKey.DOLocalMove(listDoorin[i].trfLock.localPosition - Vector3.forward * 1, 0.65f).SetEase(Ease.OutQuad));
                    sq.Append(doorIn.trfKey.DORotate(Vector3.zero, 0.6f).SetEase(Ease.InQuad));
                    sq.Join(doorIn.trfKey.DORotate(new Vector3(0, 90, 0),0.6f).SetEase(Ease.InQuad));
                    sq.Append(listDoorin[i].trfLock.DOLocalMove(listDoorin[i].trfLock.transform.localPosition+Vector3.up, 0.5f).SetEase(Ease.InQuad));
                    sq.Join(listDoorin[i].trfLock.DORotate(new Vector3(-90, 0, 0), 0.6f).SetEase(Ease.InQuad));
                    

                    // --- Di chuyển đến gần ổ khóa ---
                    yield return doorIn.trfKey.DOLocalMove(listDoorin[i].trfLock.localPosition - Vector3.forward * 1,0.6f)
                        .SetEase(Ease.OutQuad)
                        .WaitForCompletion();

                    // --- Khi tới gần ổ khóa mới chạy 2 đoạn này ---
                    sq.Append(doorIn.trfKey.DOLocalMove(listDoorin[i].trfLock.localPosition + Vector3.up * 0.5f - Vector3.forward*0.7f, 0.5f).SetEase(Ease.OutQuad));
                    yield return doorIn.trfKey.DORotate(new Vector3(90, 90, 0), 0.5f).SetEase(Ease.InQuad).WaitForCompletion();

                    sq.Append(doorIn.trfKey.DOLocalMoveY(-10, 0.5f).SetEase(Ease.OutQuad));
                    sq.Join(listDoorin[i].trfLock.DOLocalMoveY(-10, 0.5f).SetEase(Ease.OutQuad));
                    listDoorin[i].SetDoorType(DoorType.Normal);
                }
            }
        }
    }

}

[System.Serializable]
public class FeatureData
{
    public FeatureType featureType;
    public int level;
}