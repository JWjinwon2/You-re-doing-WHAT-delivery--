using TMPro;
using UnityEngine;

public class ShowDrop : MonoBehaviour
{
    public TextMeshProUGUI drop;
    
    void Awake()
    {
        drop.color = new Color(drop.color.r, drop.color.g, drop.color.b, 0f);
    }

    
    void Update()
    {
        if (drop.color.a > 0f)
        {
            drop.color = new Color(drop.color.r, drop.color.g, drop.color.b, drop.color.a - (Time.deltaTime / 2f));
        }
    }

    public void Show()
    {
        drop.color = new Color(drop.color.r, drop.color.g, drop.color.b, 1f);
    }
}
