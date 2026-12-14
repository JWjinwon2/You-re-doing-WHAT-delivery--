using UnityEngine;

public class FadeOut : MonoBehaviour
{
    private SpriteRenderer sr;

    private float time;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();

        time = 0f;
    }

    void Update()
    {
        time += Time.deltaTime;

        if (sr.color.a > 0f)
        {
            if (time >= 0.25f)
            {
                sr.color = new Color(sr.color.r, sr.color.g, sr.color.b, sr.color.a - 0.01f);
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
