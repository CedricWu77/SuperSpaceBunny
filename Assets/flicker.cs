using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class flicker : MonoBehaviour
{

    private float timer = 0;
    private float rate;

    private float fTimer = 0;
    private float fRate = 0.1f;

    private float startZ;

    private Vector3 startPos;

    void Start()
    {
        rate = Random.Range(0.1f, 6);

        startPos = transform.position;
    }

    void Update()
    {
        if (timer < rate)
        {
            timer += Time.deltaTime;
        }
        else
        {
            transform.position += new Vector3(0, 0, 100);
            if (fTimer < fRate)
            {
                fTimer += Time.deltaTime;
            }
            else
            {
                transform.position = startPos;

                fTimer = 0;

                rate = Random.Range(0.1f, 6);
                timer = 0;
            }
        }
    }
}
