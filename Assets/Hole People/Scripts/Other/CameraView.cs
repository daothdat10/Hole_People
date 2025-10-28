using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class CameraView : Singleton<CameraView>
{
    [SerializeField] private float smoothSpeed = 0.125f;
    public Vector3 Offset;

    public Transform Target;
    [SerializeField] public bool IsLookAt;
    [SerializeField] public bool IsFollow;
    private Camera cam;

    private void Update()
    {
        if (Target == null) return;
        if (IsFollow)
        {
            Vector3 desiredPosition = Target.position + Offset;
            Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
            transform.position = smoothedPosition;
        }

        if (IsLookAt)
        {
            transform.LookAt(Target);
        }
    }

    public void SetSizeCamera(float value)
    {
        if (cam == null) cam = GetComponent<Camera>();
        cam.DOOrthoSize(value, 0.5f);
    }
}
