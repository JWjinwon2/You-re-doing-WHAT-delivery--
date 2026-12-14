using UnityEngine;

public class Start : MonoBehaviour
{
    private SpriteRenderer sr;

    private bool isDone;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        sr.color = new Color(sr.color.r, sr.color.g, sr.color.b, 1f);

        isDone = false;
    }

    void Update()
    {
        if (!isDone)
        {
            if (sr.color.a > 0f)
            {
                sr.color = new Color(sr.color.r, sr.color.g, sr.color.b, sr.color.a - 0.01f);
            }
            else
            {
                isDone = true;
            }
        }
    }
}
