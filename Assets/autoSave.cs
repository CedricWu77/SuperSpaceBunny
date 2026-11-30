using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class autoSave : MonoBehaviour
{

    float time  = 0;
    [SerializeField]
    private float interval = 30;

    // Start is called before the first frame update
    void Start()
    {

        autoSave[] objects = FindObjectsOfType<autoSave>();

        if (objects.Length > 1)
        {
            Destroy(objects[1].gameObject);
            return;
        }

        DontDestroyOnLoad(transform.gameObject);
    }

    // Update is called once per frame
    void Update()
    {
        /*if (logicScript.autoSave)
        {
            time += Time.deltaTime;
            while (time >= interval)
            {
                //logicScript.saveLogic();
                time = 0;
            }
        }*/
    }
}
