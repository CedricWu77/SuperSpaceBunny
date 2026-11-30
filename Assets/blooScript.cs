using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class blooScript : MonoBehaviour
{
    public float speed = 3;
    public List<Sprite> sprites;
    private float chance;
    public SpriteRenderer sr;

    private bool move;

    private void Awake()
    {
        DontDestroyOnLoad(transform.gameObject);
        
    }

    void Start()
    {

        chance = Random.Range(0f, 11f);
        if(chance < 7){
            sr.sprite = sprites[0];
        }
        else if (chance < 9)
        {
            sr.sprite = sprites[1];
        }
        else
        {
            sr.sprite = sprites[2];
        }
    }

    void Update()
    {
        if (SceneManager.GetActiveScene().name == "Begin")
        {
            move = true;
        }
        else
        {
            move = false;
        }

        if (move)
        {
            sr.enabled = true;
            transform.position = transform.position + new Vector3(0, -1 * speed, 0);
        }
        else
        {
            sr.enabled = false;
        }

        if (transform.position.y <= -10)
        {
            Destroy(gameObject);
        }
        
    }
}
