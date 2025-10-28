using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FPSDisplay : MonoBehaviour
{
    private float deltaTime = 0.0f;
    [SerializeField] private bool IsDeveloper;
    private void Start()
    {
        Application.targetFrameRate = 60;
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
        //return;
        //int resolutionRate = Screen.currentResolution.refreshRate;
        //if (resolutionRate > 30)
        //{
        //    QualitySettings.vSyncCount = 0;
        //    Application.targetFrameRate = resolutionRate;
        //}
        //else
        //{
        //    QualitySettings.vSyncCount = 0;
        //    Application.targetFrameRate = 30;
        //}
    }

    void Update()
    {
        if (!IsDeveloper) return;
        deltaTime += (Time.unscaledDeltaTime - deltaTime) * 0.1f;
    }

    void OnGUI()
    {
        if (!IsDeveloper) return;
        int w = Screen.width, h = Screen.height;

        GUIStyle style = new GUIStyle();

        Rect rect = new Rect(0, 0, w, h * 2 / 100);
        style.alignment = TextAnchor.UpperLeft;
        style.fontSize = h * 2 / 100;
        style.normal.textColor = Color.blue;
        float msec = deltaTime * 1000.0f;
        float fps = 1.0f / deltaTime;
        string text = string.Format("{0:0.0} ms ({1:0.} fps)", msec, fps);
        GUI.Label(rect, text, style);
    }

}
