using UnityEngine;

public class PauseExecuted : MonoBehaviour
{
    public GameObject settings;

    private GameObject gm;
    private GameManager gameManager;

    private bool isPaused;

    void Awake()
    {
        gm = GameObject.FindGameObjectWithTag("GameManager");
        gameManager = gm.GetComponent<GameManager>();

        settings.SetActive(false);
        isPaused = false;
    }

    void Update()
    {
        if (gameManager.pause && !isPaused)
        {
            settings.SetActive(true);
            isPaused = true;
        }
    }
}
