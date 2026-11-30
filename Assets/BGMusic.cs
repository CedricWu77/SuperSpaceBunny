using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BGMusic : MonoBehaviour
{

    public AudioSource satie;
    public float startVolume;

    private void Awake()
    {
        startVolume = satie.volume;
        BGMusic[] objects = FindObjectsOfType<BGMusic>();

        if (objects.Length > 1)
        {
            Destroy(objects[1].gameObject);
            return;
        }

        DontDestroyOnLoad(transform.gameObject);

        PlayBG(satie);
    }

    public void Update()
    {
        satie.volume = logicScript.volume * startVolume;
    }

    public void PlayBG(AudioSource au)
    {
        if (au.isPlaying) { return; }

        //ends the function by returning, therefore au.Play doesn't get to happen if
        //au.Playing

        au.Play();
    }

    public void StopBG(AudioSource au)
    {
        au.Stop();
    }
}
