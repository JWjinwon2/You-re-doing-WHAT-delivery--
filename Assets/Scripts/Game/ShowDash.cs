using System.Collections;
using TMPro;
using UnityEngine;

public class ShowDash : MonoBehaviour
{
    private float time;
    private float second;
    private int realDashCool;
    public bool isDash;
    public bool endDash;

    private TextMeshProUGUI d;

    void Awake()
    {
        time = 0f;
        isDash = false;
        endDash = false;
        realDashCool = 10;

        d = GetComponent<TextMeshProUGUI>();
    }

    void Update()
    {
        if (isDash)
        {
            time = 0f;
            d.color = new Color(d.color.r, d.color.g, d.color.b, 1f);
            second = time;
            realDashCool = 10;
            isDash = false;
        }

        time += Time.deltaTime;

        if (time >= second + 1f)
        {
            second += 1f;
            realDashCool -= 1;
        }

        if (realDashCool == 0)
        {
            realDashCool = 10;
            d.color = new Color(d.color.r, d.color.g, d.color.b, 0f);
            endDash = true;
        }

        d.text = realDashCool.ToString();
    }
}
