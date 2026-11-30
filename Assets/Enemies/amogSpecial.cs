using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class amogSpecial : MonoBehaviour
{
    public List<Sprite> sprites;
    public SpriteRenderer spriteRender;
    public bool alive = true;

    public float cleanUpTimer;
    public float timer = 0;

    // Start is called before the first frame update
    void Start()
    {
        alive = true;
        int x = Random.Range(0, 4);
        spriteRender.sprite = sprites[x];

        cleanUpTimer = Random.Range(6f, 10f);
    }

    // Update is called once per frame
    void Update()
    {
        if (alive)
        {
            float movex = Random.Range(-0.05f, 0.05f);
            float movey = Random.Range(-0.05f, 0.05f);

            transform.position = transform.position + new Vector3(movex, movey, 0);
        }
        else
        {
            if (timer < cleanUpTimer)
            {
                timer += Time.deltaTime;
            }
            else
            {
                for(int i = 0; i < 10; i++)
                {
                    transform.localScale -= new Vector3(0.1f, 0.1f, 0f);
                }
                Destroy(gameObject);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.name == "Chungy")
        {
            spriteRender.sprite = sprites[4];
            alive = false;

        }

    }
}
