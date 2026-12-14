using System.Collections.Generic;
using UnityEngine;

public class TutorialNextDelivery : MonoBehaviour
{
    public GameObject[] nextDeliveries;
    public GameObject[] deliveryPrefabs;
    public bool needNext;

    public List<int> deliveryList = new List<int>();

    private GameObject d1;
    private GameObject d2;
    private GameObject d3;
    private GameObject d4;
    private GameObject d5;

    private GameObject gm;
    private TutorialGameManager gameManager;

    void Awake()
    {
        gm = GameObject.FindGameObjectWithTag("GameManager");
        gameManager = gm.GetComponent<TutorialGameManager>();

        needNext = true;
    }

    void Update()
    {
        if (gameManager.isTutorial)
        {
            if (needNext)
            {
                deliveryList.Clear();
                if (d1 != null)
                {
                    Destroy(d1);
                    Destroy(d2);
                    Destroy(d3);
                    Destroy(d4);
                    Destroy(d5);
                }

                while (deliveryList.Count < 5)
                {
                    int delivery = Random.Range(0, 11);

                    if (!deliveryList.Contains(delivery))
                    {
                        deliveryList.Add(delivery);
                    }
                }

                d1 = Instantiate(deliveryPrefabs[deliveryList[0]], nextDeliveries[0].transform);
                d2 = Instantiate(deliveryPrefabs[deliveryList[1]], nextDeliveries[1].transform);
                d3 = Instantiate(deliveryPrefabs[deliveryList[2]], nextDeliveries[2].transform);
                d4 = Instantiate(deliveryPrefabs[deliveryList[3]], nextDeliveries[3].transform);
                d5 = Instantiate(deliveryPrefabs[deliveryList[4]], nextDeliveries[4].transform);

                needNext = false;
            }
        }
    }
}
