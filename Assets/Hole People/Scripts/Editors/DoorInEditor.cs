using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorInEditor : MonoBehaviour
{
    [FoldoutGroup("References")] public LevelDesign levelDesign;
    [FoldoutGroup("References")] public Renderer mat;
    [FoldoutGroup("References")] public List<Material> listColor;
    [FoldoutGroup("References")] public ColorType colorType;
    [FoldoutGroup("References")] public DoorType doorType;
    [FoldoutGroup("References")] public SlotType DoorSlot;

    
    public void LoadColor(ColorType colorType)
    {
        this.colorType = colorType;
        mat.material = listColor[(int)colorType];
        doorType = DoorType.InGrid;
    }

    [Button]
    public void LoadColor()
    {
        mat.material = listColor[(int)colorType];
    }

    [Button]
    public void FixLeft()
    {
        transform.localPosition = Module.ReturnVector3(transform.localPosition.x-0.5f, transform.localPosition.y, transform.localPosition.z);
    }
    [Button]
    public void FixRight()
    {
        transform.localPosition = Module.ReturnVector3(transform.localPosition.x + 0.5f, transform.localPosition.y, transform.localPosition.z);
    }
    [Button]
    public void FixUp()
    {
        transform.localPosition = Module.ReturnVector3(transform.localPosition.x , transform.localPosition.y , transform.localPosition.z + 0.5f);
    }
    [Button]
    public void FixDown()
    {
        transform.localPosition = Module.ReturnVector3(transform.localPosition.x , transform.localPosition.y , transform.localPosition.z - 0.5f);
    }
}
