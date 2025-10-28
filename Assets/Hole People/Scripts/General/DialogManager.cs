using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using Sirenix.OdinInspector;
using UnityEngine.UI;

public class DialogManager : MonoBehaviour
{
    public static DialogManager Instance;
    private void Awake()
    {
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
    [SerializeField] private Transform dialogParent;
    [SerializeField] private Transform parent;
    [SerializeField] private Transform uiParent;
    [SerializeField] private List<Dialog> dialogs;
    private List<Dialog> dialogOnActive = new List<Dialog>();
#if UNITY_EDITOR
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (IsOpenDialog())
            {
                //CloseDialog(dialogOnActive[0]);
            }
            else
            {
                //Preview Scenes Or Quit
                //if (LoadScenes.nameScene() == Contains.SceneWordMap)
                //    LoadScenes.LoadingScene(Contains.SceneMainMenu); 
            }
        }

        if (Input.GetKeyDown(KeyCode.A))
        {
            Dialog dialog = DialogManager.Instance.OpenDialog<PopUp_Claim>(null, null);
            ((PopUp_Claim)dialog).CallStart(BoosterType.Wait);
        }
        if (Input.GetKeyDown(KeyCode.B))
        {
            Dialog dialog = DialogManager.Instance.OpenDialog<PopUp_Claim>(null, null);
            ((PopUp_Claim)dialog).CallStart(BoosterType.Suck);
        }
        if (Input.GetKeyDown(KeyCode.C))
        {
            Dialog dialog = DialogManager.Instance.OpenDialog<PopUp_Claim>(null, null);
            ((PopUp_Claim)dialog).CallStart(BoosterType.UFO);
        }
        if (Input.GetKeyDown(KeyCode.S))
        {
            Dialog dialog = DialogManager.Instance.OpenDialog<PopUp_Win>(null, null);
            ((PopUp_Win)dialog).CallStart(10,FeatureType.Closed,1,1);
        }
    }
#endif
    public bool IsOpenDialog()
    {
        return dialogOnActive != null && dialogOnActive.Count > 0 && dialogOnActive[0].gameObject.activeSelf;
    }

    public Transform GetParent() { return parent; }
    public Transform GetUIParent() { return uiParent; }

    public Dialog GetDialog<T>()
    {
        Dialog dialog = dialogOnActive.Find(x => x is T);

        return dialog;
    }

    public Dialog OpenDialog<T>(Action eventOpen, Action eventClose)
    {
        Dialog dialog = dialogOnActive.Find(x => x is T);
        if (dialog == null)
        {
            Dialog dialogSpawn = dialogs.Find(x => x is T);
            if (dialogSpawn != null)
            {
                Dialog dl = Instantiate(dialogSpawn, dialogParent);
                dialogOnActive.Add(dl);
                OnOpenDialog(dl, eventOpen, eventClose);
                return dl;
            }
        }
        else
        {
            OnOpenDialog(dialog, eventOpen, eventClose);
            return dialog;
        }
        Debug.Log("Does not Exist Dialog Open");
        return null;
    }

    private void OnOpenDialog(Dialog dialog, Action eventOpen, Action eventClose)
    {
        dialog.OnlyOneEventOpen(eventOpen);
        dialog.OnlyOneEventClose(eventClose);
        dialog.Open();
        dialog.transform.SetAsLastSibling();
        dialogOnActive.Remove(dialog);
        dialogOnActive.Insert(0, dialog);
    }

    public void CloseDialog<T>()
    {
        Dialog dialog = dialogOnActive.Find(x => x is T);
        if (dialog == null)
        {
            Debug.Log("Does not Exist Dialog Close");
        }
        else
        {
            if (dialog.onKill)
            {
                dialog.Close();
                dialogOnActive.Remove(dialog);
                Destroy(dialog.gameObject);
            }
            else
            {
                dialog.Close();
                dialogOnActive.Remove(dialog);
                dialogOnActive.Add(dialog);
            }
        }
    }

    private void CloseDialog(Dialog dialog)
    {
        if (dialog == null)
        {
            Debug.Log("Does not Exist Dialog Close");
        }
        else
        {
            if (dialog.onKill)
            {
                dialogOnActive.Remove(dialog);
                Destroy(dialog);
            }
            else
            {
                dialogOnActive.Remove(dialog);
                dialogOnActive.Add(dialog);
            }
        }
    }

    public void CloseAllDialog()
    {
        foreach (Dialog dialog in dialogOnActive)
        {
            if (dialog.gameObject.activeSelf)
            {
                dialog.Close();
            }
        }
    }

    [SerializeField] private Canvas canvas;
    public Canvas GetCanvas() { return canvas; }

    public Camera GetCamera() { return canvas.worldCamera; }
}