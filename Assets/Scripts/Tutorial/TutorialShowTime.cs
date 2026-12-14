using TMPro;
using UnityEngine;

public class TutorialShowTime : MonoBehaviour
{
    public TextMeshProUGUI time;

    private GameObject db;
    private TutorialGlobalDistance gd;

    private GameObject gm;
    private TutorialGameManager gameManager;

    void Awake()
    {
        db = GameObject.FindGameObjectWithTag("GlobalAxis");
        gd = db.GetComponent<TutorialGlobalDistance>();

        gm = GameObject.FindGameObjectWithTag("GameManager");
        gameManager = gm.GetComponent<TutorialGameManager>();
    }


    void Update()
    {
        if (gameManager.isHome)
        {
            time.gameObject.SetActive(true);
            time.text = (Mathf.Round(gd.time * 10f) / 10f).ToString();

            if (!time.text.Contains("."))
            {
                time.text += ".0";
            }

            if (gd.time <= 10f)
            {
                time.color = Color.green;
            }
            else if (gd.time <= 12f)
            {
                time.color = Color.yellow;
            }
            else if (gd.time <= 15f)
            {
                time.color = Color.orange;
            }
            else
            {
                time.color = Color.red;
            }
        }
        else
        {
            time.gameObject.SetActive(false);
        }
    }
}
