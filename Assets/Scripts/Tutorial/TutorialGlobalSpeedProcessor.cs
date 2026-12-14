using UnityEngine;

public class TutorialGlobalSpeedProcessor : MonoBehaviour
{
    public float maxSpeed;
    public float acceleration;
    public float speed;

    private float localAcceleration;

    private GameObject gm;
    private TutorialGameManager gameManager;

    void Awake()
    {
        gm = GameObject.FindGameObjectWithTag("GameManager");
        gameManager = gm.GetComponent<TutorialGameManager>();

        localAcceleration = acceleration;
    }

    void Update()
    {
        if (gameManager.isTutorial)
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
