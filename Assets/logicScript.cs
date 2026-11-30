using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class logicScript : MonoBehaviour
{
    [SerializeField] bool devMode;

    public static int chibits = 0;
    public static int slobs = 0;
    public static int premes = 0;
    public static int bruhs = 0;

    public static bool autoSave = true;

    public Sprite defaultSkin;

    public static bool menuOn;

    //public TMP_Text cText;
    //public TMP_Text sText;
    //public TMP_Text pText;
    //public TMP_Text bText;
    //public static int bruhs;

    //public GameObject deathScreen;

    //I moved store logic to this thing so everything is located in here
    //list that stores whether the a certain skin is bought, 1 means it's bought, 0 means no
    //shopItemScript is the one that switches 0 to 1

    //public static int[] boughts = { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
    public static int[] keys = { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };

    public static List<Sprite> boughtSkins = new List<Sprite>();
    public static List<string> unlockedModes = new List<string>();

    public static List<Sprite> boughtsShow;
    public int[] keysShow;

    public static GameObject[] kAllow;
    public static float speedMulti;

    //enemies
    public static GameObject[] eAllow;
    public static float moneyMulti;
    public static float cbonus;
    public static float sbonus;
    public static float pbonus;
    public static float bbonus;

    public static int badLuck;

    //misc
    public static bool spiky;

    //spawns
    public static float klow;
    public static float khigh;
    public static float elow;
    public static float ehigh;

    //volume for the background music
    public static float volume = 1;

    [SerializeField] private float interval = 30;
    float time = 0;

    // Start is called before the first frame update
    void Start()
    {
        unlockedModes.Add("Classic");
        unlockedModes.Add("Bad");
        unlockedModes.Add("Practice");

        //autoSave = true;
        //deathScreen.SetActive(false);
        if (boughtSkins.Count == 0) { boughtSkins.Add(defaultSkin); }

        logicScript[] objects = FindObjectsOfType<logicScript>();

        if (objects.Length > 1)
        {
            Destroy(objects[1].gameObject);
            return;
        }

        DontDestroyOnLoad(transform.gameObject);

        Debug.Log(autoSave);
    }

    // Update is called once per frame
    void Update()
    {
        //cText.text = "Chibits: " + logicScript.chibits.ToString();
        //sText.text = "Slobs: " + logicScript.slobs.ToString();
        //pText.text = "Premes: " + logicScript.premes.ToString();
        //bText.text = "Bruhs: " + logicScript.bruhs.ToString();

        if (chungScript.currentSkin == null) { chungScript.currentSkin = boughtSkins[0]; }

        //boughtsShow = boughtSkins;
        keysShow = keys;

        if (autoSave)
        {
            time += Time.deltaTime;
            //Debug.Log(time);
            if (time >= interval)
            {
                //saveLogic();
                time = 0;
                saveLogic();
            }
        }

        if (devMode)
        {
            chibits = 9999999;
            slobs = 9999999;
            premes = 9999999;
            bruhs = 9999999;

            unlockedModes[0] = "all";
            unlockedModes.Add("Playground");
        }
    }

    public void saveLogic()
    {
        int autoSaveInt;

        if (autoSave)
        {
            autoSaveInt = 1;
        }
        else
        {
            autoSaveInt = 0;
        }

        save.SaveChungus(this);
        Debug.Log("Done");
        PlayerPrefs.SetFloat("volume", volume);
        PlayerPrefs.SetInt("autoSave", autoSaveInt);
    }

    public void loadLogic()
    {
        data data = save.LoadChungus();

        chibits = data.chibits;
        slobs = data.slobs;
        premes = data.premes;
        bruhs = data.bruhs;

        boughtSkins = data.boughtSkins;
        unlockedModes = data.unlockedModes;

        volume = PlayerPrefs.GetFloat("volume");
        int autoSaveInt = PlayerPrefs.GetInt("autoSave");

        if (autoSaveInt == 0)
        {
            autoSave = false;
        }
        else
        {
            autoSave = true;
        }
    }

    /*public void toggleAutoSave()
    {
        if (autoSave)
        {
            autoSave = false;
        }
        else
        {
            autoSave = true;
        }
    }*/
}
