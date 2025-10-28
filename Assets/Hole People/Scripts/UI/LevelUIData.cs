using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="LevelUIData",menuName ="LevelUIData/Data",order =1)]
public class LevelUIData : ScriptableObject
{
    public List<LevelUI> Data;

}

[System.Serializable]
public class LevelUI
{
    public int Level;
    public bool Normal;
    public bool Hard;
    public bool VeryHard;
}
    
