using TMPro;
using UnityEngine;

public class ShowRating : MonoBehaviour
{
    public TextMeshProUGUI rating;

    private GameObject r;
    private Rating rr;

    void Awake()
    {
        r = GameObject.FindGameObjectWithTag("RatingController");
        rr = r.GetComponent<Rating>();
    }

    void Update()
    {
        rr.rating = Mathf.Round(rr.rating * 10f) / 10f;
        if (rr.rating.ToString().Contains("."))
        {
            rating.text = rr.rating.ToString();
        }
        else
        {
            rating.text = rr.rating.ToString() + ".0";
        }
    }
}
