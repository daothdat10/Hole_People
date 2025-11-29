using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="LevelModel",menuName ="Data/LevelModel",order =1)]
public class LevelModel : ScriptableObject
{
    public int ID;
    public GridData gridData;
}
[System.Serializable]
public class GridData
{
    public int width,height;
    public int widthDoorOut, heightDoorOut;
    public List<CellData> listCell;
    public List<DoorOutGridData> listDoorOut;
    public List<DoorInGridData> listDoorIn;
    public List<StickManData> listStickMan;
    public List<WallData> listWall;
    public List<WaitData> listWait;
    public List<TurnnedData> listTurnned;
    public List<FrozenData> listFrozen;
}

[System.Serializable]
public class CellData
{
    public int i, j;
    public CellType cellType;
}
[System.Serializable]
public class WaitData
{
    public float posX, posY, posZ;
    public SlotType slotType;
}

[System.Serializable]
public class DoorOutGridData
{
    public int i, j;
    
    public float posX, posY, posZ;
    public ColorType colorType; 
   
    public SlotType slotType;
}

[System.Serializable]
public class DoorInGridData
{
    public float posX, posY, posZ;
    public ColorType colorType;
    public DoorType doorType;
    public SlotType slotType;

    // Thêm attribute để chỉ serialize khi doorType = Key
    [ShowIf("doorType", DoorType.Key)]
    public KeyData key;

    // Chỉ serialize khi doorType = Lock
    [ShowIf("doorType", DoorType.Lock)]
    public LockData lockKey;

    // Hàm kiểm tra trước khi serialize (nếu dùng Json)
    public bool ShouldSerializekey()
    {
        return doorType == DoorType.Key;
    }

    public bool ShouldSerializelockKey()
    {
        return doorType == DoorType.Lock;
    }
}

[System.Serializable]
public class StickManData
{
    public float posX, posY, posZ;
    public float rotX, rotY, rotZ;
    public ColorType colorType;
    public StickManType stickmanType;
    public bool isTurnned;
    public SlotFrozen slotFrozen;

}

[System.Serializable]
public class FrozenData
{
    public float posX,posY,posZ;
    public SlotFrozen slotFrozen;
}


[System.Serializable]
public class WallData {
    public float posX,posY,posZ;
}

[System.Serializable]
public class TurnnedData { 
    public float posX,posY,posZ;
    public float rotX,rotY,rotZ;
    public List<StickManData> listStickTurnned = new List<StickManData>();
}


[System.Serializable]
public enum CellType { 
    Cell,
    Door,
    Turnned,
    Wall,
    StickMan
}
[System.Serializable]
public class KeyData
{

    public ColorType keyColor;

    public int keyID;

}

[System.Serializable]
public class LockData
{

    public int ID;

}

public enum ColorType
{
    Blue,
    Brown,
    Cyan,
    Green,
    Orange,
    Pink,
    Red,
    Violet,
    Yellow
}

public enum FeatureType
{
    Hidden,
    Tunned,
    Frozen,
    Locked,
    Barrier,
    Closed
}

public enum DoorType
{
    Normal,
    Key,
    Lock
}


public enum SlotType
{
    Slot16,
    Slot32
}

public enum SlotFrozen{
    Slot30,
    Slot60,
    Slot90,
}

public enum StickManType
{
    Normal,
    Hidden,
    Frozen
}