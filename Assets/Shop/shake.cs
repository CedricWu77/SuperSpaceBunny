using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class shopKeeper : MonoBehaviour
{
    public float bound;

    private Vector3 startPos;

    // Start is called before the first frame update
    void Start()
    {
        startPos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {

        float moveX = Random.Range(-0.1f, 0.1f);
        float moveY = Random.Range(-0.1f, 0.1f);

        if (transform.position.x < startPos.x + bound && transform.position.x > startPos.x - bound && transform.position.y < startPos.y + bound && transform.position.y > startPos.y - bound)
        {
            transform.position += new Vector3(moveX, moveY, 0);
        }
        else
        {
            transform.position = startPos;
        }

    }
}
