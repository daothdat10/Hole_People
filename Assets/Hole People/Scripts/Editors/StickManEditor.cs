using Sirenix.OdinInspector;
using UnityEngine;
using System.Collections.Generic;

public class StickManEditor : MonoBehaviour
{
    [FoldoutGroup("References")] public LevelDesign levelDesign;
    [FoldoutGroup("References")] public Renderer mat;
    [FoldoutGroup("References")] public List<Material> listColor;
    [FoldoutGroup("References")] public ColorType colorType;
    [FoldoutGroup("References")] public StickManType stickManType;
    [FoldoutGroup("References")] public Transform frozen;
    private StickManData data;

    [ShowIf("@this.stickManType == StickManType.Frozen")]
    [FoldoutGroup("References")] public SlotFrozen slotFrozen;
    [FoldoutGroup("References")]
    public bool isTurnned; // field thật, không phụ thuộc data

    public bool GetTurnned()
    {
        return isTurnned;
    }

    public void LoadColor(ColorType colorType)
    {
        this.colorType = colorType;
        mat.material = listColor[(int)colorType];
        OnValidate();
    }

    [Button]
    public void LoadColor()
    {
        mat.material = listColor[(int)colorType];
    }

    [Button]
    public void SpawnFrozen()
    {
        levelDesign.SpawnFrozen(transform.localPosition, slotFrozen);
    }

    private void OnValidate()
    {
        if (frozen != null)
            frozen.gameObject.SetActive(stickManType == StickManType.Frozen);

        if (mat != null && listColor != null && (int)colorType < listColor.Count)
            mat.material = listColor[(int)colorType];
    }
}
