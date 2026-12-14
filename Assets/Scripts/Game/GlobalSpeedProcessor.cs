using UnityEngine;

public class GlobalSpeedProcessor : MonoBehaviour
{
    public float maxSpeed;
    public float acceleration;
    public float speed;

    private float localAcceleration;

    private GameObject gm;
    private GameManager gameManager;

    void Awake()
    {
        gm = GameObject.FindGameObjectWithTag("GameManager");
        gameManager = gm.GetComponent<GameManager>();

        localAcceleration = acceleration;
    }

    void Update()
    {
        if (gameManager.isGame || gameManager.afterGame || gameManager.pause)
        {
            speed += localAcceleration * Time.deltaTime;
            if (speed > maxSpeed)
            {
                localAcceleration = -10f;
            }
            else
            {
                localAcceleration = acceleration;
            }
        }
    }

    public void Blocked(float power, float plus)
    {
        speed = speed * power + plus;
    }
}
