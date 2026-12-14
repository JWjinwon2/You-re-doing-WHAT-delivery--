using UnityEngine;

public class HouseBehavior : MonoBehaviour
{
    public float z;

    private GameObject sp;
    private GlobalSpeedProcessor speedProcessor;

    private Rigidbody2D rb;

    private GameObject gm;
    private GameManager gameManager;

    void Awake()
    {
        Vector3 pos = transform.position;
        pos.y = Random.Range(-0.51f, -1.2f);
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
            rb.linearVelocity = new Vector2(-1 * speedProcessor.speed, rb.linearVelocityY);

            if (transform.position.x < -90f)
            {
                Destroy(rb.gameObject);
            }
        }
    }
}
