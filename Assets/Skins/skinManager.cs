using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class skinManager : MonoBehaviour
{
    public static skinManager instance;
    public Sprite[] skins;
    //this script is used by the skin manager found in the begin scene


    private void Awake()
    {
        instance = this;
    }

    void Start()
    {
        Debug.Log("tophat, crystal, dream, diamond");
    }

    void Update()
    {
        
    }
}
