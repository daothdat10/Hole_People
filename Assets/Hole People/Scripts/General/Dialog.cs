using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Dialog : MonoBehaviour
{
    public bool onKill = false;
    public Action OnOpenComplete = delegate { };
    public Action OnCloseComplete = delegate { };
    public bool IsOnOpenComplele { get; set; }
    public bool IsOnCloseComplele { get; set; }

    public void Open()
    {
        gameObject.SetActive(true);
        if (IsOnOpenComplele) OnOpenComplete?.Invoke();
    }

    public void Close()
    {
        if (IsOnCloseComplele) OnCloseComplete?.Invoke();
        gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        if (IsOnCloseComplele) OnCloseComplete?.Invoke();
    }

    public void OnlyOneEventClose(Action action)
    {
        IsOnCloseComplele = true;
        OnCloseComplete = null;
        OnCloseComplete += action;
    }

    public void OnlyOneEventOpen(Action action)
    {
        IsOnOpenComplele = true;
        OnOpenComplete = null;
        OnOpenComplete += action;
    }
}
