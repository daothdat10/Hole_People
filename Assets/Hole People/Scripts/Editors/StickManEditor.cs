using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StickManEditor : MonoBehaviour
{
    [FoldoutGroup("References")] public LevelDesign levelDesign;
    [FoldoutGroup("References")] public Renderer mat;
    [FoldoutGroup("References")] public List<Material> listColor;
    [FoldoutGroup("References")] public ColorType colorType;


    public void LoadColor(ColorType colorType)
    {
        this.colorType = colorType;
        mat.material = listColor[(int)colorType];
    }

    [Button]
    public void LoadColor()
    {
        mat.material = listColor[(int)colorType];
    }
}
