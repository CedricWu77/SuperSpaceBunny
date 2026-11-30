using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class chungScript : MonoBehaviour
{
    public static bool dead = false;
    public GameObject deadScreen;

    //public static Sprite[] skins;
    //public Sprite[] skinsEdit;

    public static Sprite currentSkin;

    public SpriteRenderer spriteR;

    // Start is called before the first frame update
    private void Awake()
    {
        //skins = skinsEdit;
    }

    void Start()
    {
        dead = false;
        //if(currentSkin == null) { currentSkin = logicScript.boughtSkins[0];}
    }

    // Update is called once per frame
    void Update()
    {
        //the iconscript will change the current skin
        spriteR.sprite = currentSkin;

        if (dead == false)
        {
            deadScreen.SetActive(false);
            Vector3 mousePos = Input.mousePosition + new Vector3(0, -30, 0);
            mousePos = Camera.main.ScreenToWorldPoint(mousePos);
            mousePos.z = 0;
            transform.position = mousePos;
        }
        else
        {
            deadScreen.SetActive(true);
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene("Begin");
        }
    }

    //private void OnCollisionEnter2D(Collision2D collision)
    //{
    //    //if (collision.gameObject.tag == "Knife")
    //    //{
    //    dead = true;
    //    Debug.Log("oh no");
    //    //}
    //}
}
