using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class knifeSpawn : MonoBehaviour
{
    public float lowerBound;
    public float upperBound;

    public float spawnRate;

    private float timer = 0;
    private float chance;

    public int knifeID;

    public List<GameObject> knives;

    //spiky
    public GameObject spiky;

    public bool testMode;
    public int specID;

    void Start()
    {
        upperBound = logicScript.khigh;
        lowerBound = logicScript.klow;

        spawnRate = Random.Range(lowerBound, upperBound);

        if (logicScript.spiky)
        {
            int x = 0;
            int num = Random.Range(6, 8);
            while (x <= num)
            {
                Instantiate(spiky, transform);
                x++;
            }
        }

        Spawn();
    }

    void Spawn()
    {

        //lower the number the more likely
        int dropRate = Random.Range(0, 1000);

        List<GameObject> possibleKnives = new List<GameObject>();

        Vector3 position = new Vector3(Random.Range(-9f, 9f), Random.Range(-5f, 5f), 3);

        foreach (GameObject knife in knives)
        {

            if (knife.GetComponent<knifeScript>().dropChance + logicScript.badLuck >= dropRate && (System.Array.IndexOf(logicScript.kAllow, knife) != -1||logicScript.kAllow.Length == 0))
            {
                possibleKnives.Add(knife);
            }

        }

        //GameObject chosenObject = possibleKnives[Random.Range(0, possibleKnives.Count)];

        //Instantiate(chosenObject, transform.position, transform.rotation);

        GameObject chosenObject;

        if (possibleKnives.Count > 0)
        {
            chosenObject = possibleKnives[Random.Range(0, possibleKnives.Count)];
        }

        else
        {
            int random = Random.Range(0, logicScript.kAllow.Length);
            chosenObject = logicScript.kAllow[random];
        }

        Instantiate(chosenObject, transform.position, transform.rotation);

    }

    void Update()
    {
        
        if (!chungScript.dead)
        {
            if (timer < spawnRate)
            {
                timer += Time.deltaTime;
            }

            else
            {
                Spawn();
                timer = 0;
                spawnRate = Random.Range(lowerBound, upperBound);
            }

            /*else
            {
                //normal, katana, butcher, cerated, wavy, dagger, kunai

                chance = Random.Range(0, 101);

                if (chance < 35 && System.Array.IndexOf(logicScript.kAllow, 0) != -1)
                {
                    knifeID = 0;
                }
                else if (chance < 50 && System.Array.IndexOf(logicScript.kAllow, 1) != -1)
                {
                    knifeID = 1;
                }
                else if (chance < 65 && System.Array.IndexOf(logicScript.kAllow, 2) != -1)
                {
                    knifeID = 2;
                }
                else if (chance < 73 && System.Array.IndexOf(logicScript.kAllow, 3) != -1)
                {
                    knifeID = 3;
                }
                else if (chance < 80 && System.Array.IndexOf(logicScript.kAllow, 4) != -1)
                {
                    knifeID = 4;
                }
                else if (chance < 85 && System.Array.IndexOf(logicScript.kAllow, 5) != -1)
                {
                    knifeID = 5;
                }
                else if (chance < 89 && System.Array.IndexOf(logicScript.kAllow, 6) != -1)
                {
                    knifeID = 6;
                }
                else if (chance < 93 && System.Array.IndexOf(logicScript.kAllow, 7) != -1)
                {
                    knifeID = 7;
                }
                else
                {
                    if (System.Array.IndexOf(logicScript.kAllow, 0) != -1)
                    {
                        knifeID = 0;
                    }
                    else
                    {
                        int random = Random.Range(0, logicScript.kAllow.Length - 1);
                        //knifeID = logicScript.kAllow[random];
                    }
                }

                timer = 0;

                Instantiate(knives[knifeID], transform.position, transform.rotation);
                spawnRate = Random.Range(lowerBound, upperBound);

            }*/

            if (testMode)
            {
                knifeID = specID;
            }

        }

    }

}
