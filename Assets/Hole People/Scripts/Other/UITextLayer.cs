using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UITextLayer : MonoBehaviour
{
    void Start()
    {
        GetComponent<MeshRenderer>().sortingLayerName = "New Layer 4";
        enabled = false;
    }
}
