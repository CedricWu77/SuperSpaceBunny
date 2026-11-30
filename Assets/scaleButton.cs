using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class scaleButton : MonoBehaviour
{

    public float scale = 1.2f;

    Button button;

    private void Start()
    {
        button = gameObject.GetComponent<Button>();
    }

    public void PointerEnter()
    {
        if (button.interactable)
        {
            transform.localScale = new Vector2(scale, scale);
        }
    }

    public void PointerExit()
    {
        if (button.interactable)
        {
            transform.localScale = new Vector2(1f, 1f);
        }
    }
}
