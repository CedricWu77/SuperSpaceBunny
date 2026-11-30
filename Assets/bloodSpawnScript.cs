using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bloodScript : MonoBehaviour
{
    private float timer = 0;
    public float rate = 0.1f;
    private float copyRate = 0.1f;
    public GameObject blood;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (timer < copyRate)
        {
            timer += Time.deltaTime;
        }
        else
        {
            float randx = Random.Range(-8.9f, 8.9f);
            Instantiate(blood, new Vector3(randx, 9, 0), transform.rotation);
            timer = 0;
            copyRate = Random.Range(rate, rate + 0.5f);
        }    
    }
}
