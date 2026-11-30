using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

//public static autoSave;

public class toggleScript : MonoBehaviour
{
    [SerializeField] Toggle toggle;

    // Start is called before the first frame update
    void Start()
    {
        if(logicScript.autoSave)
        {
            toggle.isOn = true;
        }
        else
        {
            toggle.isOn = false;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (toggle.isOn)
        {
            logicScript.autoSave = true;
        }
        else
        {
            logicScript.autoSave = false;
        }
    }
}
