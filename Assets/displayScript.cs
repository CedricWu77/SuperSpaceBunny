using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class displayScript : MonoBehaviour
{
    public SpriteRenderer spriteR;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        spriteR.sprite = chungScript.currentSkin;
    }
}
