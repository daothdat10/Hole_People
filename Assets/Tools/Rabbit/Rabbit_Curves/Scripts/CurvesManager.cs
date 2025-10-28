using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CurvesManager : MonoBehaviour
{
    public List<ItemCurves> itemCurves = new List<ItemCurves>();
    public float stepLength = 0.1f;
    public float length;


#if UNITY_EDITOR
    [SerializeField] bool isDrawGizmos;
    private void OnDrawGizmos()
    {
        if (isDrawGizmos)
        {
            Gizmos.color = Color.green;

            EditerCreateItem();
            RenderPath();
        }
     

    }
    private void EditerCreateItem()
    {
        for (int i = 0; i < itemCurves.Count; i++)
        {
            if (itemCurves[i] == null)
            {
                ItemCurves _itemCurves = new GameObject().AddComponent<ItemCurves>();
                _itemCurves.transform.SetParent(transform);
                _itemCurves.name = "itemCurves_" + i;
                itemCurves[i] = _itemCurves;
            }
        }
    }
#endif
    private void Start()
    {
        RenderPath();
    }
    private void RenderPath()
    {
        length = 0;
        List<Vector3> _points = new List<Vector3>();
        for (int i = 0; i < itemCurves.Count; i++)
        {
            Vector3[] _point1s = itemCurves[i].Points(i == 0 ? 0 : (i == itemCurves.Count - 1 ? 2 : 1));
            _points.AddRange(_point1s);
        }
        for (int i = 0; i < _points.Count - 3; i += 3)
        {
            RenderPathStep(_points[i], _points[i + 1], _points[i + 2], _points[i + 3]);
        }
    }
    private void RenderPathStep(Vector3 _point_0, Vector3 _point_1, Vector3 _point_2, Vector3 _point_3)
    {
        Vector3 _point_4 = _point_0;
        for (float i = stepLength; i <= (1 + (stepLength / 10)); i += stepLength)
        {
            Vector3 _point_5 = RenderPath3(_point_0, _point_1, _point_2, i);
            Vector3 _point_6 = RenderPath3(_point_1, _point_2, _point_3, i);
            Vector3 _point_7 = RenderPath4(_point_5, _point_6, i);
#if UNITY_EDITOR
            Gizmos.DrawLine(_point_4, _point_7);
#endif
            length += Vector3.Distance(_point_4, _point_7);
            _point_4 = _point_7;
        }
    }
    public void OnMove(CurvesMove _curvesMove, float _processPoint)
    {
      
        _curvesMove.lengthMove = 0;
        List<Vector3> _points = new List<Vector3>();
        for (int i = 0; i < itemCurves.Count; i++)
        {
            Vector3[] _point1s = itemCurves[i].Points(i == 0 ? 0 : (i == itemCurves.Count - 1 ? 2 : 1));
            _points.AddRange(_point1s);
        }
    
        float _length = length * _processPoint;
        for (int i = 0; i < _points.Count - 3; i += 3)
        {

            Point(_points[i], _points[i + 1], _points[i + 2], _points[i + 3], _curvesMove, _processPoint);
            if (_curvesMove.lengthMove >= _length)
            {
                break;
            }
        }
    }
    private void Point(Vector3 _point_0, Vector3 _point_1, Vector3 _point_2, Vector3 _point_3, CurvesMove _curvesMove, float _processPoint)
    {
        Vector3 _point_4 = _point_0;
        for (float i = stepLength; i <= (1 + (stepLength / 10)); i += stepLength)
        {
            Vector3 _point_5 = RenderPath3(_point_0, _point_1, _point_2, i);
            Vector3 _point_6 = RenderPath3(_point_1, _point_2, _point_3, i);
            Vector3 _point_7 = RenderPath4(_point_5, _point_6, i);
            if ((_curvesMove.lengthMove + Vector3.Distance(_point_4, _point_7)) >= (length * _processPoint))
            {
                for (float j = 0; j <= 1; j += (1 / 100f))
                {
                    if (_curvesMove.lengthMove + Vector3.Distance(_point_4, Vector3.Lerp(_point_4, _point_7, j)) >= (length * _processPoint))
                    {
                        _curvesMove.transform.position = Vector3.Lerp(_point_4, _point_7, j);
                        _curvesMove.transform.up = (_point_7 - _point_4).normalized;
                        _curvesMove.lengthMove += Vector3.Distance(_point_4, Vector3.Lerp(_point_4, _point_7, j));
                        return;
                    }

                }
            }
            else
            {
                _curvesMove.lengthMove += Vector3.Distance(_point_4, _point_7);
            }

            _point_4 = _point_7;
        }
    }
    public float OnMoveProcessPath( float _length)
    {
        List<Vector3> _points = new List<Vector3>();
        for (int i = 0; i < itemCurves.Count; i++)
        {
            Vector3[] _point1s = itemCurves[i].Points(i == 0 ? 0 : (i == itemCurves.Count - 1 ? 2 : 1));
            _points.AddRange(_point1s);
        }

       
        float _processPath = 0;
        float _lengthMove = 0;
        for (int i = 0; i < _points.Count - 3; i += 3)
        {

            _processPath= ProcessPath(_points[i], _points[i + 1], _points[i + 2], _points[i + 3], _length, ref _lengthMove);
            if (_lengthMove >= _length)
            {
                return _processPath;
            }
        }
        return _processPath;
    }
    private float ProcessPath(Vector3 _point_0, Vector3 _point_1, Vector3 _point_2, Vector3 _point_3, float _process, ref float _lengthMove)
    {
        float _processPath = 0;
    
        Vector3 _point_4 = _point_0;
        for (float i = stepLength; i <= (1 + (stepLength / 10)); i += stepLength)
        {
            Vector3 _point_5 = RenderPath3(_point_0, _point_1, _point_2, i);
            Vector3 _point_6 = RenderPath3(_point_1, _point_2, _point_3, i);
            Vector3 _point_7 = RenderPath4(_point_5, _point_6, i);
            if ((_lengthMove + Vector3.Distance(_point_4, _point_7)) >= _process)
            {
                for (float j = 0; j <= 1; j += (1 / 100f))
                {
                    if (_lengthMove + Vector3.Distance(_point_4, Vector3.Lerp(_point_4, _point_7, j)) >= _process)
                    {

                        _lengthMove += Vector3.Distance(_point_4, Vector3.Lerp(_point_4, _point_7, j));
                        _processPath = _lengthMove / length;
                        return _processPath;
                    }

                }
            }
            else
            {
                _lengthMove += Vector3.Distance(_point_4, _point_7);
            }

            _point_4 = _point_7;
        }
        return _processPath;
    }
    private Vector3 RenderPath3(Vector3 _point_0, Vector3 _point_1, Vector3 _point_2, float t)
    {
        Vector3 _point_3 = Vector3.Lerp(_point_0, _point_1, t);
        Vector3 _point_4 = Vector3.Lerp(_point_1, _point_2, t);
        return Vector3.Lerp(_point_3, _point_4, t);

    }
    private Vector3 RenderPath4(Vector3 _point_0, Vector3 _point_1, float t)
    {
        return Vector3.Lerp(_point_0, _point_1, t);

    }
}
