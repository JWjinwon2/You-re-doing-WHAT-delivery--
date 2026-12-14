using TMPro;
using UnityEngine;

public class ShowScore : MonoBehaviour
{
    private TextMeshProUGUI scoreText;
    private GameObject gd;
    private GlobalDistance gdd;

    void Awake()
    {
        scoreText = GetComponent<TextMeshProUGUI>();

        gd = GameObject.FindGameObjectWithTag("GlobalAxis");
        gdd = gd.GetComponent<GlobalDistance>();
    }

    
    void Update()
    {
        scoreText.text = gdd.score.ToString();
    }
}
