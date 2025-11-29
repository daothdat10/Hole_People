using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class FrozenEditor : MonoBehaviour
{
    [FoldoutGroup("References")] public LevelDesign levelDesign;
    [FoldoutGroup("References")] public SlotFrozen slotFrozen;
    [FoldoutGroup("References")] public TextMeshPro txtSlotFrozen;

    [Button]
    public void Left()
    {
        transform.localPosition += Vector3.left * 0.5f;
    }

    [Button]
    public void Right()
    {
        transform.localPosition += Vector3.right * 0.5f;
    }
    [Button]
    public void Up()
    {
        transform.localPosition += Vector3.forward * 0.5f;
    }
    [Button]
    public void Down()
    {
        transform.localPosition -= Vector3.forward * 0.5f;
    }
}
