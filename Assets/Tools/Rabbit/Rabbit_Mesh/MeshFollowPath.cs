using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MeshFollowPath : MonoBehaviour
{
    [SerializeField] CurvesManager curvesManager;
    [SerializeField] MeshManager meshManager;
    CurvesMove[] curvesMoves;
    [Range(0, 1)]
    public float processPoint;
    public float space = 0.05f;
#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        float _processPoint = processPoint;
        for (int i = curvesMoves.Length - 1; i >= 0; i--)
        {

            curvesMoves[i].OnMove(_processPoint);
            _processPoint -= space;
            if (_processPoint < 0)
            {
                _processPoint = 0;
            }

        }
    }
#endif
    private void Start()
    {
        space = curvesManager.OnMoveProcessPath(1);
        GetCurvesMove();
    }
    public void GetCurvesMove()
    {
        Transform[] _bones = meshManager.GetBoneTrans();
        curvesMoves = new CurvesMove[_bones.Length];
        for (int i = 0; i < _bones.Length; i++)
        {
            curvesMoves[i] = _bones[i].gameObject.AddComponent<CurvesMove>();
            curvesMoves[i].Init(curvesManager);
        }
    }
}
