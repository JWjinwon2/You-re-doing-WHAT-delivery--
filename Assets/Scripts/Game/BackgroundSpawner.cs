using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.LookDev;

public class BackgroundSpawner : MonoBehaviour
{
    public GameObject[] background;
    public GameObject[] backbackground;
    public GameObject[] houses;

    private float r;
    private float rr;
    private float hr;
    public float bg;

    void Awake()
    {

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

        List<GameObject> house = new List<GameObject>();

        house.AddRange(GameObject.FindGameObjectsWithTag("House"));

        GameObject houseright = null;

        foreach (GameObject obj in house)
        {
            if (houseright == null || obj.transform.position.x > houseright.transform.position.x)
            {
                houseright = obj;
            }
        }

        if (houseright != null)
        {
            hr = houseright.transform.position.x;
        }
        else
        {
            hr = 0f;
        }

        if (hr <= -80f)
        {
            Instantiate(houses[Random.Range(0, houses.Length)], transform.position, Quaternion.identity);
        }
    }
}
