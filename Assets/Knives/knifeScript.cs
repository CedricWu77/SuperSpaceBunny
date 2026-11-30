using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class knifeScript : MonoBehaviour
{
    public bool deadly = true;
    public bool steal = false;

    public List<Sprite> sprites;
    public float moveSpeed;
    public Rigidbody2D rb;
    //public string type;

    [Header("Drop Chance is between 0 and 1000, the higher, the more likely")]
    public int dropChance;

    private float timer = 0;
    public float rate;

    [Header("0: normal, 1: cerated, 2: follow")]
    public int special = 0;

    //public GameObject chungy;
    Vector3 lastVelocity;

    //cerated variables
    Vector2 target;
    private float speed = 7.0f;

    //buffer, time where the knife does not have collisions, this is used since the knives get stuck in the wall without a buffer
    private float bTimer = 0;
    public float bRate = 1;

    //chungy is found by name in start()
    GameObject chungy;

    [Header("for sickle")]
    float stealTimer = 0;
    [SerializeField] float stealInterval = 1;

    void Start()
    {
        chungy = GameObject.Find("Chungy");

        rate = Random.Range(21, 30);

        /*if (type == "normal")
        {
            moveSpeed = 2.5f;
        }
        else if (type == "katana")
        {
            moveSpeed = 3.5f;
        }
        else if (type == "butcher")
        {
            moveSpeed = 5;
        }
        else if (type == "cerated")
        {
            special = 1;
            target = new Vector2(Random.Range(-9.0f, 9.0f), Random.Range(-5.0f, 5.0f));
            transform.Rotate(0, 0, 200);
        }
        else if (type == "wavy")
        {
            moveSpeed = 11;
            bRate = 0.5f;
        }
        else if (type == "dagger")
        {
            moveSpeed = 15;
            bRate = 0;
        }
        else if (type == "kunai")
        {
            moveSpeed = 13f;
        }
        else if (type == "machete")
        {
            moveSpeed = 1f;
        }*/

        if (special == 0)
        {
            rb.velocity = new Vector3(-1 * moveSpeed * logicScript.speedMulti, -1 * moveSpeed, 0);
        }

    }

    void FixedUpdate()
    {
        if (special == 0)
        {
            lastVelocity = rb.velocity;
        }
        if (chungScript.dead)
        {
            Destroy(gameObject);
        }

        if (timer < rate)
        {
            timer += Time.deltaTime;
        }
        else
        {
            Destroy(gameObject);
            timer = 0;
        }

        if (bTimer < bRate)
        {
            bTimer += Time.deltaTime;
        }
        else
        {
            bTimer = bRate;
        }

        if (special == 1)
        {
            float step = speed * Time.deltaTime;
            if (Vector2.Distance(transform.position, target) < 1)
            {
                target = new Vector2(Random.Range(-9.0f, 9.0f), Random.Range(-5.0f, 5.0f));
            }
            gameObject.transform.position = Vector2.MoveTowards(gameObject.transform.position, target, step);
        }

        if (special == 2)
        {
            transform.right = chungy.transform.position - transform.position;
            transform.position = Vector3.MoveTowards(transform.position, chungy.transform.position, 0.1f);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (special == 0)
        {
            if (collision.gameObject.tag == "Wall" && bTimer == bRate)
            {
                var speed = lastVelocity.magnitude;
                var direction = Vector3.Reflect(lastVelocity.normalized, collision.contacts[0].normal);

                rb.velocity = direction * speed;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (deadly) { chungScript.dead = true; }

        
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (steal)
        {
            stealTimer += Time.deltaTime;

            //Debug.Log(stealTimer);

            if (stealTimer > stealInterval)
            {
                if (logicScript.chibits > 0){logicScript.chibits -= 1;}
                if (logicScript.slobs > 0){logicScript.slobs -= 1;}
                if (logicScript.premes > 0) { logicScript.premes -= 1; }
                if (logicScript.bruhs > 0) { logicScript.bruhs -= 1; }
                stealTimer = 0;
            }
        }
    }

    
}
