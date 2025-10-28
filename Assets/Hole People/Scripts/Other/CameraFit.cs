using Sirenix.OdinInspector;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[ExecuteAlways]
public class CameraFit : MonoBehaviour
{
    private Camera cam;



    private void Awake()
    {
        if (cam == null) cam = GetComponent<Camera>();
    }

    private void Start()
    {
        if (Application.isPlaying)
        {
            SetUpCamera();
        }
    }

    private void SetUpCamera()
    {
        if (cam == null) cam = GetComponent<Camera>();

        // Giữ tỉ lệ camera phù hợp với các màn hình khác nhau
        if ((float)Screen.width / (float)Screen.height <= 1080f / 1920f)
        {
            cam.orthographicSize = Screen.height / 200f * (1080f / Screen.width);
        }
        else
        {
            cam.orthographicSize = 9.6f;
        }
    }


    public void CamFit(float width,float height)
    {
        if (cam == null) return;

        // Tính tỉ lệ màn hình hiện tại
        float aspect = cam.aspect;
        float desiredAspect = width / height;

        if (aspect >= desiredAspect)
        {
            // Màn hình rộng hơn — giữ chiều cao
            cam.orthographicSize = height / 2f;
        }
        else
        {
            // Màn hình hẹp hơn — giữ chiều rộng
            cam.orthographicSize = width / (2f * aspect);
        }
    }

    public void CameraFits(List<Transform> targets, float padding = 1.2f)
    {
        if (targets == null || targets.Count == 0) return;
        if (cam == null) cam = GetComponent<Camera>();

        // --- Tính bounds bao quanh tất cả object ---
        Bounds bounds = new Bounds(targets[0].position, Vector3.zero);
        foreach (var t in targets)
        {
            bounds.Encapsulate(t.position);
        }

        // --- Tính toán kích thước cần thiết ---
        float aspect = cam.aspect;
        float halfHeight = bounds.extents.y;
        float halfWidth = bounds.extents.x / aspect;

        float neededSize = Mathf.Max(halfHeight, halfWidth) * padding;

        // --- Giới hạn min/max ---
        cam.orthographicSize = Mathf.Max(neededSize, 13f);
    }


}
