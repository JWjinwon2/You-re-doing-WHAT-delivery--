using TMPro;
using UnityEngine;

public class ShowTime : MonoBehaviour
{
    public TextMeshProUGUI time;

    private GameObject db;
    private GlobalDistance gd;

    void Awake()
    {
        db = GameObject.FindGameObjectWithTag("GlobalAxis");
        gd = db.GetComponent<GlobalDistance>();
    }

    
    void Update()
    {
        time.text = (Mathf.Round(gd.time * 10f) / 10f).ToString();

        if (!time.text.Contains("."))
        {
            time.text += ".0";
        }

        if (gd.time <= 10f)
        {
            time.color = Color.green;
        }
        else if (gd.time <= 12f)
        {
            time.color= Color.yellow;
        }
        else if (gd.time <= 15f)
        {
            time.color = Color.orange;
        }
        else
        {
            time.color = Color.red;
        }
    }
}
