using UnityEngine;

public class TutorialPanelBehavior : MonoBehaviour
{
    private SpriteRenderer sr;

    private GameObject gm;
    private TutorialGameManager gameManager;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        sr.color = new Color(sr.color.r, sr.color.g, sr.color.b, 0f);

        gm = GameObject.FindGameObjectWithTag("GameManager");
        gameManager = gm.GetComponent<TutorialGameManager>();
    }

    void Update()
    {
        if (gameManager.isTutorial)
        {
            Vector2 pos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            if (pos.y <= -2f)
            {
                if (sr.color.a < 0.95f)
                {
                    sr.color = new Color(sr.color.r, sr.color.g, sr.color.b, sr.color.a + 0.05f);
                }
            }
            else
            {
                if (sr.color.a > 0f)
                {
                    sr.color = new Color(sr.color.r, sr.color.g, sr.color.b, sr.color.a - 0.05f);
                }
            }
        }
    }
}
