using UnityEngine;

public class ShowRatingChange : MonoBehaviour
{
    private SpriteRenderer sr;

    private float xx;
    private float yy;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        transform.position = new Vector3(transform.position.x + xx, transform.position.y + yy, transform.position.z);

        if (transform.localScale.x < 1.5f)
        {
            transform.localScale = new Vector3(transform.localScale.x + 0.1f, transform.localScale.y + 0.1f, transform.localScale.z);
        }

        if (sr.color.a > 0f)
        {
            sr.color = new Color(sr.color.r, sr.color.g, sr.color.b, sr.color.a - (Time.deltaTime / 2f));
        }
        else
        {
            Destroy(gameObject);
        }

        xx *= 0.9f;
        yy *= 0.9f;
    }

    public void Move(float x, float y)
    {
        xx = x;
        yy = y;
    }
}
