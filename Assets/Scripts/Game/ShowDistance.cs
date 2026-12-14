using TMPro;
using UnityEngine;

public class ShowDistance : MonoBehaviour
{
    public TextMeshProUGUI distance;

    private GameObject gd;
    private GlobalDistance gdd;

    private float dst;

    void Awake()
    {
        gd = GameObject.FindGameObjectWithTag("GlobalAxis");
        gdd = gd.GetComponent<GlobalDistance>();
    }

    void Update()
    {
        if (gdd.distance > 100f)
        {
            gdd.distance = 100f;
        }

        dst = Mathf.Round((100f - gdd.distance) * 10f) / 10f;
        if (dst.ToString().Contains("."))
        {
            distance.text = dst.ToString() + "m";
        }
        else
        {
            distance.text = dst.ToString() + ".0m";
        }
    }
}
