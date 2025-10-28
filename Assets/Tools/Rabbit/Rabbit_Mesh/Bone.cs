using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bone : MonoBehaviour
{
    Vector3[] vertices;
    Vector3[] normals;
    List<Vector2> uvs;
    public void Init(int _index)
    {
        vertices = new Vector3[MeshManager.resolution];
        normals = new Vector3[MeshManager.resolution];
        uvs = new List<Vector2>();
        float angleBetweenPoints = 360f / (MeshManager.resolution - 1);
        for (int i = 0; i < MeshManager.resolution; i++)
        {
            Vector3 vertex = Vector3.zero;
            float angle = angleBetweenPoints * i;
            float _local_x = MeshManager.radiusCircle * Mathf.Cos(angle * Mathf.Deg2Rad);
            float _local_z = MeshManager.radiusCircle * Mathf.Sin(angle * Mathf.Deg2Rad);
            vertex.x += _local_x;
            vertex.z += _local_z;
            vertices[i] = vertex + transform.position ;
            normals[i] = new Vector3(_local_x, 0, _local_z);

            float v = i / (float)(MeshManager.resolution);
            uvs.Add(new Vector2(_index * (1.0f / MeshManager.lengthBone), v));
        }
    }
    public Vector3[] GetVerices()
    {
        return vertices;
    }
    public Vector3[] GetNormals()
    {
        return normals;
    }
    public Vector2[] GetUvs()
    {
        return uvs.ToArray();
    }
  
}
