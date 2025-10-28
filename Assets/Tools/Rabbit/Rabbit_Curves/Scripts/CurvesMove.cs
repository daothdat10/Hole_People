using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CurvesMove : MonoBehaviour
{
    public CurvesManager curvesManager;
    [Range(0, 1)]
    public float processPoint;
    [HideInInspector]
    public float lengthMove;
#if UNITY_EDITOR
    [SerializeField] bool isDrawGizmos;
    private void OnDrawGizmos()
    {
        if (isDrawGizmos)
        {
            curvesManager.OnMove(this, processPoint);
        }
      
    }
#endif
    public void Init(CurvesManager _curvesManager)
    {
        curvesManager = _curvesManager;
    }
    public void OnMove(float _processPoint)
    {
        curvesManager.OnMove(this, _processPoint);
    }
}
