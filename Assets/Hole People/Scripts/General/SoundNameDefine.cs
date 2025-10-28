using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class SoundNameDefine
{
    #region Common
    public const string LEVEL_LOSE = "event:/common/Lose";
    public const string LEVEL_WIN = "event:/common/Win";
    public const string FLESH_N_PAPER_IMPACT = "event:/common/Flesh&Paper_Impact";
    public const string METAL_IMPACT = "event:/common/Metal Impact";
    public const string PUORING_WATER = "event:/common/Pouring Water";
    public const string PUT_POP = "event:/common/Put Pop "; // random put_pop 1 - 3
    public const string SCRUB = "event:/common/Scrub";
    public const string SPARY_LIQUID_BOTTLE = "event:/common/SprayLiquid_Bottle";
    public const string SPARY_LIQUID_SHOWER = "event:/common/SprayLiquid_Shower";
    public const string SPARY_LIQUID_TAP = "event:/common/SprayLiquid_Tap"; // random tab 1 - 2
    public const string SWITCH_OFF = "event:/common/Switch Off";
    public const string SWITCH_ON = "event:/common/Switch On";
    public const string THROW_ITEMS = "event:/common/Throw Items";
    public const string WOOD_N_PLASTIC_IMPACT = "event:/common/Wood&Plastic_Impact";
    #endregion

    #region Random Sounds
    public static string GetSoundName(string soundName, int min, int max)
    {
        int randomSound = UnityEngine.Random.Range(min, max + 1);
        string soundPath = soundName + randomSound;
        return soundPath;
    }
    #endregion
}
