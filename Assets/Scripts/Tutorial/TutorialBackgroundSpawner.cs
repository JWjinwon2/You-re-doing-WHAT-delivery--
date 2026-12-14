using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class TutorialBackgroundSpawner : MonoBehaviour
{
    public GameObject[] background;
    public GameObject[] backbackground;

    public GameObject home;

    private float r;
    private float rr;

    public float bg;

    private bool showedHome;

    private GameObject gm;
    private TutorialGameManager gameManager;

    private GameObject gd;
    private TutorialGlobalDistance gdd;

    void Awake()
    {
        gm = GameObject.FindGameObjectWithTag("GameManager");
        gameManager = gm.GetComponent<TutorialGameManager>();

        gd = GameObject.FindGameObjectWithTag("GlobalAxis");
        gdd = gd.GetComponent<TutorialGlobalDistance>();

        showedHome = false;
    }

    void Update()
    {
        List<GameObject> backgrounds = new List<GameObject>();

        backgrounds.AddRange(GameObject.FindGameObjectsWithTag("Background"));

        GameObject right = null;

        foreach (GameObject obj in backgrounds)
        {
            if (right == null || obj.transform.position.x > right.transform.position.x)
            {
                right = obj;
            }
        }

        if (right != null)
        {
            r = right.transform.position.x;
        }
        else
        {
            r = 0f;
        }

        if (bg <= 20f - r)
        {
            for (int i = 0; i < background.Length; i++)
            {
                Instantiate(background[i], transform.position, Quaternion.identity);
            }
        }

        List<GameObject> backbackgrounds = new List<GameObject>();

        backbackgrounds.AddRange(GameObject.FindGameObjectsWithTag("BackBackground"));

        GameObject rightright = null;

        foreach (GameObject obj in backbackgrounds)
        {
            if (rightright == null || obj.transform.position.x > rightright.transform.position.x)
            {
                rightright = obj;
            }
        }

        if (rightright != null)
        {
            rr = rightright.transform.position.x;
        }
        else
        {
            rr = 0f;
        }

        if (bg <= 20f - rr)
        {
            for (int i = 0; i < backbackground.Length; i++)
            {
                Instantiate(backbackground[i], transform.position, Quaternion.identity);
            }
        }

        if (gameManager.isHome && !showedHome)
        {
            if (gdd.distance >= 74f)
            {
                Instantiate(home, transform.position, Quaternion.identity);
                showedHome = true;
            }
        }

        GameObject currentHome = GameObject.FindGameObjectWithTag("House");

        if (showedHome && currentHome == null)
        {
            showedHome = false;
        }
    }
}
