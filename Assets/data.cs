using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
public class data
{
    //save and load functions are found in logic script

    public int chibits;
    public int slobs;
    public int premes;
    public int bruhs;

    public List<Sprite> boughtSkins;

    public List<string> unlockedModes;
    //public int[] levels;

    public data(logicScript ls)
    {

        chibits = logicScript.chibits;
        slobs = logicScript.slobs;
        premes = logicScript.premes;
        bruhs = logicScript.bruhs;

        boughtSkins = logicScript.boughtSkins;
        unlockedModes = logicScript.unlockedModes;

    }

}
