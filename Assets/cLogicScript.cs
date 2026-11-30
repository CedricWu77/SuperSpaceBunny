using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class cLogicScript : MonoBehaviour
{
    public TMP_Text sText;
    public TMP_Text bText;
    public TMP_Text cText;

    public string type = "normal";

    //public static int bruhs;

    // Start is called before the first frame update
    void Start()
    {
        //logicScript.chibits = 99999999;
        //logicScript.slobs = 99999999;
        //logicScript.premes = 999999999;
    }

    // Update is called once per frame
    void Update()
    {
        sText.text = "Slobs: " + logicScript.slobs.ToString();
        bText.text = "Bruhs: " + logicScript.bruhs.ToString();
        cText.text = "Chibits: " + logicScript.chibits.ToString();
    }
}