using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuButtonScript : MonoBehaviour
{

    public string scene;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnMouseEnter()
    {
        if (!logicScript.menuOn)
        {
            transform.position = transform.position - new Vector3(0.5f, 0f, 0f);
        }
    }

    void OnMouseExit()
    {
        if (!logicScript.menuOn)
        {
            transform.position = transform.position + new Vector3(0.5f, 0f, 0f);
        }
    }

    void OnMouseDown()
    {
        if (!logicScript.menuOn)
        {
            SceneManager.LoadScene(scene);
        }
    }
}
