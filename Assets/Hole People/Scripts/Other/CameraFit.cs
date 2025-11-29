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


    public void Init(float _width, float _height)
    {
       
        _width += 1;
        if (_width < 6.4f)
        {
            _width = 6.4f;
        }
        float aspect = (float)Screen.width / (Screen.height);
        _width = _width / (2f * aspect);
        _width += 0.3f;
        if (_width < _height)
        {
            _height = (_height / 2) + 3.75f;
            if (_height < _width)
            {
                cam.orthographicSize = _width;
            }
            else
            {
                cam.orthographicSize = _height+3f;
            }

        }
        else
        {

            cam.orthographicSize = _width;
        }

    }


    

}
