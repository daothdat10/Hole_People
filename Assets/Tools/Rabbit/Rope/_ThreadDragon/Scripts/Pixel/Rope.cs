using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using Sirenix.OdinInspector;
#endif

public class Rope : MonoBehaviour
{
    [SerializeField] AnimationCurve animationCurve;
    [SerializeField] LineRenderer line;
    [SerializeField] int length = 10;
    public Transform trfStart;
    public Transform trfEnd;
    float[] pingpongs;
    bool[] isPingpongs;
    bool isStart;

    public void CallStart(Color Color)
    {
        line.material.SetColor("_Color", Color);
    }

    private void OnDisable()
    {
        for (int i = 0;i<line.positionCount;i++) line.SetPosition(i, Vector3.right * 15.5f);
    }

    private void Update()
    {
        SetPoint(trfStart.position, trfEnd.position);
    }

    public void SetPoint(Vector3 _point_0, Vector3 _point_1)
    {
      
        if (!isStart)
        {
            isStart = true;
            pingpongs = new float[length - 2];
            isPingpongs = new bool[length - 2];
            line.positionCount = length;
            for (int i = 0; i < pingpongs.Length; i++)
            {
                pingpongs[i] = 1;
            }
        }
        Vector3 _direction = (_point_1 - _point_0).normalized;
        float _speed = 15;
        line.SetPosition(0,_point_0);
        for (int i = 0; i < pingpongs.Length; i++)
        {

            if (isPingpongs[i])
            {
                pingpongs[i] -= Time.deltaTime* _speed;
                if (pingpongs[i] <= -1 )
                {
                    isPingpongs[i] = false;
                }
            }
            else
            {
                pingpongs[i] += Time.deltaTime * _speed;
                if ( pingpongs[i] >= 1)
                {
                    isPingpongs[i] = true;
                }
            }
          
            float _process = (i + 1) * (1f / length);
            line.SetPosition(i+1, Vector3.Lerp(_point_0,_point_1, _process) + GetPerpendicularVectorX(_direction) * pingpongs[0]* 15* animationCurve.Evaluate(_process));
          
        }
      
        line.SetPosition(length-1, _point_1);
    }
    Vector3 GetPerpendicularVector(Vector3 v)
    {

        return Vector3.Cross(v, Vector3.up).normalized;
    }
    Vector3 GetPerpendicularVectorX(Vector3 v)
    {

        return Vector3.Cross(v, Vector3.forward).normalized;
    }
}
