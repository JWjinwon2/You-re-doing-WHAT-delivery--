using UnityEngine;

public class Exit : MonoBehaviour
{
    void Awake()
    {
        
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector2 pos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

            RaycastHit2D onButton = Physics2D.Raycast(pos, Vector2.zero);

            if (onButton.collider != null)
            {
                if (gameObject == onButton.collider.gameObject)
                {
                    Application.Quit();
                }
            }
        }
    }
}
