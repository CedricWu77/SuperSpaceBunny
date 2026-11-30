using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class stockScript : MonoBehaviour
{
    private LineRenderer lr;
    //private List<Vector3> ps;
    private Vector3[] points = new Vector3[11];

    private float timer = 0;
    private float rate = 0.5f;
    
    void Awake()
    {
        lr = gameObject.GetComponent<LineRenderer>();

        for(int i = 0; i < points.Length; i++)
        {
            points[i] = new Vector3(-8 + i, Random.Range(-0.7f, 4.1f), 0);
        }

        lr.positionCount = points.Length;
        lr.SetPositions(points);
    }

    void Update()
    {
        if (timer < rate)
        {
            timer += Time.deltaTime;
        }
        else
        {
            timer = 0;
            float temp = points[points.Length - 1].y;

            for (int i = points.Length - 1; i > -1; i--)
            {
                if (i != 0)
                {
                    points[i].y = points[i - 1].y;
                }
                else
                {
                    points[i].y = temp;
                }

            }
            lr.SetPositions(points);
        }

    }
}
