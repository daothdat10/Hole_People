using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.ProBuilder.Shapes;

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

    
    

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        // Lấy toàn bộ stickman trong scene (hoặc chỉ trong LevelDesign nếu muốn)
        StickManEditor[] allStickmen = FindObjectsOfType<StickManEditor>(true);
        // Nếu không có thì vẫn vẽ một khung nhỏ (hoặc có thể return;). Ở đây ta return để không vẽ.
        if (allStickmen == null) return;

        // Đếm theo màu
        Dictionary<ColorType, int> colorCounts = new Dictionary<ColorType, int>();
        foreach (var stick in allStickmen)
        {
            if (!colorCounts.ContainsKey(stick.colorType))
                colorCounts[stick.colorType] = 0;
            colorCounts[stick.colorType]++;
        }

        // Tạo area (kích thước động theo số màu)
        int lines = System.Enum.GetValues(typeof(ColorType)).Length;
        float lineHeight = 18f;
        float padding = 8f;
        float width = 200f;
        float height = padding * 2 + (lines + 1) * lineHeight; // +1 cho tiêu đề
        Rect area = new Rect(10, 10, width, height);

        // Bắt đầu vẽ GUI trong SceneView
        Handles.BeginGUI();
        try
        {
            // Vẽ nền bán trong suốt
            Color prev = GUI.color;
            GUI.color = new Color(0f, 0f, 0f, 0.6f);
            GUI.Box(area, GUIContent.none);
            GUI.color = prev;

            // Tiêu đề
            GUIStyle titleStyle = new GUIStyle(EditorStyles.boldLabel);
            titleStyle.fontSize = 14;
            titleStyle.normal.textColor = Color.white;
            Rect titleRect = new Rect(area.x + padding, area.y + 4, width - padding * 2, lineHeight);
            GUI.Label(titleRect, "Stickman Count", titleStyle);

            // Nội dung theo từng màu (theo đúng thứ tự enum)
            GUIStyle textStyle = new GUIStyle(EditorStyles.label);
            textStyle.fontSize = 13;
            textStyle.richText = true;

            int idx = 0;
            foreach (ColorType type in System.Enum.GetValues(typeof(ColorType)))
            {
                int count = colorCounts.ContainsKey(type) ? colorCounts[type] : 0;
                Color c = GetColorFromType(type);
                string hex = ColorUtility.ToHtmlStringRGB(c);
                string line = $"<color=#{hex}>{type}</color>: {count}";

                Rect lineRect = new Rect(area.x + padding, area.y + padding + (idx + 1) * lineHeight, width - padding * 2, lineHeight);
                GUI.Label(lineRect, line, textStyle);
                idx++;
            }
        }
        catch (System.Exception ex)
        {
            // Nếu có lỗi hiếm xảy ra, không cho Unity crash repaint
            Debug.LogWarning("OnDrawGizmos GUI error: " + ex.Message);
        }
        finally
        {
            Handles.EndGUI();
        }
    }

    private Color GetColorFromType(ColorType type)
    {
        switch (type)
        {
            case ColorType.Blue: return new Color(0.2f, 0.4f, 1f);
            case ColorType.Brown: return new Color(0.55f, 0.27f, 0.07f);
            case ColorType.Cyan: return Color.cyan;
            case ColorType.Green: return Color.green;
            case ColorType.Orange: return new Color(1f, 0.55f, 0f);
            case ColorType.Pink: return new Color(1f, 0.4f, 0.7f);
            case ColorType.Red: return Color.red;
            case ColorType.Violet: return new Color(0.6f, 0.2f, 1f);
            case ColorType.Yellow: return Color.yellow;
            default: return Color.white;
        }
    }
#endif
    [Button]
    private void RemoveGrid()
    {
        CellEditor[] render = trfCell.GetComponentsInChildren<CellEditor>();
        for (int i = 0; i < render.Length; i++) DestroyImmediate(render[i].gameObject);
    }

   /* [FoldoutGroup("References")] public Transform trfparent;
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
    }*/

    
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
    
    public void SpawnStickManForTurnned(Vector3 pos,Vector3 rot,ColorType colorType,Transform parent)
    {
        GameObject go = Instantiate (preStickMan,Vector3.zero,Quaternion.identity, parent);
        go.transform.localPosition = Module.ReturnVector3(pos.x, pos.y, pos.z);
        go.transform.localRotation = Quaternion.Euler(rot.x, rot.y, rot.z);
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
                go.transform.localPosition = Module.ReturnVector3(startX - j * spacingXDoorOut, 0, startY + i * spacingYDoorOut);
                go.GetComponent<DoorOutEditor>().levelDesign = this;
                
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

    [FoldoutGroup("References")] public Transform trfWall;
    [FoldoutGroup("References")] public GameObject preWall;

    public void SpawnWall(Vector3 pos)
    {
        GameObject go = Instantiate(preWall, Vector3.zero, Quaternion.identity, trfWall);
        go.transform.localPosition = Module.ReturnVector3(pos.x,pos.y,pos.z);   
        WallEditor wallEditor = go.GetComponent<WallEditor>();
        wallEditor.levelDesign = this;
    }

    [Button] public void RemoveWall() {
        WallEditor[] render = trfWall.GetComponentsInChildren<WallEditor>();
        for(int i = 0; i < render.Length; i++)
        {
            DestroyImmediate(render[i].gameObject);
        }
        
    }

    [FoldoutGroup("References")] public Transform trfTurnned;
    [FoldoutGroup("References")] public GameObject preTurnned;

    public void SpawnTurnned(Vector3 pos)
    {
        GameObject go = Instantiate(preTurnned,Vector3.zero, Quaternion.identity,trfTurnned);
        go.transform.localPosition = Module.ReturnVector3(pos.x,pos.y,pos.z);
        TurnnedEditor turnned = go.GetComponent<TurnnedEditor>();
        turnned.levelDesign = this;
    }
    [Button]
    public void RemoveTurnned()
    {
        TurnnedEditor[] render = trfTurnned.GetComponentsInChildren<TurnnedEditor>();
        for(int i=0;i< render.Length; i++) { DestroyImmediate(render[i].gameObject);}
    }

    [FoldoutGroup("References")] public Transform trfFrozen;
    [FoldoutGroup("References")] public GameObject preFrozen;

    public void SpawnFrozen(Vector3 pos, SlotFrozen slotFrozen)
    {
        GameObject go = Instantiate(preFrozen, Vector3.zero, Quaternion.identity, trfFrozen);
        go.transform.localPosition = Module.ReturnVector3(pos.x,pos.y, pos.z);
        FrozenEditor frozen = go.GetComponent<FrozenEditor>();
        frozen.levelDesign = this;
        frozen.slotFrozen = slotFrozen;
        frozen.txtSlotFrozen = frozen.GetComponentInChildren<TextMeshPro>();
        if (slotFrozen == SlotFrozen.Slot30)
        {
            frozen.txtSlotFrozen.text = string.Concat(30);
        }
        else if (slotFrozen == SlotFrozen.Slot60)
        {
            frozen.txtSlotFrozen.text = string.Concat(60);
        }
        else if (slotFrozen == SlotFrozen.Slot90)
        {
            frozen.txtSlotFrozen.text = string.Concat(90);
        }
        
    }

    [Button]
    public void RemoveFrozen()
    {
        FrozenEditor[] render = trfFrozen.GetComponentsInChildren<FrozenEditor>();
        for(int j=0;j< render.Length; j++)
        {
            DestroyImmediate(render[j].gameObject);
        }
    }

    [Button]
    public void ClearEditor()
    {
        RemoveFrozen();
        RemoveTurnned();
       RemoveWall();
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
        resource.gridData.listWall = new List<WallData>();
        resource.gridData.listTurnned = new List<TurnnedData>();
        resource.gridData.listFrozen = new List<FrozenData>();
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
            data.stickmanType = stickMan[i].stickManType;
            data.slotFrozen = stickMan[i].slotFrozen;
            data.isTurnned = stickMan[i].GetTurnned();
            resource.gridData.listStickMan.Add(data);
        }

        WallEditor[] wallEdit = trfWall.GetComponentsInChildren<WallEditor>();
        for(int i=0;i < wallEdit.Length; i++)
        {
            WallData data = new WallData();
            data.posX = wallEdit[i].transform.localPosition.x;
            data.posY = wallEdit[i].transform.localPosition.y;
            data.posZ = wallEdit[i].transform.localPosition.z;

            resource.gridData.listWall.Add(data);
        }

        DoorInEditor[] doorIn = trfdoorIn.GetComponentsInChildren<DoorInEditor>();
        for(int i=0; i < doorIn.Length; i++)
        {
            DoorInGridData data = new DoorInGridData();
            data.posX = doorIn[i].transform.localPosition.x;
            data.posY = doorIn[i].transform.localPosition.y;
            data.posZ = doorIn[i].transform.localPosition.z;
            data.colorType=doorIn[i].colorType;
            data.doorType=doorIn[i].doorType;
            data.slotType = doorIn[i].DoorSlot;
            if (doorIn[i].doorType == DoorType.Key)
            {
                data.key = doorIn[i].keyData;
                doorIn[i].lockData = null;
            }
            else if (doorIn[i].doorType == DoorType.Lock)
            {
                data.lockKey = doorIn[i].lockData;
                doorIn[i].keyData = null;
            }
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

        TurnnedEditor[] turnnedEditors = trfTurnned.GetComponentsInChildren<TurnnedEditor>();
        for (int i = 0; i < turnnedEditors.Length; i++)
        {
            TurnnedEditor turnned = turnnedEditors[i];

            TurnnedData data = new TurnnedData();
            data.posX = turnned.transform.localPosition.x;
            data.posY = turnned.transform.localPosition.y;
            data.posZ = turnned.transform.localPosition.z;
            data.rotX = turnned.transform.localRotation.eulerAngles.x;
            data.rotY = turnned.transform.localRotation.eulerAngles.y;
            data.rotZ = turnned.transform.localRotation.eulerAngles.z;

            StickManEditor[] childSticks = turnned.GetComponentsInChildren<StickManEditor>();
            foreach (var stick in childSticks)
            {
                StickManData sData = new StickManData();
                sData.posX = stick.transform.localPosition.x;
                sData.posY = stick.transform.localPosition.y;
                sData.posZ = stick.transform.localPosition.z;
                sData.rotX = stick.transform.localRotation.eulerAngles.x;
                sData.rotY = stick.transform.localRotation.eulerAngles.y;
                sData.rotZ = stick.transform.localRotation.eulerAngles.z;
                sData.colorType = stick.colorType;
                sData.stickmanType = stick.stickManType;
                sData.isTurnned = stick.isTurnned;

                data.listStickTurnned.Add(sData);
            }

            resource.gridData.listTurnned.Add(data);
        }

        FrozenEditor[] frozenEditor = trfFrozen.GetComponentsInChildren<FrozenEditor>();
        for (int i = 0; i < frozenEditor.Length; i++) {
            FrozenData frozenData = new FrozenData();
            frozenData.posX = frozenEditor[i].transform.localPosition.x;
            frozenData.posY = frozenEditor[i].transform.localPosition.y;
            frozenData.posZ = frozenEditor[i].transform.localPosition.z;
            frozenData.slotFrozen = frozenEditor[i].slotFrozen;
            resource.gridData.listFrozen.Add(frozenData);
        }

        resource.SetDirty();
        CustomFile<LevelModel>.Save(resource, "Levels", "Level " + Indexlevel);

#endif
    }

    [Button]
    public void LoadLevel()
    {
        ClearEditor();

        
        resource = Resources.Load<LevelModel>("Levels/Level" + Indexlevel);
        if (resource == null)
        {
            Debug.LogError("Không tìm thấy Level: " + Indexlevel);
            return;
        }


        this.width = resource.gridData.width;
        this.height = resource.gridData.height;
        this.heighDoorOut = resource.gridData.heightDoorOut;
        this.widthDoorOut = resource.gridData.widthDoorOut;
        

   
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
            editor.LoadCellType(cellData.cellType); 
        }

       
        foreach (var stickData in resource.gridData.listStickMan)
        {
            GameObject go = Instantiate(preStickMan, Vector3.zero, Quaternion.identity, trfStickMan);
            go.transform.localPosition = Module.ReturnVector3(stickData.posX, stickData.posY, stickData.posZ);
            StickManEditor stickEditor = go.GetComponent<StickManEditor>();
            stickEditor.levelDesign = this;
           
            stickEditor.colorType = stickData.colorType;
            stickEditor.stickManType = stickData.stickmanType;
            stickEditor.slotFrozen = stickData.slotFrozen;
            stickEditor.isTurnned = stickData.isTurnned;
            stickEditor.LoadColor(stickData.colorType);
        }

        foreach (var doorIn in resource.gridData.listDoorIn)
        {

            GameObject go = Instantiate(preDoorIn, Vector3.zero, Quaternion.identity, trfdoorIn);
            go.transform.localPosition = Module.ReturnVector3(doorIn.posX, doorIn.posY, doorIn.posZ);
            DoorInEditor doorInEditor = go.GetComponent<DoorInEditor>();
            doorInEditor.levelDesign = this;
            doorInEditor.DoorSlot = doorIn.slotType;
            doorInEditor.doorType = doorIn.doorType;
            doorInEditor.colorType = doorIn.colorType;
            if(doorInEditor.doorType == DoorType.Key)
            {
                doorIn.key = doorInEditor.keyData;
            }
            else if (doorInEditor.doorType == DoorType.Lock)
            {
                doorIn.lockKey = doorInEditor.lockData;
            }
                doorInEditor.LoadColor(doorIn.colorType); 


        }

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

        foreach (var waitData in resource.gridData.listWait)
        {
            Vector3 pos = new Vector3(waitData.posX, waitData.posY, waitData.posZ);
            GameObject go = Instantiate(preWait, Vector3.zero, Quaternion.identity, trfWait);
            go.transform.localPosition = pos;

            WaitEditor editor = go.GetComponent<WaitEditor>();
            editor.levelDesign = this;
        }
        
        foreach (var wallData in resource.gridData.listWall)
        {
            Vector3 pos = new Vector3(wallData.posX, wallData.posY, wallData.posZ);
            GameObject go = Instantiate(preWall, Vector3.zero, Quaternion.identity, trfWall);
            go.transform.localPosition = pos;

            WallEditor wallEditor = go.GetComponent<WallEditor>();
            wallEditor.levelDesign = this;
        }

        for(int i = 0; i < resource.gridData.listFrozen.Count; i++)
        {
            GameObject go = Instantiate(preFrozen, Vector3.zero, Quaternion.identity, trfFrozen);
            go.transform.localPosition = new Vector3(resource.gridData.listFrozen[i].posX, resource.gridData.listFrozen[i].posY, resource.gridData.listFrozen[i].posZ);
            FrozenEditor frozenEditor = go.GetComponent<FrozenEditor>();
            frozenEditor.levelDesign = this;
            frozenEditor.slotFrozen = resource.gridData.listFrozen[i].slotFrozen;
            if (frozenEditor.slotFrozen == SlotFrozen.Slot30)
            {
                frozenEditor.txtSlotFrozen.text = string.Concat(30);
            }
            else if (frozenEditor.slotFrozen == SlotFrozen.Slot60)
            {
                frozenEditor.txtSlotFrozen.text = string.Concat(60);
            }
            else if (frozenEditor.slotFrozen == SlotFrozen.Slot90)
            {
                frozenEditor.txtSlotFrozen.text = string.Concat(90);
            }
        }

        foreach (var turnData in resource.gridData.listTurnned)
        {
            Vector3 pos = new Vector3(turnData.posX, turnData.posY, turnData.posZ);
            Quaternion rot = Quaternion.Euler(turnData.rotX, turnData.rotY, turnData.rotZ);

            GameObject go = Instantiate(preTurnned, Vector3.zero, Quaternion.identity, trfTurnned);
            go.transform.localPosition = pos;
            go.transform.localRotation = rot;

            TurnnedEditor editor = go.GetComponent<TurnnedEditor>();
            editor.levelDesign = this;

            foreach (var stickData in turnData.listStickTurnned)
            {
                GameObject stickObj = Instantiate(preStickMan, Vector3.zero, Quaternion.identity, go.transform);
                stickObj.transform.localPosition = new Vector3(stickData.posX, stickData.posY, stickData.posZ);
                stickObj.transform.localRotation = Quaternion.Euler(stickData.rotX, stickData.rotY, stickData.rotZ);

                StickManEditor stickEditor = stickObj.GetComponent<StickManEditor>();
                stickEditor.levelDesign = this;
                stickEditor.colorType = stickData.colorType;
                stickEditor.stickManType = stickData.stickmanType;
                stickEditor.isTurnned = stickData.isTurnned;
               
                stickEditor.LoadColor(stickData.colorType);

                if (stickEditor.stickManType == StickManType.Frozen && stickEditor.frozen != null)
                    stickEditor.frozen.gameObject.SetActive(true);
            }
        }

    }


}
