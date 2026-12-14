using UnityEngine;

public class TutorialHouseBehavior : MonoBehaviour
{
    public float z;

    private GameObject sp;
    private TutorialGlobalSpeedProcessor speedProcessor;

    private Rigidbody2D rb;

    private GameObject gm;
    private TutorialGameManager gameManager;

    void Awake()
    {
        Vector3 pos = transform.position;
        pos.y = Random.Range(-0.51f, -1.2f);
        pos.z = z;

        transform.position = pos;

        rb = GetComponent<Rigidbody2D>();

        sp = GameObject.FindGameObjectWithTag("SpeedController");
        speedProcessor = sp.GetComponent<TutorialGlobalSpeedProcessor>();

        gm = GameObject.FindGameObjectWithTag("GameManager");
        gameManager = gm.GetComponent<TutorialGameManager>();
    }

    void FixedUpdate()
    {
        if (gameManager.isTutorial)
        {
            rb.linearVelocity = new Vector2(-1 * speedProcessor.speed, rb.linearVelocityY);

            if (transform.position.x < -30f)
            {
                Destroy(rb.gameObject);
            }
        }
    }
}
