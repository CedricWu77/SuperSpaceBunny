using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnEnemy : MonoBehaviour
{
    public float lowerBound = logicScript.elow;
    public float upperBound = logicScript.ehigh;
    public float spawnRate;

    private float timer = 0;
    public GameObject normal;

    public int enemyID;

    public List<GameObject> enemies;
    //public GameObject[] enemies;

    //you can set specId so that only the enemy with id of specId spawns. Only works if you have testMode set to true
    public bool testMode;
    public int specID;

    //public GameObject special;

    void Start()
    {
        spawnRate = Random.Range(lowerBound, upperBound);

        foreach (GameObject enemy in enemies)
        {
            Debug.Log(enemy.name);
        }
    }

    //does not instantiate the amog
    void Spawn()
    {
        Debug.Log("susballs");

        //lower the number the more likely
        int dropRate = Random.Range(0, 1000);

        List<GameObject> possibleEnemies = new List<GameObject>();

        Vector3 position = new Vector3(Random.Range(-9f, 9f), Random.Range(-5f, 5f), 3);

        foreach (GameObject enemy in enemies)
        {
            Debug.Log("sus hooray");
            Debug.Log(enemy.name);

            if (enemy.GetComponent<amogScript>().dropChance >= dropRate && (System.Array.IndexOf(logicScript.eAllow, enemy) != -1 || logicScript.eAllow.Length == 0))
            {
                possibleEnemies.Add(enemy);
            }

        }

        GameObject chosenObject;

        if (possibleEnemies.Count > 0)
        {
            chosenObject = possibleEnemies[Random.Range(0, possibleEnemies.Count)];
        }

        else
        {
            int random = Random.Range(0, logicScript.eAllow.Length);
            chosenObject = logicScript.eAllow[random];
        }

        Instantiate(chosenObject, position, transform.rotation);


    }

    void Update()
    {
        if (!chungScript.dead)
        {
            //int chance = Random.Range(0, 2);

            if (timer < spawnRate)
            {
                timer = timer + Time.deltaTime;
            }
            else
            {
                Spawn();
                timer = 0;
                spawnRate = Random.Range(lowerBound, upperBound);
            }

            //eAllow is found in logicScript
            /*else
            {
                float chance = Random.Range(0, 101);

                if (chance < 35 && System.Array.IndexOf(logicScript.eAllow, 0) != -1)
                {
                    enemyID = 0;
                }
                else if (chance < 50 && System.Array.IndexOf(logicScript.eAllow, 1) != -1)
                {
                    enemyID = 1;
                }
                else if (chance < 65 && System.Array.IndexOf(logicScript.eAllow, 2) != -1)
                {
                    enemyID = 2;
                }
                else if (chance < 75 && System.Array.IndexOf(logicScript.eAllow, 3) != -1)
                {
                    enemyID = 3;
                }
                else if (chance < 83 && System.Array.IndexOf(logicScript.eAllow, 4) != -1)
                {
                    enemyID = 4;
                }
                else if (chance < 87 && System.Array.IndexOf(logicScript.eAllow, 5) != -1)
                {
                    enemyID = 5;
                }
                else if (chance < 92 && System.Array.IndexOf(logicScript.eAllow, 6) != -1)
                {
                    enemyID = 5;
                }
                else
                {
                    if (System.Array.IndexOf(logicScript.eAllow, 0) != -1)
                    {
                        enemyID = 0;
                    }
                    else
                    {
                        int random = Random.Range(0, logicScript.eAllow.Length - 1);
                        enemyID = logicScript.eAllow[random];
                    }
                }

                

                Instantiate(enemies[enemyID], position, transform.rotation);
                spawnRate = Random.Range(lowerBound, upperBound);
                timer = 0;
            }*/

            //else if (chance == 1 && timer >= spawnRate)
            //{
            //    Instantiate(special, position, transform.rotation);
            //    timer = 0;
            //}
            if (testMode)
            {
                enemyID = specID;
                logicScript.chibits += 999999;
                logicScript.slobs += 999999;
                logicScript.premes += 999999;
                logicScript.bruhs += 999999;
            }
        }

    }

}
