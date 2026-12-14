using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.LookDev;

public class Spawner : MonoBehaviour
{
    public GameObject[] groundObstaclePrefabs;
    public GameObject[] skyObstaclePrefabs;
    public float minGround;
    public float maxGround;
    public float minSky;
    public float maxSky;

    public GameObject delete;
    private ShowDelete sd;

    private float ground = 0f;
    private float sky = 0f;

    private bool groundStart;
    private bool skyStart;

    private GameObject gm;
    private GameManager gameManager;

    void Awake()
    {
        groundStart = false;
        skyStart = false;

        sd = delete.GetComponent<ShowDelete>();

        gm = GameObject.FindGameObjectWithTag("GameManager");
        gameManager = gm.GetComponent<GameManager>();
    }

    void Update()
    {
        if (gameManager.isGame)
        {
            if (!sd.dontSpawn)
            {
                if (ground == 0f)
                {
                    ground = Random.Range(minGround, maxGround);
                    groundStart = true;
                }
                else
                {
                    if (ground <= 20f - RightGround() || groundStart)
                    {
                        groundSpawn();
                        ground = Random.Range(minGround, maxGround);

                        if (groundStart)
                        {
                            groundStart = false;
                        }
                    }
                }

                if (sky == 0f)
                {
                    sky = Random.Range(minSky, maxSky);
                    skyStart = true;
                }
                else
                {
                    if (sky <= 20f - RightSky() || skyStart)
                    {
                        skySpawn();
                        sky = Random.Range(minSky, maxSky);

                        if (skyStart)
                        {
                            skyStart = false;
                        }
                    }
                }
            }
        }
    }

    private float RightGround()
    {
        List<GameObject> grounds = new List<GameObject>();

        grounds.AddRange(GameObject.FindGameObjectsWithTag("Barricade"));
        grounds.AddRange(GameObject.FindGameObjectsWithTag("Car"));
        grounds.AddRange(GameObject.FindGameObjectsWithTag("Cone"));

        GameObject right = null;

        foreach (GameObject obj in grounds)
        {
            if (right == null || obj.transform.position.x > right.transform.position.x)
            {
                right = obj;
            }
        }

        if (right != null)
        {
            return right.transform.position.x;
        }
        else
        {
            return -20f;
        }
    }

    private float RightSky()
    {
        List<GameObject> skys = new List<GameObject>();

        skys.AddRange(GameObject.FindGameObjectsWithTag("Balloon"));
        skys.AddRange(GameObject.FindGameObjectsWithTag("Bird"));

        GameObject right = null;

        foreach (GameObject obj in skys)
        {
            if (right == null || obj.transform.position.x > right.transform.position.x)
            {
                right = obj;
            }
        }

        if (right != null)
        {
            return right.transform.position.x;
        }
        else
        {
            return -20f;
        }
    }

    private void groundSpawn()
    {
        int random = 1;
        if (ground < 4f)
        {
            while (random == 1)
            {
                random = Random.Range(0, groundObstaclePrefabs.Length);
            }
        }
        else
        {
            random = Random.Range(0, groundObstaclePrefabs.Length);
        }

        GameObject obstacle = Instantiate(groundObstaclePrefabs[random], transform.position, Quaternion.identity);
    }

    private void skySpawn()
    {
        GameObject obstacle = Instantiate(skyObstaclePrefabs[Random.Range(0, skyObstaclePrefabs.Length)], transform.position, Quaternion.identity);
    }
}
