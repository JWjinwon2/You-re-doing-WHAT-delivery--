using TMPro;
using UnityEngine;

public class ShowDelete : MonoBehaviour
{
    private float time;
    private float second;
    private int realDeleteCool;
    public bool isDelete;
    public bool endDelete;
    public bool dontSpawn;

    private TextMeshProUGUI d;

    void Awake()
    {
        time = 0f;
        isDelete = false;
        endDelete = false;
        realDeleteCool = 50;
        dontSpawn = false;

        d = GetComponent<TextMeshProUGUI>();
    }

    void Update()
    {
        if (isDelete)
        {
            time = 0f;
            d.color = new Color(d.color.r, d.color.g, d.color.b, 1f);
            second = time;
            realDeleteCool = 50;
            isDelete = false;
            dontSpawn = true;
        }

        time += Time.deltaTime;

        if (time >= second + 1f)
        {
            second += 1f;
            realDeleteCool -= 1;
        }

        if (realDeleteCool == 45)
        {
            dontSpawn = false;
        }

        if (realDeleteCool == 0)
        {
            realDeleteCool = 50;
            d.color = new Color(d.color.r, d.color.g, d.color.b, 0f);
            endDelete = true;
        }

        d.text = realDeleteCool.ToString();
    }
}
