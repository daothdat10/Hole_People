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
    public DoorType doorType;
    public SlotType slotType;
}

[System.Serializable]
public class DoorInGridData
{
    public float posX, posY, posZ;
    public ColorType colorType;
    public DoorType doorType;
    public SlotType slotType;
}

[System.Serializable]
public class StickManData
{
    public float posX,posY,posZ;
    public ColorType colorType;
}
[System.Serializable]
public class WallData {
    public float posX,posY,posZ;
}
[System.Serializable]
public enum CellType { 
    Cell,
    Door,
    Wall,
    StickMan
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
    InGrid,
    OutGrid
}

public enum SlotType
{
    Slot16,
    Slot32
}