using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class modeManage : MonoBehaviour
{
    //no longer needed
    //public string mode;

    //knife
    public GameObject[] kAllow;
    public float speedMulti;

    [SerializeField] Button button;

    //enemies
    public GameObject[] eAllow;
    public float moneyMulti = 1;
    public float cbonus = 0;
    public float sbonus = 0;
    public float pbonus = 0;
    public float bbonus = 0;

    //adds this amount to the chance of all knives, basically makes all knives more likely
    public int badLuck = 0;

    //misc
    public bool spiky = false;

    //spawns
    public float klow;
    public float khigh;
    public float elow;
    public float ehigh;

    void Start()
    {

    }

    void Update()
    {
        if (logicScript.unlockedModes.IndexOf(gameObject.name) != -1 || logicScript.unlockedModes[0] == "all")
        {
            button.interactable = true;
        }
        else
        {
            button.interactable = false;
        }
    }

    void OnMouseEnter()
    {
        transform.localScale += new Vector3(0.1f, 0.1f, 0);
    }

    //0 - normal
    //1 - katana
    //2 - butcher
    //3 - cerated
    //4 - wavy
    //5 - dagger
    //6 - kunai

    void OnMouseExit()
    {
        transform.localScale -= new Vector3(0.1f, 0.1f, 0);
    }

    public void Initiate()
    {
        //int[] all = { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 };

        //knife
        logicScript.kAllow = kAllow;
        logicScript.speedMulti = speedMulti;
        //spawns
        logicScript.klow = klow;
        logicScript.khigh = khigh;

        //enemies
        logicScript.eAllow = eAllow;
        logicScript.moneyMulti = moneyMulti;
        logicScript.cbonus = cbonus;
        logicScript.sbonus = sbonus;
        logicScript.pbonus = pbonus;
        logicScript.bbonus = bbonus;
        //spawns
        logicScript.elow = elow;
        logicScript.ehigh = ehigh;

        //misc
        logicScript.spiky = spiky;

        logicScript.badLuck = badLuck;

        /*if (mode == "classic")
        {
            //int[] all = { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 };

            //knife
            kAllow = new string[] {"all"};
            speedMulti = 1;
            //spawns
            klow = 1;
            khigh = 7;

            //enemies
            eAllow = new string[] { "all" };
            moneyMulti = 1;
            cbonus = 0;
            sbonus = 0;
            pbonus = 0;
            bbonus = 0;
            //spawns
            elow = 2;
            ehigh = 5;

            //misc
            spiky = false;

        }
        else if (mode == "obstruct")
        {
            //int[] all = { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 };

            //knife
            kAllow = new string[] { "all"};
            speedMulti = 1;
            //spawns
            klow = 1;
            khigh = 5;

            //enemies
            eAllow = new string[] {"all"};
            moneyMulti = 1;
            cbonus = 3;
            sbonus = 1;
            pbonus = 1;
            bbonus = 0;
            //spawns
            elow = 2;
            ehigh = 4.5f;

            //misc
            spiky = true;

        }
        else if (mode == "bad")
        {
            //int[] all = { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 };

            //knife
            kAllow = new string[] { "all" };
            speedMulti = 1;
            //spawns
            klow = 0.5f;
            khigh = 2;

            //enemies
            eAllow = new string[] { "all" };
            moneyMulti = 1;
            cbonus = 3;
            sbonus = 2;
            pbonus = 2;
            bbonus = 1;
            //spawns
            elow = 1.5f;
            ehigh = 2.5f;

            //misc
            spiky = false;
        
        }*/
        SceneManager.LoadScene("Game");
    }
}
