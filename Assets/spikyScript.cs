using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class spikyScript : MonoBehaviour
{
    //buffer
    public float bTimer = 0;
    public float bRate = 1;

    // Start is called before the first frame update
    void Start()
    {
        float scale = Random.Range(0.8f, 2);
        transform.position = new Vector3(Random.Range(-10, 10), Random.Range(-6, 6), 20);
        transform.localScale = new Vector2(scale, scale);
    }

    // Update is called once per frame
    void Update()
    { 
        if (bTimer < bRate)
        {
            bTimer += Time.deltaTime;
        }
        else
        {
            bTimer = bRate;
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (bTimer == bRate)
        {
            chungScript.dead = true;
        }
    }
}
