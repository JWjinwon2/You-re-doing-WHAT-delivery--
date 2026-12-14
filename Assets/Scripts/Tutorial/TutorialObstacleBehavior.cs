using UnityEngine;

public class TutorialObstacleBehavior : MonoBehaviour
{
    public float minStartY;
    public float maxStartY;
    public float minSpeedX;
    public float maxSpeedX;
    public float z;

    private float localSpeed;

    private GameObject sp;
    private TutorialGlobalSpeedProcessor speedProcessor;

    private Rigidbody2D rb;

    private GameObject gm;
    private TutorialGameManager gameManager;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        Vector3 pos = transform.position;
        pos.y = Random.Range(minStartY, maxStartY);
        pos.z = z;
        transform.position = pos;

        localSpeed = Random.Range(minSpeedX, maxSpeedX);

        sp = GameObject.FindGameObjectWithTag("SpeedController");
        speedProcessor = sp.GetComponent<TutorialGlobalSpeedProcessor>();

        gm = GameObject.FindGameObjectWithTag("GameManager");
        gameManager = gm.GetComponent<TutorialGameManager>();
    }

    void FixedUpdate()
    {
        if (gameManager.isTutorial)
        {
            rb.linearVelocity = new Vector2(-1 * speedProcessor.speed - localSpeed, rb.linearVelocityY);

            if (transform.position.x < -40)
            {
                Destroy(rb.gameObject);
            }
        }
    }
}
