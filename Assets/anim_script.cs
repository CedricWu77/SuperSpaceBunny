using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class animScript : MonoBehaviour
{

    public Sprite[] sprites;

    public SpriteRenderer sr;

    private float timer = 0;
    private float rate = 0.1f;
    private int index;

    // Start is called before the first frame update
    void Start()
    {
        index = 0;
        sr.sprite = sprites[index];
    }

    // Update is called once per frame
    void Update()
    {
        if(timer < rate)
        {
            timer += Time.deltaTime;
        }
        else
        {
            timer = 0;
            index++;
            if (index >= sprites.Length)
            {
                index = 0;
            }
            
            sr.sprite = sprites[index];
        }
    }
}
