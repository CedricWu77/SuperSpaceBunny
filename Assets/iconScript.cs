using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class iconScript : MonoBehaviour
{
    public Sprite respectiveSkin;
    public float scale = 0.1f;

    public int iconID;
    public bool usable = false;

    Color color = Color.black;

    public SpriteRenderer spriteR;
    public Image image;

    Vector3 startScale;
    Vector3 upScale;

    // Start is called before the first frame update
    void Start()
    {
        color.a = 0.5f;
        startScale = transform.localScale;
        upScale = transform.localScale + new Vector3(scale, scale, 0);
        iconID = transform.parent.GetSiblingIndex();

        if (logicScript.boughtSkins.IndexOf(respectiveSkin) != -1)
        {
            usable = true;
        }

    }

    // Update is called once per frame
    void Update()
    {

        if (!usable)
        {
            //spriteR.color = color;
            gameObject.GetComponent<Button>().interactable = false;
        }
        else
        {
            gameObject.GetComponent<Button>().interactable = true;

            //this is for debugging, so if you set icon to usable, the skin is automatically bought
            logicScript.boughtSkins.Add(respectiveSkin);

            if (equipLogic.selected == respectiveSkin)
            {
                //spriteR.color = Color.white;
                image.color = Color.white;
                transform.localScale = upScale;
            }
            else
            {
                //spriteR.color = Color.gray;
                image.color = Color.gray;
                transform.localScale = startScale;
            }
        }
        //if the selected index set in equipLogic is not equal to the index of an icon, the icon deactivates


    }

    private void OnMouseEnter()
    {
        if (usable)
        {
            transform.localScale = upScale;
        }
    }

    private void OnMouseExit()
    {
        if (usable)
        {
            transform.localScale = startScale;
        }
    }

    //private void OnMouseDown()
    //{
    //    if (usable)
    //    {

    //        if (equipLogic.selected == iconID)
    //        {
    //            chungScript.currentSkin = 0;
    //            equipLogic.selected = 0;
    //            transform.localScale = startScale;
    //        }
    //        else
    //        {
    //            chungScript.currentSkin = iconID;
    //            equipLogic.selected = iconID;
    //        }
    //    }
        
    //}

    public void Initiate()
    {
        //Debug.Log(logicScript.boughts[0]); 
        if (usable)
        {

            if (equipLogic.selected == respectiveSkin)
            {
                //if the icon is already selected, deselct the icon and set the skin to default
                chungScript.currentSkin = logicScript.boughtSkins[0];
                equipLogic.selected = logicScript.boughtSkins[0];
                transform.localScale = startScale;
            }
            else
            {
                chungScript.currentSkin = respectiveSkin;
                equipLogic.selected = respectiveSkin;
            }
        }

    }
}
