using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaitEditor : MonoBehaviour
{
    [FoldoutGroup("References")] public LevelDesign levelDesign;
    [FoldoutGroup("References")] public SlotType slotType;

    [Button]
    public void SpawnDoorOut()
    {
        float _y=transform.localPosition.z+4.5f;
        levelDesign.SpawnDoorOut(_y);
    }

}
