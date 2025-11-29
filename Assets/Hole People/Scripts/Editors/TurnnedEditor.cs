using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TurnnedEditor : MonoBehaviour
{
    [FoldoutGroup("References")] public LevelDesign levelDesign;
    [FoldoutGroup("References")] public int lengStickMan;


    [Button]
    public void Left()
    {
        transform.localPosition -= Vector3.right*0.5f;
    }
    [Button]
    public void Right()
    {
        transform.localPosition += Vector3.right*0.5f;
    }
    [Button]
    public void Top()
    {
        transform.localPosition += Vector3.forward*0.5f;
    }
    [Button]
    public void Down()
    {
        transform.localPosition += Vector3.forward*0.5f;
    }

    [Button]
    public void Rotation()
    {
        transform.localEulerAngles += new Vector3(0, 90, 0);
    }
    [Button]
    public void SpawnStickMan()
    {
        Vector3[] offsets = new Vector3[]
{
    new Vector3(-0.5f, 0, -0.5f),
    new Vector3(-0.5f, 0,  0.5f),
    new Vector3( 0.5f, 0, -0.5f),
    new Vector3( 0.5f, 0,  0.5f),
};

        for (int i = 0; i < offsets.Length; i++)
        {
            Vector3 spawnPos = offsets[i];
            levelDesign.SpawnStickManForTurnned(spawnPos,transform.localRotation.eulerAngles+Vector3.up*90, ColorType.Blue, this.transform);
        }

    }

}
