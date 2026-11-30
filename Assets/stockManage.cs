using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class stockManage : MonoBehaviour
{
    public static int cEx;
    public static int sEx;
    public static int sbEx;
    public static int bEx;

    public TMP_Text csEx;
    public TMP_Text bsEx;

    public GameObject arrowOne;
    public GameObject arrowTwo;

    private float timer = 0;
    private float rate;

    Vector3 posScale;
    Vector3 negScale;
    Vector3 posScaleTwo;
    Vector3 negScaleTwo;

    void Start()
    {
        rate = Random.Range(8, 12);

        cEx = Random.Range(50, 100);
        sEx = Random.Range(10, 20);
        sbEx = Random.Range(50, 80);
        bEx = Random.Range(20, 30);

        csEx.text = "<color=yellow>" + cEx + "CB</color>                    <color=green>=></color>                     <color=#ff00ffff>" + sEx + "SC</color>";
        bsEx.text = "<color=#ff00ffff>" + sbEx + "SC</color>                    <color=green>=></color>                     <color=orange>" + bEx + "BC</color>";

        arrowOne.GetComponent<SpriteRenderer>().color = Color.green;
        arrowTwo.GetComponent<SpriteRenderer>().color = Color.green;

        posScale = arrowOne.transform.localScale;
        negScale = new Vector3(arrowOne.transform.localScale.x, arrowOne.transform.localScale.y * -1, arrowOne.transform.localScale.z);
        posScaleTwo = arrowTwo.transform.localScale;
        negScaleTwo = new Vector3(arrowTwo.transform.localScale.x, arrowTwo.transform.localScale.y * -1, arrowTwo.transform.localScale.z);
    }

    void Update()
    {
        if (timer < rate)
        {
            timer += Time.deltaTime;
        }
        else
        {
            float tempOne = sEx / cEx;
            float tempTwo = sbEx / sEx;

            

            rate = Random.Range(8, 12);
            timer = 0;

            cEx = Random.Range(50, 100);
            sEx = Random.Range(10, 20);
            sbEx = Random.Range(50, 80);
            bEx = Random.Range(20, 30);

            csEx.text = "<color=yellow>" + cEx + "CB</color>                    <color=green>=></color>                     <color=#ff00ffff>" + sEx + "SC</color>";
            bsEx.text = "<color=#ff00ffff>" + sbEx + "SC</color>                    <color=green>=></color>                     <color=orange>" + bEx + "BC</color>";

            if (tempOne < sEx / cEx)
            {
                arrowOne.GetComponent<SpriteRenderer>().color = Color.red;
                arrowOne.transform.localScale = negScale;
            }
            else
            {
                arrowOne.GetComponent<SpriteRenderer>().color = Color.green;
                arrowOne.transform.localScale = posScale;
            }

            if (tempTwo < sbEx / sEx)
            {
                arrowTwo.GetComponent<SpriteRenderer>().color = Color.red;
                arrowTwo.transform.localScale = negScaleTwo;
            }
            else
            {
                arrowTwo.GetComponent<SpriteRenderer>().color = Color.green;
                arrowTwo.transform.localScale = posScaleTwo;
            }
        }
    }
}
