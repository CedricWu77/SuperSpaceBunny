using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class bLogicScript : MonoBehaviour
{
    public TMP_Text cText;
    public TMP_Text sText;
    public TMP_Text pText;
    public TMP_Text bText;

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
        cText.text = "Chibits: " + logicScript.chibits.ToString();
        sText.text = "Slobs: " + logicScript.slobs.ToString();
        pText.text = "Premes: " + logicScript.premes.ToString();
        bText.text = "Bruhs: " + logicScript.bruhs.ToString();
    }
}