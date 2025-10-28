using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemDirectionCurves : MonoBehaviour
{

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.black;
        Gizmos.DrawSphere(transform.position, 0.1f);
    }
    public void SetPoint(Vector3 _point,Vector3 _direction)
    {
      
        _direction = _direction.normalized;
        float _distance = Vector3.Distance(_point, transform.position);
        if (_distance < 0.1f) _distance = 0.1f;
        transform.position= _point+ (_distance* _direction);
      
    }
#endif
}
