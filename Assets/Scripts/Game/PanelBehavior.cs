using UnityEngine;

public class PanelBehavior : MonoBehaviour
{
    private SpriteRenderer sr;

    private GameObject gm;
    private GameManager gameManager;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        sr.color = new Color(sr.color.r, sr.color.g, sr.color.b, 0f);

        gm = GameObject.FindGameObjectWithTag("GameManager");
        gameManager = gm.GetComponent<GameManager>();
    }

    void Update()
    {
        if (gameManager.isGame)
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
