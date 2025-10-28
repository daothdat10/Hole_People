using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class LevelDesign : MonoBehaviour
{
    public LevelModel resource;
    public int Indexlevel;
    public int width;
    public int height;
    public float space;
    [FoldoutGroup("References")]public Transform trfCell;
    [FoldoutGroup("References")] public GameObject preCell;

    [Button]
    public void SpawnGrid()
    {
        float startX = -width / 2f*space + space*0.5f;
        float startY = height / 2f*space - space*0.5f;

        for(int i = 0; i < height; i++)
        {
            for(int j = 0; j < width; j++)
            {
                GameObject go = Instantiate(preCell,Vector3.zero,Quaternion.identity,trfCell);
                go.name = i + " " + j;
                go.transform.localPosition = Module.ReturnVector3(startX + j*space, 0, startY - i * space);
                go.GetComponent<CellEditor>().levelDesign = this;
            }
        }
    }

    [Button]
    private void RemoveGrid()
    {
        CellEditor[] render = trfCell.GetComponentsInChildren<CellEditor>();
        for (int i = 0; i < render.Length; i++) DestroyImmediate(render[i].gameObject);
    }

    [FoldoutGroup("References")] public Transform trfparent;
    [FoldoutGroup("References")] public GameObject prePoint;
    [Button]
    public void SpawnPoint()
    {
        float startX = -2.2f;
        float startY = 1.5f;
        for(int i = 0; i < 4;i++)
        {
            for(int j = 0;j < 8; j++)
            {
                GameObject go = Instantiate(prePoint, Vector3.zero, Quaternion.identity, trfparent);
                go.transform.localPosition = Module.ReturnVector3(startX + i*1.5f, startY -j*0.5f,0);
            }
        }
    }

    
    [FoldoutGroup("References")] public GameObject preStickMan;
    [FoldoutGroup("References")] public Transform trfStickMan;
   
    public void SpawnStickMan(Vector3 pos,ColorType colorType)
    {
        GameObject go = Instantiate (preStickMan,Vector3.zero,Quaternion.identity, trfStickMan);
        go.transform.localPosition = Module.ReturnVector3(pos.x, pos.y, pos.z);
        go.GetComponent<StickManEditor>().levelDesign=this;
        go.GetComponent<StickManEditor>().colorType= colorType;
        go.GetComponent<StickManEditor>().LoadColor(colorType);
    }

    [Button]
    public void RemoveStickMan()
    {
        StickManEditor[] render = trfStickMan.GetComponentsInChildren<StickManEditor>();
        for (int i = 0; i < render.Length; i++) { DestroyImmediate(render[i].gameObject); }
    }

    [FoldoutGroup("References")] public Transform trfdoorIn;
    [FoldoutGroup("References")] public GameObject preDoorIn;
    public void SpawnDoorIn(Vector3 pos,ColorType colorType)
    {
        GameObject go = Instantiate(preDoorIn,Vector3.zero,Quaternion.identity,trfdoorIn);
        go.name = "Door "+colorType.ToString();
        go.transform.localPosition = Module.ReturnVector3(pos.x, pos.y, pos.z);
        go.GetComponent<DoorInEditor>().levelDesign = this;
        go.GetComponent<DoorInEditor>().colorType = colorType;
        go.GetComponent<DoorInEditor>().LoadColor(colorType);
    }

    [FoldoutGroup("References")] public Transform trfdoorOut;
    [FoldoutGroup("References")] public GameObject predoorOut;
    [FoldoutGroup("References")] public int widthDoorOut;
    [FoldoutGroup("References")] public int heighDoorOut;

    [Button]
    public void RemoveDoorIn()
    {
        DoorInEditor[] render = trfdoorIn.GetComponentsInChildren<DoorInEditor>();
        for(int i=0; i<render.Length; i++)  DestroyImmediate(render[i].gameObject);
    }



    [FoldoutGroup("References")] public float spacingXDoorOut;
    [FoldoutGroup("References")] public float spacingYDoorOut;
    
    public void SpawnDoorOut(float startY)
    {
        

        // SỬA: tính startX đúng để lưới nằm giữa
        float startX = (widthDoorOut - 1) * spacingXDoorOut / 2f;
        

        for (int i = 0; i < heighDoorOut; i++)
        {
            for (int j = 0; j < widthDoorOut; j++)
            {
                GameObject go = Instantiate(predoorOut, Vector3.zero, Quaternion.identity, trfdoorOut);
                go.name = i + " " + j;
                go.transform.localPosition = Module.ReturnVector3(startX - j * spacingXDoorOut, 1, startY + i * spacingYDoorOut);
                go.GetComponent<DoorOutEditor>().levelDesign = this;
                go.GetComponent<DoorOutEditor>().doorType = DoorType.OutGrid;
            }
        }
    }
    [Button]
    public void RemoveDoorOut()
    {
        DoorOutEditor[] render = trfdoorOut.GetComponentsInChildren<DoorOutEditor>();
        for(int i=0; i < render.Length; i++) DestroyImmediate(render[i].gameObject);
    }

    [FoldoutGroup("References")] public Transform trfWait;
    [FoldoutGroup("References")] public GameObject preWait;
    [FoldoutGroup("References")] public int numWait;
    [FoldoutGroup("References")] public float spaceXWait;


    public void SpawnWait(float startYWait)
    {
        float startX = (numWait - 1) * spaceXWait / 2;
        for (int i = 0; i < numWait; i++) {
            //Fill 
            GameObject go = Instantiate(preWait,Vector3.zero, Quaternion.identity,trfWait);
            go.transform.localPosition = Module.ReturnVector3(startX - i* spaceXWait,0, startYWait);
            go.GetComponent<WaitEditor>().levelDesign = this;
        }
    }

    [Button]
    public void RemoveWait()
    {
        WaitEditor[] render = trfWait.GetComponentsInChildren<WaitEditor>();
        for(int i=0;i<render.Length;i++) DestroyImmediate(render[i].gameObject);
    }

    [Button]
    public void ClearEditor()
    {
        // Xóa sạch các đối tượng cũ trước khi load
        RemoveGrid();
        RemoveStickMan();
        RemoveDoorIn();
        RemoveDoorOut();
        RemoveWait();
    }

    [Button]
    public void Save()
    {
#if UNITY_EDITOR
        resource = null;
        resource = Resources.Load<LevelModel>("Levels/Level" + Indexlevel);
        if (resource == null) {
            resource = ScriptableObject.CreateInstance<LevelModel>();
            UnityEditor.AssetDatabase.CreateAsset(resource, "Assets/Hole People/Resources/Levels/Level" + Indexlevel + ".asset");
            UnityEditor.AssetDatabase.SaveAssets();
            resource.ID = Indexlevel - 1;
        }
        resource.gridData = new GridData();
        resource.gridData.listCell = new List<CellData>();
        resource.gridData.listStickMan = new List<StickManData>();
        resource.gridData.listDoorIn = new List<DoorInGridData>();
        resource.gridData.listDoorOut = new List<DoorOutGridData>();
        resource.gridData.listWait = new List<WaitData>();
        resource.gridData.width = this.width;
        resource.gridData.height = this.height;
        resource.gridData.widthDoorOut = this.widthDoorOut;
        resource.gridData.heightDoorOut = this.heighDoorOut;

        CellEditor[] cellGrid = trfCell.GetComponentsInChildren<CellEditor>();
        for(int i=0; i < cellGrid.Length; i++)
        {
            CellData cellData = new CellData();
            string[] numbers = cellGrid[i].gameObject.name.Split(' ');
            cellData.i = int.Parse(numbers[0]);
            cellData.j = int.Parse(numbers[1]);
            cellData.cellType = cellGrid[i].cellType;
            resource.gridData.listCell.Add(cellData);
        }

        StickManEditor[] stickMan = trfStickMan.GetComponentsInChildren<StickManEditor>();
        for(int i=0;i < stickMan.Length; i++)
        {
            StickManData data = new StickManData();
            data.posX = stickMan[i].transform.localPosition.x;
            data.posY = stickMan[i].transform.localPosition.y;
            data.posZ = stickMan[i].transform.localPosition.z;

            data.colorType = stickMan[i].colorType;
            resource.gridData.listStickMan.Add(data);
        }

        DoorInEditor[] doorIn = trfdoorIn.GetComponentsInChildren<DoorInEditor>();
        for(int i=0; i < doorIn.Length; i++)
        {
            DoorInGridData data = new DoorInGridData();
            data.posX = doorIn[i].transform.localPosition.x;
            data.posY = doorIn[i].transform.localPosition.y;
            data.posZ = doorIn[i].transform.localPosition.z;
            data.colorType=doorIn[i].colorType;
            data.doorType =DoorType.InGrid;
            data.slotType = doorIn[i].DoorSlot;
            resource.gridData.listDoorIn.Add(data);
        }
        DoorOutEditor[] doorOut = trfdoorOut.GetComponentsInChildren<DoorOutEditor>();
        for (int i = 0; i < doorOut.Length; i++)
        {
            DoorOutGridData data = new DoorOutGridData();
            data.posX = doorOut[i].transform.localPosition.x;
            data.posY = doorOut[i].transform.localPosition.y;
            data.posZ = doorOut[i].transform.localPosition.z;
            string[] numbers = doorOut[i].gameObject.name.Split(' ');
            data.i = int.Parse(numbers[0]);
            data.j = int.Parse(numbers[1]);
            data.colorType = doorOut[i].colorType;
            data.doorType = DoorType.OutGrid;
            data.slotType = doorOut[i].slotType;
            resource.gridData.listDoorOut.Add(data);
        }

        WaitEditor[] waits = trfWait.GetComponentsInChildren<WaitEditor>();
        for (int i = 0; i < waits.Length; i++)
        {
            WaitData data = new WaitData();
           data.posX = waits[i].transform.localPosition.x;
           data.posY = waits[i].transform.localPosition.y;
           data.posZ = waits[i].transform.localPosition.z;
            data.slotType = waits[i].slotType;
            resource.gridData.listWait.Add(data);
        }
        
        resource.SetDirty();
        CustomFile<LevelModel>.Save(resource, "Levels", "Level " + Indexlevel);
#endif
    }

    [Button]
    public void LoadLevel()
    {
        ClearEditor();

        // Tải resource từ Resources/Levels
        resource = Resources.Load<LevelModel>("Levels/Level" + Indexlevel);
        if (resource == null)
        {
            Debug.LogError("Không tìm thấy Level: " + Indexlevel);
            return;
        }

        // Gán lại thông tin kích thước level
        this.width = resource.gridData.width;
        this.height = resource.gridData.height;
        this.heighDoorOut = resource.gridData.heightDoorOut;
        this.widthDoorOut = resource.gridData.widthDoorOut;
        

        // === Spawn Grid ===
        float startX = -width / 2f * space + space * 0.5f;
        float startY = height / 2f * space - space * 0.5f;

        foreach (var cellData in resource.gridData.listCell)
        {
            GameObject go = Instantiate(preCell, Vector3.zero, Quaternion.identity, trfCell);
            go.name = cellData.i + " " + cellData.j;
            go.transform.localPosition = Module.ReturnVector3(startX + cellData.j * space, 0, startY - cellData.i * space);

            CellEditor editor = go.GetComponent<CellEditor>();
            editor.levelDesign = this;
            editor.cellType = cellData.cellType;
            editor.LoadCellType(cellData.cellType); // Nếu bạn có hàm load màu hoặc kiểu ô
        }

        // === Spawn StickMan ===
        foreach (var stickData in resource.gridData.listStickMan)
        {
            Vector3 pos = new Vector3(stickData.posX, stickData.posY, stickData.posZ);
            SpawnStickMan(pos, stickData.colorType);
        }

        // === Spawn Door In ===
        foreach (var doorIn in resource.gridData.listDoorIn)
        {

            GameObject go = Instantiate(preDoorIn, Vector3.zero, Quaternion.identity, trfdoorIn);
            go.transform.localPosition = Module.ReturnVector3(doorIn.posX, doorIn.posY, doorIn.posZ);
            DoorInEditor doorInEditor = go.GetComponent<DoorInEditor>();
            doorInEditor.levelDesign = this;
            doorInEditor.DoorSlot = doorIn.slotType;
            doorInEditor.colorType = doorIn.colorType;
            doorInEditor.LoadColor(doorIn.colorType); 


        }


        // === Spawn Door Out ===
        foreach (var doorOut in resource.gridData.listDoorOut)
        {
            Vector3 pos = new Vector3(doorOut.posX, doorOut.posY, doorOut.posZ);
            GameObject go = Instantiate(predoorOut, Vector3.zero, Quaternion.identity, trfdoorOut);
            go.transform.localPosition = pos;
            go.name = doorOut.i + " " + doorOut.j;
            DoorOutEditor editor = go.GetComponent<DoorOutEditor>();
            editor.levelDesign = this;
            editor.colorType = doorOut.colorType;
            editor.slotType = doorOut.slotType;
            editor.LoadColor(doorOut.colorType);
        }

        // === Spawn Wait ===
        foreach (var waitData in resource.gridData.listWait)
        {
            Vector3 pos = new Vector3(waitData.posX, waitData.posY, waitData.posZ);
            GameObject go = Instantiate(preWait, Vector3.zero, Quaternion.identity, trfWait);
            go.transform.localPosition = pos;

            WaitEditor editor = go.GetComponent<WaitEditor>();
            editor.levelDesign = this;
        }



        Debug.Log($"✅ Load Level {Indexlevel} thành công!");
    }


}
