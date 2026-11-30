using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class amogScript : MonoBehaviour
{
    public SpriteRenderer spriteRender;
    private bool alive = true;

    //each of the enemies is a prefab with this script attatched, values are set from the prefabs
    public float cVal;
    public float sVal;
    public float pVal;
    public float bVal;

    [Header("how far the actual value will deviate from the one you put, it acts as a radius")]
    public float cdeviation;
    public float sdeviation;
    public float pdeviation;
    public float bdeviation;

    [Header("Drop Chance is between 0 and 1000, the higher, the more likely")]
    public int dropChance;
    

    private float timer = 0;
    private float cleanUpTimer;

    private float scale = 0.01f;
    private float scaleTimer = 0;

    public bool once = true;

    public Sprite bloodSprite;

    public float moveBound = 0.05f;

    public Sprite[] normalSprites;

    void Start()
    {
        Debug.Log(gameObject.name);

        //int x = 0;
        //float chance = Random.Range(0, 101);

        //if (chance < 35)
        //{
        //    enemyID = 0;
        //    //cVal = 5;
        //    //sVal = 0;
        //    //pVal = 0;
        //    //x = Random.Range(1, 6);
        //}
        //else if (chance < 60)
        //{
        //    enemyID = 1;
        //    //cVal = 10;
        //    //sVal = 0;
        //    //pVal = 0;
        //    //x = 7;
        //}
        //else if (chance < 75)
        //{
        //    enemyID = 2;
        //    //cVal = 15;
        //    //sVal = 0;
        //    //pVal = 0;
        //    //x = 8;
        //}
        //else if (chance < 85)
        //{
        //    enemyID = 3;
        //    //cVal = 0;
        //    //sVal = Random.Range(1, 4);
        //    //pVal = 0;
        //    //x = 9;
        //}
        //else if (chance < 93)
        //{
        //    enemyID = 4;
        //    //cVal = 0;
        //    //sVal = 0;
        //    //pVal = Random.Range(1, 5);
        //    //x = 10;
        //}
        //else
        //{
        //    enemyID = 1;
        //    //x = 1;
        //}


        //add (Clone) because they're prefabs
        //random values

        /*if (gameObject.name == "normal(Clone)")
        {
            int x = Random.Range(0, 6);
            spriteRender.sprite = normalSprites[x];
        }

        else if(gameObject.name == "slob(Clone)")
        {
            sVal = Random.Range(1, 4);
            Debug.Log(sVal);
        }

        else if (gameObject.name == "preme(Clone)")
        {
            pVal = Random.Range(2, 5);
            Debug.Log(pVal);
        }

        else if (gameObject.name == "gamble(Clone)")
        {
            cVal = Random.Range(0, 5);
            sVal = Random.Range(0, 5);
            pVal = Random.Range(0, 5);
            bVal = Random.Range(0, 5);
            Debug.Log(cVal + " " + sVal + " " + pVal + " " + bVal);
        }
        */

        //new system, all the previous comments are old systems

        cVal += Random.Range(-1 * cdeviation, cdeviation);
        sVal += Random.Range(-1 * sdeviation, sdeviation);
        pVal += Random.Range(-1 * pdeviation, pdeviation);
        bVal += Random.Range(-1 * bdeviation, bdeviation);


        cleanUpTimer = Random.Range(6f, 10f);

    }

    void Update()
    {
        if (chungScript.dead == true)
        {
            Destroy(gameObject);
        }
        if (alive)
        {
            //movement
            float movex = Random.Range(-1 * moveBound, moveBound);
            float movey = Random.Range(-1 * moveBound, moveBound);

            transform.position = transform.position + new Vector3(movex, movey, 0);
        }
        else
        {
            if (once)
            {
                if (cVal > 0)
                {
                    logicScript.chibits += (int)(Mathf.Round(cVal * logicScript.moneyMulti) + logicScript.cbonus);
                }
                if (sVal > 0)
                {
                    logicScript.slobs += (int)(Mathf.Round(sVal * logicScript.moneyMulti) + logicScript.sbonus);
                }
                if (pVal > 0)
                {
                    logicScript.premes += (int)(Mathf.Round(pVal * logicScript.moneyMulti) + logicScript.pbonus);
                }
                if (bVal > 0)
                {
                    logicScript.bruhs += (int)(Mathf.Round(bVal * logicScript.moneyMulti) + logicScript.bbonus);
                }
                once = false;
            }

            if (timer < cleanUpTimer)
            {
                timer += Time.deltaTime;
            }
            else
            {
                if (scaleTimer < scale)
                {
                    scaleTimer += Time.deltaTime;
                }
                else
                {
                    transform.localScale -= new Vector3(0.01f, 0.01f, 1f);
                    scaleTimer = 0;
                    if (transform.localScale.x <= 0.01)
                    {
                        Destroy(gameObject);
                    }

                }

            }

        }

    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.name == "Chungy")
        {
            spriteRender.sprite = bloodSprite;
            alive = false;

        }

    }

}
