using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class shopItemScript : MonoBehaviour
{
    [Header("SET THIS!!!")]
    public Sprite unlockSkin;

    [Header("If no mode is unlocked, type 'none'")]
    public string unlockMode = "none";

    [Header("SET THESE!!!")]
    public int cCost = 0;
    public int sCost = 0;
    public int pCost = 0;

    public TMP_Text cost;

    //[SerializeField] bool mode = false;
    [SerializeField] bool item = false;

    int itemID;

    // Start is called before the first frame update
    void Start()
    {
        itemID = transform.GetSiblingIndex();

        Debug.Log(transform.GetSiblingIndex() + gameObject.name);

        if (logicScript.boughtSkins.IndexOf(unlockSkin) != -1)
        {
            gameObject.SetActive(false);
        }

        cost.richText = true;

        if (cCost > 0)
        {
            cost.text = cost.text + "<color=yellow>" + cCost.ToString() + "C" + "</color>";
        }
        if (sCost > 0)
        {
            cost.text = cost.text + "<color=#ff00ffff>" + sCost.ToString() + "S" + "</color>";
        }
        if (pCost > 0)
        {
            cost.text = cost.text + "<color=#00ffffff>" + pCost.ToString() + "P" + "</color>";
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Buy()
    {
        if (logicScript.chibits >= cCost && logicScript.slobs >= sCost && logicScript.premes >= pCost)
        {
            logicScript.chibits -= cCost;
            logicScript.slobs -= sCost;
            logicScript.premes -= pCost;

            if (unlockMode != "none")
            {
                logicScript.unlockedModes.Add(unlockMode);
            }
            logicScript.boughtSkins.Add(unlockSkin);
            gameObject.SetActive(false);
        }
    }
}
