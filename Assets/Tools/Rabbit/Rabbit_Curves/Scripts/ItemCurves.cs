using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemCurves : MonoBehaviour
{
    public ItemDirectionCurves[] itemDirectionCurves = new ItemDirectionCurves[2];
#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        EditerCreateItem();
    }
    private void EditerCreateItem()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(transform.position, 0.2f);
        for (int i = 0; i < itemDirectionCurves.Length; i++)
        {
            if (itemDirectionCurves[i] == null)
            {
                ItemDirectionCurves _itemDirectionCurves = new GameObject().AddComponent<ItemDirectionCurves>();
                _itemDirectionCurves.transform.SetParent(transform);
                _itemDirectionCurves.name = "itemDirectionCurves_" + i;
                itemDirectionCurves[i] = _itemDirectionCurves;
            }
        }
     
        itemDirectionCurves[0].SetPoint(transform.position, (itemDirectionCurves[0].transform.position - transform.position));
        itemDirectionCurves[1].SetPoint(transform.position,  -(itemDirectionCurves[0].transform.position - transform.position));

    }
#endif
    public Vector3[] Points(int _index)
    {
        int _length = _index == 0 ? 2 : (_index==2?2:3);
        Vector3[] _points = new Vector3[_length];
        if (_index == 0)
        {
            _points[0] = transform.position;
            _points[1] = itemDirectionCurves[1].transform.position;
        }
        else if (_index == 2)
        {
            _points[0] = itemDirectionCurves[0].transform.position;
            _points[1] = transform.position;
        }
        else
        {
            _points[0] = itemDirectionCurves[0].transform.position;
            _points[1] = transform.position;
            _points[2] = itemDirectionCurves[1].transform.position;
        }
        return _points;
    }
}
