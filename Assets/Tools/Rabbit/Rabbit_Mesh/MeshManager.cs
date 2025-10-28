using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MeshManager : MonoBehaviour
{
    public const int resolution = 13;
    public const float radiusCircle = 1;
    public const int lengthBone = 50;
    GameObject MeshMain;
    Mesh mesh;
    SkinnedMeshRenderer skinned;
    List<int> triangles = new List<int>();
    Bone[] bones;
    private void Start()
    {
        CreateMesh();
    }
    private void CreateMesh()
    {
        MeshMain = new GameObject();

#if UNITY_EDITOR
        MeshMain.name = "Mesh_Render";
#endif
        mesh = MeshMain.AddComponent<MeshFilter>().mesh;
        skinned = MeshMain.AddComponent<SkinnedMeshRenderer>();
        bones = new Bone[lengthBone];
        for (int i = 0; i < lengthBone; i++)
        {
            Bone _bone = new GameObject().AddComponent<Bone>();
            bones[i] = _bone;
#if UNITY_EDITOR
            _bone.name = "bone_" + i;
#endif
            _bone.transform.SetParent(MeshMain.transform);
            _bone.transform.position = Vector3.zero + Vector3.up * i;
            _bone.Init(i);
            if (i < lengthBone - 1)
            {
                GetTriangles(i);
            }

        }
        GetMesh();
    }
    private void GetTriangles(int _index)
    {
        int indexCircle = (_index * resolution);
        for (int i = 0; i < resolution - 1; i++)
        {
            triangles.Add(indexCircle + i + 1);
            triangles.Add(i + resolution + indexCircle);
            triangles.Add(i + 1 + resolution + indexCircle);


            triangles.Add(i + 1 + indexCircle);
            triangles.Add(i + indexCircle);
            triangles.Add(i + resolution + indexCircle);

        }

        triangles.Add(indexCircle);
        triangles.Add(resolution * 2 - 1 + indexCircle);
        triangles.Add(resolution + indexCircle);


        triangles.Add(indexCircle);
        triangles.Add(resolution - 1 + indexCircle);
        triangles.Add(resolution * 2 - 1 + indexCircle);

    }
    private void GetMesh()
    {

        mesh.vertices = GetVertices();
        mesh.normals = GetNormals();
        mesh.triangles = triangles.ToArray();

        mesh.uv = GetUvs();

        skinned.sharedMesh = mesh;

        mesh.boneWeights = CreateBoneWeights();
        mesh.bindposes = CreateBindPoses();
        skinned.bones = GetBone();
        skinned.rootBone = MeshMain.transform;
    }
    Vector3[] GetVertices()
    {
        Vector3[] _vertices = new Vector3[bones.Length * resolution];
        for (int i = 0; i < bones.Length; i++)
        {
            Vector3[] _vertices_bone = bones[i].GetVerices();
            for (int j = 0; j < _vertices_bone.Length; j++)
            {
                _vertices[(i * resolution) + j] = _vertices_bone[j];
            }
        }
        return _vertices;
    }
    Vector2[] GetUvs()
    {
        List<Vector2> _uvs = new List<Vector2>();
        for (int i = 0; i < bones.Length; i++)
        {
            _uvs.AddRange(bones[i].GetUvs());
        }
        return _uvs.ToArray();
    }
    Vector3[] GetNormals()
    {
        Vector3[] _normals = new Vector3[bones.Length * resolution];
        for (int i = 0; i < bones.Length; i++)
        {
            Vector3[] _normals_bone = bones[i].GetNormals();
            for (int j = 0; j < _normals_bone.Length; j++)
            {
                _normals[(i * resolution) + j] = _normals_bone[j];
            }
        }
        return _normals;
    }
    Transform[] GetBone()
    {
        Transform[] _bones = new Transform[bones.Length];
        for (int i = 0; i < _bones.Length; i++)
        {
            _bones[i] = bones[i].transform;
        }
        return _bones;
    }
    BoneWeight[] CreateBoneWeights()
    {
        BoneWeight[] boneWeights = new BoneWeight[bones.Length * resolution];
      
        for (int i = 0; i < bones.Length; i++)
        {
            Vector3[] _vertices_bone = bones[i].GetVerices();
            for (int j = 0; j < _vertices_bone.Length; j++)
            {
                boneWeights[(i * resolution) + j].boneIndex0 = i;
                boneWeights[(i * resolution) + j].weight0 = 1;
            }
        }
      
        return boneWeights;

    }
    Matrix4x4[] CreateBindPoses()
    {
        Matrix4x4[] bindPoses = new Matrix4x4[bones.Length];
        for (int i = 0; i < bindPoses.Length; i++)
        {
            bindPoses[i] = bones[i].transform.worldToLocalMatrix * transform.localToWorldMatrix;
        }
        return bindPoses;
    }
    public Transform[] GetBoneTrans()
    {
        Transform[] _bones = new Transform[bones.Length];
        for (int i = 0; i < _bones.Length; i++)
        {
            _bones[i] = bones[i].transform;
        }
        return _bones;
    }
}
