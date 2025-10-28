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

    public bool[,] StickManOccupied; // Tracking các cell có stickman
    public bool[,] DoorInCell; // Tracking các cell có stickman
   


    [SerializeField] private CameraFit cam;
    public Transform ufoLose;
    public int width;
    public int widthDoorOut;
    public int height;
    public int heightDoorOut;
    private int currentLevel;
    public Transform trfCell;
    public List<CellControl> listCell = new List<CellControl>();
    [SerializeField] private Transform trfStickMan;
    public List<StickManControl> listStickMan = new List<StickManControl>();
    [SerializeField] private Transform trfDoorIn;
    private List<DoorInControl> listDoorin = new List<DoorInControl>();
    [SerializeField] private Transform trfDoorOut;
    public List<DoorOutControl> listDoorout = new List<DoorOutControl>();
    [SerializeField] private Transform trfWait;
    public List<WaitControl> listWait = new List<WaitControl>();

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


        GridCell = new int[height, width];
        StickManOccupied = new bool[height, width]; // Khởi tạo mảng tracking
        DoorInCell = new bool[height, width]; // Khởi tạo mảng tracking
        GridDoorOut = new DoorOutControl[heightDoorOut, widthDoorOut];
        //cam.CamFit((float)resouce.gridData.width * 1.5f, (float)resouce.gridData.height * 1.5f);
        float startX = -width / 2f + 0.5f;
        float startY = height / 2f - 0.5f;
        ufoLose.gameObject.SetActive(false);
        // Setup cells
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

            yield return null;
        }


       
        // Trong phần Setup doors out (khoảng dòng 148-165)
        for (int i = 0; i < resouce.gridData.listDoorOut.Count; i++)
        {
            int row = resouce.gridData.listDoorOut[i].i;
            int col = resouce.gridData.listDoorOut[i].j;

            // ✅ THÊM KIỂM TRA NÀY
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
            yield return null;
        }
        // Setup doors in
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
            yield return null;
        }

        // Setup wait points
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
            yield return null;
        }
        List<Transform> targets = new List<Transform>();

        foreach (var block in listCell)
            targets.Add(block.transform);

        foreach (var doorIn in listDoorout)
            targets.Add(doorIn.transform);
        foreach (var doorWait in listWait)
            targets.Add(doorWait.transform);


        // Nếu bạn có thêm object khác (ví dụ WaitPoint, Item...), thêm ở đây:
        // foreach (var wait in listWait) targets.Add(wait.transform);

        // --- Fit camera theo tất cả object ---
        if (cam != null)
        {
            cam.CameraFits(targets, 1.3f); // padding 1.3 cho thoáng

            // Giới hạn kích thước nhỏ nhất
            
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
            go.CallStart(resouce.gridData.listStickMan[i]); // Trong này sẽ set StickManOccupied
            listStickMan.Add(go);
            yield return null;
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

    // Trong LevelControl.cs - hàm ClearGame()
    private void ClearGame()
    {
        // ✅ Reset UFO Booster
        if (UFOBooster != null)
        {
            UFOBooster.transform.localPosition = new Vector3(-17f, 5f, 0f);
            UFOBooster.transform.localScale = Vector3.one * 2;
            UFOBooster.SetActive(false);
        }

        // ✅ Reset UFO Lose
        if (ufoLose != null)
        {
            ufoLose.gameObject.SetActive(false);
        }

        // Clear list trong DoorIn trước khi disable
        for (int i = 0; i < listDoorin.Count; i++)
        {
            if (listDoorin[i] != null)
            {
                listDoorin[i].listStickman.Clear();
                //listDoorin[i].listCellShadow.Clear();
                
                listDoorin[i].gameObject.SetActive(false);
            }
        }
        listDoorin.Clear();

        // Clear list trong DoorOut
        for (int i = 0; i < listDoorout.Count; i++)
        {
            if (listDoorout[i] != null)
            {
                listDoorout[i].listStickMan.Clear();
                listDoorout[i].gameObject.SetActive(false);
            }
        }
        listDoorout.Clear();

        // Clear list trong Wait
        for (int i = 0; i < listWait.Count; i++)
        {
            if (listWait[i] != null)
            {
                listWait[i].listStickMan.Clear();
                listWait[i].gameObject.SetActive(false);
            }
        }
        listWait.Clear();

        // Cell
        for (int i = 0; i < listCell.Count; i++)
        {
            listCell[i].gameObject.SetActive(false);
        }
        listCell.Clear();

        // StickMan
        for (int i = 0; i < listStickMan.Count; i++)
        {
            listStickMan[i].gameObject.SetActive(false);
        }
        listStickMan.Clear();

        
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

                int currentLevelInRange = GameConfig.Data.CurrentLevel - pre; // ✅ chỉ trừ, không gán
                currentFeature = (int)(((float)currentLevelInRange / (float)CountLevel) * 100);
                nextFeature = (int)(((float)(currentLevelInRange + 1) / (float)CountLevel) * 100);
                break;
            }
        }

        GameConfig.Data.CurrentLevel++; // ✅ tăng level chính xác mỗi lần thắng

        Dialog dialog = DialogManager.Instance.OpenDialog<PopUp_Win>(null, null);
        ((PopUp_Win)dialog).CallStart(10,featureType,currentFeature,nextFeature);

    }
    public bool IsInsideGrid(Vector2Int cell)
    {
        return cell.x >= 0 && cell.x < height &&
               cell.y >= 0 && cell.y < width;
    }

    public bool CheckWin()
    {
        // Mặc định là win cho đến khi tìm thấy 1 DoorOut đang bật
        bool allHidden = true;

        for (int i = 0; i < listDoorout.Count; i++)
        {
            if (listDoorout[i] != null && listDoorout[i].gameObject.activeInHierarchy)
            {
                allHidden = false;
                break; // chỉ cần 1 cái bật là không win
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
        foreach (var doorIn in LevelControl.Instance.listDoorin)
        {
            if (doorIn.listStickman.Count > 0)
            {
                hasWaitingStickman = true;
                break;
            }
        }

        if (!hasWaitingStickman)
        {
            return false;
        }

        foreach (var doorIn in LevelControl.Instance.listDoorin)
        {
            if (doorIn.listStickman.Count > 0)
            {

                if (doorIn.HasAnyValidDirection()) 
                {
                    return false; 
                }
            }
        }

        return true;
    }

    public Vector2Int GetNearestCell(Vector3 worldPos)
    {
        // Tọa độ bắt đầu ở góc trên trái (nếu tâm lưới là (0,0))
        float halfWidth = LevelControl.Instance.width / 2f;
        float halfHeight = LevelControl.Instance.height / 2f;

        // Lấy vị trí tương đối trong grid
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



    // Trong LevelControl
    private bool isMovingDoors = false;

    public void MovePos()
    {
        if (!LevelControl.Instance.GamePlaying) return;
        if (LevelControl.Instance.PeningGame) return;
        if (!GameControl.Instance.isGamePlay) return;
        if (isMovingDoors) return;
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

            // Tính toán vị trí mới cho cả cột trước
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
                    Vector3 target = door.transform.localPosition - Vector3.forward * 4f * emptyCount;  // Dùng forward (Z)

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

            // Di chuyển đồng thời các door trong cột
            if (doorsToMove.Count > 0)
            {
                bool allComplete = false;
                int completedCount = 0;

                for (int k = 0; k < doorsToMove.Count; k++)
                {
                    var door = doorsToMove[k];
                    var target = targets[k];

                    door.transform.DOLocalMove(target, 0.25f).SetEase(Ease.Linear).OnComplete(() =>
                    {
                        door.RequestStickman();
                        completedCount++;
                        if (completedCount >= doorsToMove.Count)
                            allComplete = true;
                    });
                }

                yield return new WaitUntil(() => allComplete);
            }

            yield return null; // next col
        }

        isMovingDoors = false;
    }



    public void UseWait()
    {
        PoolingGame.Instance.WaitBooster(trfWait);
    }

    public void UseSuck(DoorInControl doorIn)
    {
        Vector2Int doorCell = GetNearestCell(doorIn.transform.localPosition);
        Vector3 doorPosition = doorIn.transform.localPosition;

        int range = 4; // 8x8
        int startX = Mathf.Max(0, doorCell.x - range);
        int endX = Mathf.Min(height, doorCell.x + range);
        int startY = Mathf.Max(0, doorCell.y - range);
        int endY = Mathf.Min(width, doorCell.y + range);

        // Sử dụng dictionary để tra cứu nhanh stickman theo vị trí
        Dictionary<Vector2Int, StickManControl> stickManByCell = new Dictionary<Vector2Int, StickManControl>();
        for (int s = 0; s < listStickMan.Count; s++)
        {
            var stick = listStickMan[s];
            if (stick.gameObject.activeInHierarchy)
            {
                Vector2Int stickCell = GetNearestCell(stick.transform.localPosition);
                stickManByCell[stickCell] = stick;
            }
        }

        // Duyệt qua các ô trong phạm vi
        for (int i = startX; i < endX; i++)
        {
            for (int j = startY; j < endY; j++)
            {
                if (StickManOccupied[i, j])
                {
                    Vector2Int cellPos = new Vector2Int(i, j);
                    if (stickManByCell.TryGetValue(cellPos, out StickManControl stick))
                    {
                        stick.SetStickManCell(cellPos, false);
                        doorIn.AddStickMan(stick);
                        stick.anim.SetTrigger("Run");
                        Transform stickTransform = stick.transform;

                        Vector3 startPos = stickTransform.localPosition;

                        Vector3 direction = doorPosition - startPos;

                        float stopDistance = 1.5f;
                        Vector3 normalizedDirection = direction.normalized;
                        Vector3 stopPoint = doorPosition - (normalizedDirection * stopDistance);

                        Vector3 midPoint = (stopPoint + doorPosition) / 2f;
                        midPoint.z += 2.5f; 
                        Vector3 perpendicular = Vector3.Cross(direction.normalized, Vector3.up);
                        midPoint += perpendicular * 0.5f; 
                        Vector3[] path = new Vector3[] { stopPoint, midPoint, doorPosition - Vector3.up*5 };

                        Sequence sq = DOTween.Sequence();

                        stick.anim.SetTrigger("Run");
                        
                        sq.Append(
                            stickTransform.DOLocalMove(stopPoint, 0.3f)
                                .SetEase(Ease.InOutSine)
                        );

                        sq.Insert(0.1f,
                            stickTransform.DOLocalPath(path, 0.7f, PathType.CatmullRom)
                                .SetEase(Ease.InOutQuad)
                        );
                        

                        sq.InsertCallback(0.1f, () =>
                        {
                            stick.anim.SetTrigger("Jump");
                        });
                        
                        sq.OnComplete(() =>
                        {
                            PushBoosterSuck(doorIn);


                        });

                        
                    }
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

        List<DoorOutControl> doorList = new List<DoorOutControl>(activatedDoors);
        for (int i = 0; i < doorList.Count; i++)
        {
            doorList[i].PushContron();
        }
        
            doorIn.listStickman.Clear();
        
    }

    [SerializeField] private GameObject UFOBooster;

    public void UseUFO(StickManControl stickMan)
    {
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

            // Bắt đầu từ stickMan trung tâm
            queue.Enqueue(stickMan);
            connectedSticks.Add(stickMan);

            while (queue.Count > 0)
            {
                StickManControl current = queue.Dequeue();
                Vector2Int currentCell = current.currentCell;

                // Duyệt 4 hướng
                for (int d = 0; d < directions.Length; d++)
                {
                    Vector2Int checkCell = currentCell + directions[d];

                    // Tìm stick khác ở vị trí này
                    for (int i = 0; i < listStickMan.Count; i++)
                    {
                        StickManControl other = listStickMan[i];
                        if (!other.gameObject.activeInHierarchy) continue;
                        if (other.GetColor() != targetColor) continue;
                        if (other == current) continue;

                        if (other.currentCell == checkCell && !connectedSticks.Contains(other))
                        {
                            connectedSticks.Add(other);
                            queue.Enqueue(other);
                        }
                    }
                }
            }

            // ✅ GIẢI PHÓNG CELL trước khi di chuyển
            for (int i = 0; i < connectedSticks.Count; i++)
            {
                StickManControl stick = connectedSticks[i];
                Vector2Int stickCell = stick.currentCell;

                // Giải phóng cell (tương tự UseSuck)
                stick.SetStickManCell(stickCell, false);
            }

            Sequence sq = DOTween.Sequence();

            for (int i = 0; i < connectedSticks.Count; i++)
            {
                connectedSticks[i].transform.SetParent(UFOBooster.transform);
                sq.Join(connectedSticks[i].transform.DOMove(Vector3.zero + Vector3.up * 5, 0.5f).SetEase(Ease.InOutSine));
                sq.Join(connectedSticks[i].transform.DOScale(Vector3.zero, 1f).SetEase(Ease.InOutSine));
            }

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

        // --- Gom các cửa ra theo màu ---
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

        // --- Gom stickman theo màu ---
        Dictionary<ColorType, List<StickManControl>> stickColor = new Dictionary<ColorType, List<StickManControl>>();
        for (int i = 0; i < stickman.Count; i++)
        {
            var stick = stickman[i];
            
            if (!stick.gameObject.activeInHierarchy) continue;

            ColorType color = stick.GetColor();
            if (!stickColor.TryGetValue(color, out var sticks))
            {
                sticks = new List<StickManControl>();
                stickColor[color] = sticks;
            }
            sticks.Add(stick);
        }

        // --- Gán stick vào cửa cùng màu ---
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
                if (!stick.gameObject.activeInHierarchy) continue;

                // 🔍 Tìm cửa cùng màu chưa đầy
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

        foreach (var door in activatedDoors)
        {
            if (!door.gameObject.activeInHierarchy) continue;

            List<StickManControl> list = door.listStickMan;
            Vector3 basePos = door.transform.position;

            // Tạo sequence tổng cho từng cửa
            Sequence doorSequence = DOTween.Sequence();

            for (int j = 0; j < list.Count; j++)
            {
                var stick = list[j];
                if (!stick.gameObject.activeInHierarchy || stick.isMoving || stick.isWait) continue;

                stick.isMoving = true;

                // Thêm độ lệch nhẹ để các stick không chồng lên nhau
                Vector3 targetPos = basePos + new Vector3(
                    Module.EasyRandom(-0.5f, 0.5f),
                    0,
                    Module.EasyRandom(-0.5f, 0.5f)
                );

                // Tạo sequence riêng cho từng stick
                doorSequence.AppendCallback(() =>
                {
                    stick.transform.DOScale(Vector3.one*0.5f, 0.2f).SetEase(Ease.InOutSine);
                    stick.transform.DOMove(targetPos, 0.5f)
                        .SetEase(Ease.InOutSine)
                        .OnComplete(() =>
                        {
                            stick.isMoving = false;
                            stick.gameObject.SetActive(false);

                            
                        });
                });

                // Delay giữa các stick (vd: 0.15s mỗi con)
                doorSequence.AppendInterval(0.1f);
            }
            doorSequence.AppendInterval(1.5f);
            doorSequence.OnComplete(() =>
            {
                UFOBooster.transform.DOMove(new Vector3(-17f, UFOBooster.transform.localPosition.y, UFOBooster.transform.localPosition.z),0.5f);
                PeningGame = false;
                GamePlaying = true;
                GameControl.Instance.isGamePlay = true;
                if (door.listStickMan.Count >= door.GetSlot())
                {
                    door.OnHide();

                    if (LevelControl.Instance.CheckWin())
                        LevelControl.Instance.OnWin();

                    LevelControl.Instance.MovePos();
                }
            });
        }



        // --- Dọn danh sách ---
        stickman.Clear();
    }


}

[System.Serializable]
public class FeatureData
{
    public FeatureType featureType;
    public int level;
}