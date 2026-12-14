using UnityEngine;

public class BackgroundBehavior : MonoBehaviour
{
    public float y;
    public float z;
    public float speed;

    private GameObject sp;
    private GlobalSpeedProcessor speedProcessor;

    private Rigidbody2D rb;

    private GameObject gm;
    private GameManager gameManager;

    void Awake()
    {
        Vector3 pos = transform.position;
        pos.y = y;
        pos.z = z;

        transform.position = pos;

        rb = GetComponent<Rigidbody2D>();

        sp = GameObject.FindGameObjectWithTag("SpeedController");
        speedProcessor = sp.GetComponent<GlobalSpeedProcessor>();

        gm = GameObject.FindGameObjectWithTag("GameManager");
        gameManager = gm.GetComponent<GameManager>();
    }

    void FixedUpdate()
    {
        if (gameManager.isGame || gameManager.afterGame || gameManager.pause)
        {
            rb.linearVelocity = new Vector2(-1 * speedProcessor.speed * speed, rb.linearVelocityY);

            if (transform.position.x < -32f)
            {
                Destroy(rb.gameObject);
            }
        }
    }
}
