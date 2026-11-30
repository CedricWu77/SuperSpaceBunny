using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class sliderScript : MonoBehaviour
{
    [SerializeField] private Slider slider;

    // Start is called before the first frame update
    void Start()
    {
        slider.value = logicScript.volume;
        //logicScript.volume = slider.value;

        //the lambda creates an anonymous function, basically a function but you don't
        //have to go to a different place and declare it like "public void bruh(){}"
        //the parentheses are just where the parameters go
        //so here, you're declaring a function basically with a parameter of v
        //whenever the slider's value is changes, it calls this anonymous function which
        //sets the volume in logicScript equal to this parameter v

        slider.onValueChanged.AddListener((v) => { logicScript.volume = v; });
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
