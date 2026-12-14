using UnityEngine;

public class ObstacleBehavior : MonoBehaviour
{
    public float minStartY;
    public float maxStartY;
    public float minSpeedX;
    public float maxSpeedX;
    public float z;

    private float localSpeed;

    private GameObject sp;
    private GlobalSpeedProcessor speedProcessor;

    private Rigidbody2D rb;

    private GameObject gm;
    private GameManager gameManager;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        Vector3 pos = transform.position;
        pos.y = Random.Range(minStartY, maxStartY);
        pos.z = z;
        transform.position = pos;

        localSpeed = Random.Range(minSpeedX, maxSpeedX);

        sp = GameObject.FindGameObjectWithTag("SpeedController");
        speedProcessor = sp.GetComponent<GlobalSpeedProcessor>();

        gm = GameObject.FindGameObjectWithTag("GameManager");
        gameManager = gm.GetComponent<GameManager>();
    }

    void FixedUpdate()
    {
        if (gameManager.isGame || gameManager.afterGame || gameManager.pause)
        {
            rb.linearVelocity = new Vector2(-1 * speedProcessor.speed - localSpeed, rb.linearVelocityY);

            if (transform.position.x < -40)
            {
                Destroy(rb.gameObject);
            }
        }
    }
}
