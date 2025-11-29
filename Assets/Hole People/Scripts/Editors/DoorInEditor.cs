using Sirenix.OdinInspector;
using System.Collections.Generic;
using UnityEngine;

public class DoorInEditor : MonoBehaviour
{
    [FoldoutGroup("References")] public LevelDesign levelDesign;
    [FoldoutGroup("References")] public Renderer mat;
    [FoldoutGroup("References")] public Renderer matKey;
    [FoldoutGroup("References")] public List<Material> listColor;
    [FoldoutGroup("References")] public ColorType colorType;
    [FoldoutGroup("References")] public DoorType doorType;
   
    [FoldoutGroup("References")] public SlotType DoorSlot;
    [FoldoutGroup("References")] public Transform trfLock;
    [FoldoutGroup("References")] public Transform trfKey;

    [FoldoutGroup("Door Data")]
    [ShowIf("doorType", DoorType.Key)]
    [InlineProperty]
    [HideLabel]
    public KeyData keyData;

    [FoldoutGroup("Door Data")]
    [ShowIf("doorType", DoorType.Lock)]
    [InlineProperty]
    [HideLabel]
    public LockData lockData;
    public void LoadColor(ColorType colorType)
    {
        this.colorType = colorType;
        mat.material = listColor[(int)colorType];
        matKey.material = listColor[(int)keyData.keyColor];
        OnValidate();
    }

    [Button]
    public void LoadColor()
    {
        mat.material = listColor[(int)colorType];
    }

    [Button] public void FixLeft() => transform.localPosition = Module.ReturnVector3(transform.localPosition.x - 0.5f, transform.localPosition.y, transform.localPosition.z);
    [Button] public void FixRight() => transform.localPosition = Module.ReturnVector3(transform.localPosition.x + 0.5f, transform.localPosition.y, transform.localPosition.z);
    [Button] public void FixUp() => transform.localPosition = Module.ReturnVector3(transform.localPosition.x, transform.localPosition.y, transform.localPosition.z + 0.5f);
    [Button] public void FixDown() => transform.localPosition = Module.ReturnVector3(transform.localPosition.x, transform.localPosition.y, transform.localPosition.z - 0.5f);

    private void OnValidate()
    {
        if(doorType == DoorType.Normal)
        {
            trfKey.gameObject.SetActive(false);
            trfKey.gameObject.SetActive(false);

        }

        if (trfKey != null)
            trfKey.gameObject.SetActive(doorType == DoorType.Key);

        if (trfLock != null)
            trfLock.gameObject.SetActive(doorType == DoorType.Lock);

        if (mat != null && listColor != null && (int)colorType < listColor.Count)
            mat.material = listColor[(int)colorType];

        if (matKey != null && listColor != null && (int)colorType < listColor.Count)
            matKey.material = listColor[(int)keyData.keyColor];
    }
}
