using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.LookDev;

public class TutorialSpawner : MonoBehaviour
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
    private TutorialGameManager gameManager;

    void Awake()
    {
        groundStart = false;
        skyStart = false;

        sd = delete.GetComponent<ShowDelete>();

        gm = GameObject.FindGameObjectWithTag("GameManager");
        gameManager = gm.GetComponent<TutorialGameManager>();
    }

    void Update()
    {
        if (gameManager.isObstacle)
        {
            if (!sd.dontSpawn)
            {
                if (gameManager.isBalloon)
                {
                    if (sky == 0f)
                    {
                        sky = Random.Range(minSky, maxSky);
                        skyStart = true;
                    }
                    else
                    {
                        if (sky <= 20f - RightSky() || skyStart)
                        {
                            balloonSpawn();
                            sky = Random.Range(minSky, maxSky);

                            if (skyStart)
                            {
                                skyStart = false;
                            }
                        }
                    }
                }
                if (gameManager.isBird)
                {
                    if (sky == 0f)
                    {
                        sky = Random.Range(minSky, maxSky);
                        skyStart = true;
                    }
                    else
                    {
                        if (sky <= 20f - RightSky() || skyStart)
                        {
                            birdSpawn();
                            sky = Random.Range(minSky, maxSky);

                            if (skyStart)
                            {
                                skyStart = false;
                            }
                        }
                    }
                }
                if (gameManager.isCone)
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
                            coneSpawn();
                            ground = Random.Range(minGround, maxGround);

                            if (groundStart)
                            {
                                groundStart = false;
                            }
                        }
                    }
                }
                if (gameManager.isBarricadeCar)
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
                            barricadecarSpawn();
                            ground = Random.Range(minGround, maxGround);

                            if (groundStart)
                            {
                                groundStart = false;
                            }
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
    private void balloonSpawn()
    {
        GameObject obstacle = Instantiate(skyObstaclePrefabs[0], transform.position, Quaternion.identity);
    }
    private void birdSpawn()
    {
        GameObject obstacle = Instantiate(skyObstaclePrefabs[1], transform.position, Quaternion.identity);
    }

    private void coneSpawn()
    {
        GameObject obstacle = Instantiate(groundObstaclePrefabs[2], transform.position, Quaternion.identity);
    }


    private void barricadecarSpawn()
    {
        int random = 1;
        if (ground < 4f)
        {
            random = 0;
        }
        else
        {
            random = Random.Range(0, 2);
        }

        GameObject obstacle = Instantiate(groundObstaclePrefabs[random], transform.position, Quaternion.identity);
    }
}
