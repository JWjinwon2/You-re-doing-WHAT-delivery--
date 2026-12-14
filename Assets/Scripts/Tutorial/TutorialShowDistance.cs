using TMPro;
using UnityEngine;

public class TutorialShowDistance : MonoBehaviour
{
    public TextMeshProUGUI distance;

    private GameObject gd;
    private TutorialGlobalDistance gdd;

    private GameObject gm;
    private TutorialGameManager gameManager;

    private float dst;

    void Awake()
    {
        gd = GameObject.FindGameObjectWithTag("GlobalAxis");
        gdd = gd.GetComponent<TutorialGlobalDistance>();

        gm = GameObject.FindGameObjectWithTag("GameManager");
        gameManager = gm.GetComponent<TutorialGameManager>();
    }

    void Update()
    {
        if (gameManager.isHome)
        {
            distance.gameObject.SetActive(true);

            if (gdd.distance > 100f)
            {
                gdd.distance = 100f;
            }

            dst = Mathf.Round((100f - gdd.distance) * 10f) / 10f;
            if (dst.ToString().Contains("."))
            {
                distance.text = dst.ToString() + "m";
            }
            else
            {
                distance.text = dst.ToString() + ".0m";
            }
        }
        else
        {
            distance.gameObject.SetActive(false);
        }
    }
}
