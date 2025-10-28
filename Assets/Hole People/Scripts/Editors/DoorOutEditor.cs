using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorOutEditor : MonoBehaviour
{
    [FoldoutGroup("References")] public LevelDesign levelDesign;
    [FoldoutGroup("References")] public Renderer mat;
    [FoldoutGroup("References")] public List<Material> listColor;
    [FoldoutGroup("References")] public ColorType colorType;
    [FoldoutGroup("References")] public DoorType doorType;
    [FoldoutGroup("References")] public SlotType slotType;

    [Button]
    public void LoadColor()
    {
        mat.material = listColor[(int)colorType];
    }
    public void LoadColor(ColorType colorType)
    {
        mat.material = listColor[(int)colorType];
        this.colorType = colorType;
        doorType = DoorType.OutGrid;
    }

}
