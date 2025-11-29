using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

public class PoolingGame : Singleton<PoolingGame>
{
    [SerializeField] private CellControl preCell;
    [SerializeField] private List<CellControl> listCell;

    [SerializeField] private StickManControl preStickMan;
    [SerializeField] private List<StickManControl> listStickMan;

    [SerializeField] private DoorInControl preDoorIn;
    [SerializeField] private List<DoorInControl> listDoorIn;

    [SerializeField] private DoorOutControl preDoorOut;
    [SerializeField] private List<DoorOutControl> listDoorOut;

    [SerializeField] private WaitControl preWait;
    [SerializeField] private List<WaitControl> listWait;


    [SerializeField] private Transform preWall;
    [SerializeField] private List<Transform> listWall;

    [SerializeField] private TurnnedControl preTurnned;
    [SerializeField] private List<TurnnedControl> listTurnned;

    
    [SerializeField] private FrozenFeature preFrozen;
    [SerializeField] private List<FrozenFeature> listFrozen;

    [SerializeField] private Transform preCellShadow;
    [SerializeField] private List<Transform> listCellShadow;

    public void CallStart(System.Action eventDone)
    {
        StartCoroutine(SpawnGame(eventDone));
    }
    private IEnumerator SpawnGame(System.Action eventDone)
    {
        //
        for(int i = 0; i < 3; i++)
        {
            CellControl cell = Instantiate(preCell,Vector3.zero,Quaternion.identity,transform);
            cell.gameObject.SetActive(false);
            listCell.Add(cell);
            yield return null;
        }
        for (int i = 0; i < 3; i++)
        {
            StickManControl stickMan = Instantiate(preStickMan, Vector3.zero, Quaternion.identity, transform);
            stickMan.gameObject.SetActive(false);
            listStickMan.Add(stickMan);
            yield return null;
        }
        for (int i = 0; i < 3; i++)
        {
            DoorInControl doorIn = Instantiate(preDoorIn, Vector3.zero, Quaternion.identity, transform);
            doorIn.gameObject.SetActive(false);
            listDoorIn.Add(doorIn);
            yield return null;
        }
        for (int i = 0; i < 3; i++)
        {
            DoorOutControl doorOut = Instantiate(preDoorOut, Vector3.zero, Quaternion.identity, transform);
            doorOut.gameObject.SetActive(false);
            listDoorOut.Add(doorOut);
            yield return null;
        }
        for (int i = 0; i < 3; i++)
        {
            WaitControl wait = Instantiate(preWait, Vector3.zero, Quaternion.identity, transform);
            wait.gameObject.SetActive(false);
            listWait.Add(wait);
            yield return null;
        }
        for (int i = 0; i < 3; i++)
        {
            Transform wall = Instantiate(preWall, Vector3.zero, Quaternion.identity, transform);
            wall.gameObject.SetActive(false);
            listWall.Add(wall);
            yield return null;
        }
        for (int i = 0; i < 3; i++)
        {
            TurnnedControl turnned = Instantiate(preTurnned, Vector3.zero, Quaternion.identity, transform);
            turnned.gameObject.SetActive(false);
            listTurnned.Add(turnned);
            yield return null;
        }
        for (int i = 0; i < 3; i++)
        {
            FrozenFeature frozen = Instantiate(preFrozen, Vector3.zero, Quaternion.identity, transform);
            frozen.gameObject.SetActive(false);
            listFrozen.Add(frozen);
            yield return null;
        }
        for(int i = 0;i < 3; i++)
        {
            Transform go = Instantiate(preCellShadow, Vector3.zero, Quaternion.identity, transform);
            go.gameObject.SetActive(false);
            listCellShadow.Add(go);
            yield return null;
        }

        yield return null;
        eventDone?.Invoke();
        GameManager.Instance.DonePooing = true;
    }

    public CellControl SpawnCell(Transform parent)
    {
        for(int i = 0; i < listCell.Count; i++)
        {
            if (!listCell[i].gameObject.activeInHierarchy)
            {
                listCell[i].gameObject.SetActive(true);
                listCell[i].transform.parent = parent;
                return listCell[i];
            }
        }
        CellControl go = Instantiate(preCell,Vector3.zero, Quaternion.identity, parent);
        go.gameObject.SetActive(true);
        listCell.Add(go);
        return go;
    }
    public StickManControl SpawnStickMan(Transform parent)
    {
        for(int i = 0; i < listStickMan.Count; i++)
        {
            if (!listStickMan[i].gameObject.activeInHierarchy)
            {
                listStickMan[i].gameObject.SetActive(true);
                listStickMan[i].transform.parent = parent;
                return listStickMan[i];
            }
        }
        StickManControl go = Instantiate(preStickMan,Vector3.zero, Quaternion.identity, parent);
        go.gameObject.SetActive(true);
        listStickMan.Add(go);
        return go;
    }
    public DoorInControl SpawnDoorIn(Transform parent)
    {
        for(int i = 0; i < listDoorIn.Count; i++)
        {
            if (!listDoorIn[i].gameObject.activeInHierarchy)
            {
                listDoorIn[i].gameObject.SetActive(true);
                listDoorIn[i].transform.parent = parent;
                return listDoorIn[i];
            }
        }
        DoorInControl go = Instantiate(preDoorIn,Vector3.zero, Quaternion.identity, parent);
        go.gameObject.SetActive(true);
        listDoorIn.Add(go);
        return go;
    }
    public DoorOutControl SpawnDoorOut(Transform parent)
    {
        for(int i = 0; i < listDoorOut.Count; i++)
        {
            if (!listDoorOut[i].gameObject.activeInHierarchy)
            {
                listDoorOut[i].gameObject.SetActive(true);
                listDoorOut[i].transform.parent = parent;
                return listDoorOut[i];
            }
        }
        DoorOutControl go = Instantiate(preDoorOut,Vector3.zero, Quaternion.identity, parent);
        go.gameObject.SetActive(true);
        listDoorOut.Add(go);
        return go;
    }
    public WaitControl SpawnWait(Transform parent)
    {
        for(int i = 0; i < listWait.Count; i++)
        {
            if (!listWait[i].gameObject.activeInHierarchy)
            {
                listWait[i].gameObject.SetActive(true);
                listWait[i].transform.parent = parent;
                return listWait[i];
            }
        }
        WaitControl go = Instantiate(preWait,Vector3.zero, Quaternion.identity, parent);
        go.gameObject.SetActive(true);
        listWait.Add(go);
        return go;
    }
    public TurnnedControl SpawnTurnned(Transform parent)
    {
        for(int i = 0; i < listTurnned.Count; i++)
        {
            if (!listTurnned[i].gameObject.activeInHierarchy)
            {
                listTurnned[i].gameObject.SetActive(true);
                listTurnned[i].transform.parent = parent;
                return listTurnned[i];
            }
        }
        TurnnedControl go = Instantiate(preTurnned,Vector3.zero, Quaternion.identity, parent);
        go.gameObject.SetActive(true);
        listTurnned.Add(go);
        return go;
    }
    public GameObject SpawnWall(Transform parent)
    {
        for(int i = 0; i < listWall.Count; i++)
        {
            if (!listWall[i].gameObject.activeInHierarchy)
            {
                listWall[i].gameObject.SetActive(true);
                listWall[i].transform.parent = parent;
                return listWall[i].gameObject;
            }
        }
        Transform go = Instantiate(preWall,Vector3.zero, Quaternion.identity, parent);
        go.gameObject.SetActive(true);
        listWall.Add(go);
        return go.gameObject;
    }
    public FrozenFeature SpawnFrozen(Transform parent)
    {
        for(int i = 0; i < listFrozen.Count; i++)
        {
            if (!listFrozen[i].gameObject.activeInHierarchy)
            {
                listFrozen[i].gameObject.SetActive(true);
                listFrozen[i].transform.parent = parent;
                return listFrozen[i];
            }
        }
        FrozenFeature go = Instantiate(preFrozen,Vector3.zero, Quaternion.identity, parent);
        go.gameObject.SetActive(true);
        listFrozen.Add(go);
        return go;
    }

    public void WaitBooster(Transform parent)
    {
        WaitControl go = Instantiate(preWait, Vector3.zero, Quaternion.identity, parent);
        go.transform.localScale = Vector3.zero;
        go.slot = 32;
        go.slotType = SlotType.Slot32;
        go.slotTxtNum = 32;
        go.txtNum.text = string.Concat(32);
        
        LevelControl.Instance.listWait.Insert(0, go);

        if (LevelControl.Instance.listWait.Count > 1)
        {
            go.transform.localPosition = LevelControl.Instance.listWait[1].transform.localPosition + Vector3.right * 3;
        }
        else
        {
            go.transform.localPosition = Vector3.zero;
        }

        go.transform.DOScale(Vector3.one, 0.25f).SetEase(Ease.OutBack);

        for (int i = 1; i < LevelControl.Instance.listWait.Count; i++)
        {
            var wait = LevelControl.Instance.listWait[i];
            Vector3 pos = wait.transform.localPosition;
            Vector3 target = new Vector3(pos.x - 3f, pos.y, pos.z);
            wait.transform.DOLocalMove(target, 0.3f).SetEase(Ease.OutQuad);
        }
    }

    public GameObject SpawnCellShadow(Transform parent)
    {
       
        for(int i = 0; i < listCellShadow.Count; i++)
        {
            if (!listCellShadow[i].gameObject.activeInHierarchy)
            {
                listCellShadow[i].transform.SetParent(parent);
                listCellShadow[i].gameObject.SetActive(true);
                return listCellShadow[i].gameObject;
            }
        }
        Transform go = Instantiate(preCellShadow, Vector3.zero, Quaternion.identity, parent);
        go.gameObject.SetActive(true);
        listCellShadow.Add(go);
        return go.gameObject;
    }

}
