#if UNITY_EDITOR
using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor;
using Sirenix.Utilities.Editor;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public class SceneEditor : OdinEditorWindow
{

    [System.Serializable]
    public class ListStringData
    {
        public List<string> ListString = new List<string>();
    }

    private static string m_fileName = "SceneData.txt";

    [MenuItem("MyTools/Scene Editor")]
    private static void OpenWindow()
    {
        var window = GetWindow<SceneEditor>();
        window.titleContent = new GUIContent("Scene Editor");
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        if (m_ListStringData == null)
        {
            try
            {
                string cachedResourceData = ((TextAsset)EditorGUIUtility.Load("Main/Data" + m_fileName)).text;
                m_ListStringData = JsonUtility.FromJson<ListStringData>(cachedResourceData);
            }
            catch
            {
                m_ListStringData = new ListStringData();
                SaveData();
            }
        }
    }

    protected override void OnBeginDrawEditors()
    {
        base.OnBeginDrawEditors();
        for (int i = 0; i < m_ListStringData.ListString.Count; i++)
        {
            string path = m_ListStringData.ListString[i];
            string nameScene = Path.GetFileNameWithoutExtension(path);
            if (SirenixEditorGUI.MenuButton(i, nameScene, true, null))
            {
                OnButtonChangeScene(path);
            }
        }
    }

    private void OnButtonChangeScene(string scenePath)
    {
        EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo();
        EditorSceneManager.OpenScene(scenePath);
    }

    [FoldoutGroup("Editor Data")]
    public ListStringData m_ListStringData = null;

    [FoldoutGroup("Editor Data")]
    [Button(ButtonSizes.Large), GUIColor(0, 1, 0)]
    public void UpdateSceneData()
    {
        SaveData();
    }

    /// <summary>
    /// Save current data to Editor Resources folder
    /// </summary>
    private void SaveData()
    {
        string directory = Application.dataPath + "/Editor Default Resources/SceneData";
        if (!Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        string path = directory + "/" + m_fileName;
        File.WriteAllText(path, JsonUtility.ToJson(m_ListStringData));

        AssetDatabase.Refresh();
    }
}
#endif