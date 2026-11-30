using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class buttonScript : MonoBehaviour
{
    //menuOn is used so that the buttons aren't interactable if a menu is open
    [Header("exit, reset, buySlob, buyBruh, openMenu, closeMenu")]
    public string sceneTo;
    public string type;

    public GameObject Menu;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
       if (logicScript.menuOn)
        {
            gameObject.GetComponent<Button>().interactable = false;
        }

        else
        {
            gameObject.GetComponent<Button>().interactable = true;
        }
    }

    void OnMouseEnter()
    {
        if (!logicScript.menuOn)
        {
            transform.localScale += new Vector3(0.1f, 0.1f, 0);
        }
    }

    void OnMouseExit()
    {
        if (!logicScript.menuOn)
        {
            transform.localScale -= new Vector3(0.1f, 0.1f, 0);
        }
    }

    public void Initiate()
    {
        if (!logicScript.menuOn)
        {
            if (type == "exit")
            {
                SceneManager.LoadScene(sceneTo);
            }
            else if (type == "reset")
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
            else if (type == "buySlob")
            {
                if (logicScript.chibits >= stockManage.cEx)
                {
                    logicScript.chibits -= stockManage.cEx;
                    logicScript.slobs += stockManage.sEx;
                }
            }
            else if (type == "buyBruh")
            {
                if (logicScript.slobs >= stockManage.sbEx)
                {
                    logicScript.slobs -= stockManage.sbEx;
                    logicScript.bruhs += stockManage.bEx;
                }
            }

            else if (type == "openMenu")
            {
                openMenu(Menu);
            }
            
        }

        else if (type == "closeMenu")
        {
            closeMenu(Menu);
        }
    }

    public void openMenu(GameObject Menu)
    {
        Menu.SetActive(true);
        logicScript.menuOn = true;
    }

    public void closeMenu(GameObject Menu)
    {
        Menu.SetActive(false);
        logicScript.menuOn = false;
    }
}
