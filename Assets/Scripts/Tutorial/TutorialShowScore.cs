using TMPro;
using UnityEngine;

public class TutorialShowScore : MonoBehaviour
{
    private TextMeshProUGUI scoreText;
    private GameObject gd;
    private TutorialGlobalDistance gdd;

    private GameObject gm;
    private TutorialGameManager gameManager;

    void Awake()
    {
        scoreText = GetComponent<TextMeshProUGUI>();

        gd = GameObject.FindGameObjectWithTag("GlobalAxis");
        gdd = gd.GetComponent<TutorialGlobalDistance>();

        gm = GameObject.FindGameObjectWithTag("GameManager");
        gameManager = gm.GetComponent<TutorialGameManager>();
    }


    void Update()
    {
        scoreText.text = gdd.score.ToString();
    }
}
