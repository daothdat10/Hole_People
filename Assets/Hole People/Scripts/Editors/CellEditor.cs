using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CellEditor : MonoBehaviour
{
    [FoldoutGroup("References")] public LevelDesign levelDesign;
    [FoldoutGroup("References")] public CellType cellType;
    [FoldoutGroup("References")] public ColorType colorType;

    [Button]
    public void SpawnStickMan()
    {
        levelDesign.SpawnStickMan(transform.localPosition, colorType);
    }
    [Button]
    public void SpawnTurnned()
    {
        levelDesign.SpawnTurnned(transform.localPosition-Vector3.right*0.5f-Vector3.forward*0.5f);
    }

    [Button]
    public void SpawnDoorIn()
    {
        levelDesign.SpawnDoorIn(transform.localPosition, colorType);
    }

    [Button]
    public void SpawnWall()
    {
        levelDesign.SpawnWall(transform.localPosition);
    }

    [Button]
    public void SpawnWait()
    {
        float _y = transform.localPosition.z+4.5f;
        levelDesign.SpawnWait(_y);
    }
    public void LoadCellType(CellType cellType)
    {
        this.cellType = cellType;
    }
}
