using System.Collections.Generic;
using System.Net.Http.Headers;
using TMPro;
using Unity.Collections;
using UnityEngine;

public class TutorialPlayerBehavior : MonoBehaviour
{
    public float jumpForce;
    public float jumpBuffer;
    public float coyoteBuffer;
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private BoxCollider2D bc;
    private float bufferCounter;
    private float coyoteCounter;
    private bool needPush = false;
    public float doubleJump;
    public bool dashable;
    public bool deleteable;

    private GameObject speed;
    private TutorialGlobalSpeedProcessor speedProcessor;

    private GameObject delivery;
    private TutorialDeliveryBehavior deliveryBehavior;

    public TextMeshProUGUI dashC;
    public TextMeshProUGUI deleteC;

    public GameObject dashI;
    public GameObject deleteI;

    private ShowDash sda;
    private SpriteRenderer dashR;

    private ShowDelete sde;
    private SpriteRenderer deleteR;

    private GameObject gm;
    private TutorialGameManager gameManager;

    public AudioClip jump;
    public AudioClip balloon;
    public AudioClip bird;
    public AudioClip cone;
    public AudioClip crash;
    public AudioClip a;
    public AudioClip s;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        bc = GetComponent<BoxCollider2D>();

        speed = GameObject.FindGameObjectWithTag("SpeedController");
        speedProcessor = speed.GetComponent<TutorialGlobalSpeedProcessor>();

        delivery = GameObject.FindGameObjectWithTag("DeliveryController");
        deliveryBehavior = delivery.GetComponent<TutorialDeliveryBehavior>();

        sda = dashC.GetComponent<ShowDash>();
        dashR = dashI.GetComponent<SpriteRenderer>();

        sde = deleteC.GetComponent<ShowDelete>();
        deleteR = deleteI.GetComponent<SpriteRenderer>();

        dashable = true;
        deleteable = true;

        gm = GameObject.FindGameObjectWithTag("GameManager");
        gameManager = gm.GetComponent<TutorialGameManager>();
    }

    void Update()
    {
        if (gameManager.isTutorial)
        {
            BackHitter();
            HitSomething();
            HeadHitter();

            if (isGrounded())
            {
                coyoteCounter = coyoteBuffer;
                doubleJump = 0;
            }
            else
            {
                coyoteCounter -= Time.deltaTime;
                if (coyoteCounter < 0f && doubleJump == 0)
                {
                    doubleJump = 1;
                }
            }

            if (Input.GetKeyDown(KeyCode.Space) && gameManager.isJump)
            {
                if (!isGrounded())
                {
                    bufferCounter = jumpBuffer;
                    if (doubleJump == 0)
                    {
                        if (coyoteCounter > 0f && rb.linearVelocityY <= 0)
                        {
                            SoundManager.instance.PlaySoundClip(jump, transform, SoundManager.instance.masterVol * SoundManager.instance.soundVol);
                            rb.linearVelocity = new Vector2(rb.linearVelocityX, jumpForce);
                            coyoteCounter = 0f;
                            doubleJump += 1;
                        }
                    }
                    else if (doubleJump == 1)
                    {
                        SoundManager.instance.PlaySoundClip(jump, transform, SoundManager.instance.masterVol * SoundManager.instance.soundVol);
                        rb.linearVelocity = new Vector2(rb.linearVelocityX, jumpForce);
                        doubleJump += 1;
                    }
                }
                else
                {
                    SoundManager.instance.PlaySoundClip(jump, transform, SoundManager.instance.masterVol * SoundManager.instance.soundVol);
                    rb.linearVelocity = new Vector2(rb.linearVelocityX, jumpForce);
                    coyoteCounter = 0f;
                }
            }
            else
            {
                bufferCounter -= Time.deltaTime;
            }

            if (isGrounded() && bufferCounter > 0f)
            {
                SoundManager.instance.PlaySoundClip(jump, transform, SoundManager.instance.masterVol * SoundManager.instance.soundVol);
                rb.linearVelocity = new Vector2(rb.linearVelocityX, jumpForce);
                bufferCounter = 0f;
                coyoteCounter = 0f;
                doubleJump = 1;
            }

            if (Input.GetKeyDown(KeyCode.A) && dashable && gameManager.isA)
            {
                SoundManager.instance.PlaySoundClip(a, transform, SoundManager.instance.masterVol * SoundManager.instance.soundVol);
                if (speedProcessor.speed < 0)
                {
                    speedProcessor.Blocked(0f, 8f);
                }
                else
                {
                    speedProcessor.Blocked(1f, 8f);
                }

                dashable = false;

                DashCool();
            }

            if (sda.endDash)
            {
                dashable = true;
                dashR.color = Color.white;
                sda.endDash = false;
            }

            if (Input.GetKeyDown(KeyCode.S) && deleteable && gameManager.isS)
            {
                SoundManager.instance.PlaySoundClip(s, transform, SoundManager.instance.masterVol * SoundManager.instance.soundVol);

                GameObject[] balloons = GameObject.FindGameObjectsWithTag("Balloon");
                GameObject[] barricades = GameObject.FindGameObjectsWithTag("Barricade");
                GameObject[] birds = GameObject.FindGameObjectsWithTag("Bird");
                GameObject[] cars = GameObject.FindGameObjectsWithTag("Car");
                GameObject[] cones = GameObject.FindGameObjectsWithTag("Cone");

                foreach (GameObject o in balloons)
                {
                    Destroy(o);
                }
                foreach (GameObject o in barricades)
                {
                    Destroy(o);
                }
                foreach (GameObject o in birds)
                {
                    Destroy(o);
                }
                foreach (GameObject o in cars)
                {
                    Destroy(o);
                }
                foreach (GameObject o in cones)
                {
                    Destroy(o);
                }

                deleteable = false;

                DeleteCool();
            }

            if (sde.endDelete)
            {
                deleteable = true;
                deleteR.color = Color.white;
                sde.endDelete = false;
            }
        }
    }

    private bool isGrounded()
    {
        RaycastHit2D down = Physics2D.BoxCast(bc.bounds.center, new Vector2(bc.bounds.size.x, bc.bounds.size.y - 0.16f), 0, Vector2.down, 0.1f, groundLayer);
        if (down.collider != null)
        {
            if (down.collider.tag == "Bird")
            {
                SoundManager.instance.PlaySoundClip(bird, transform, SoundManager.instance.masterVol * SoundManager.instance.soundVol);
                down.collider.enabled = false;
                Destroy(down.collider.gameObject);
                rb.linearVelocity = new Vector2(rb.linearVelocityX, 1f);
            }
            else if (down.collider.tag == "Balloon")
            {
                SoundManager.instance.PlaySoundClip(balloon, transform, SoundManager.instance.masterVol * SoundManager.instance.soundVol);
                down.collider.enabled = false;
                Destroy(down.collider.gameObject);
                rb.linearVelocity = new Vector2(rb.linearVelocityX, 10f);
            }
            else if (down.collider.tag == "Cone")
            {
                SoundManager.instance.PlaySoundClip(cone, transform, SoundManager.instance.masterVol * SoundManager.instance.soundVol);
                down.collider.enabled = false;
                Destroy(down.collider.gameObject);
                rb.linearVelocity = new Vector2(rb.linearVelocityX, 1f);
            }

            return true;
        }
        else
        {
            return false;
        }
    }

    void HeadHitter()
    {
        RaycastHit2D up = Physics2D.BoxCast(bc.bounds.center, new Vector2(bc.bounds.size.x, bc.bounds.size.y - 0.16f), 0, Vector2.up, 0.1f, groundLayer);
        if (up.collider != null)
        {
            if (up.collider.tag == "Bird")
            {
                SoundManager.instance.PlaySoundClip(bird, transform, SoundManager.instance.masterVol * SoundManager.instance.soundVol);
                up.collider.enabled = false;
                Destroy(up.collider.gameObject);
                rb.linearVelocity = new Vector2(rb.linearVelocityX, -1f);
            }
            else if (up.collider.tag == "Balloon")
            {
                SoundManager.instance.PlaySoundClip(balloon, transform, SoundManager.instance.masterVol * SoundManager.instance.soundVol);
                up.collider.enabled = false;
                Destroy(up.collider.gameObject);
                rb.linearVelocity = new Vector2(rb.linearVelocityX, -5f);
            }
        }
    }

    void BackHitter()
    {
        RaycastHit2D left = Physics2D.BoxCast(bc.bounds.center, new Vector2(bc.bounds.size.x - 0.16f, bc.bounds.size.y), 0, Vector2.left, 0.1f, groundLayer);
        if (left.collider != null)
        {
            if (speedProcessor.speed < 0)
            {
                if (left.collider.tag == "Balloon")
                {
                    SoundManager.instance.PlaySoundClip(balloon, transform, SoundManager.instance.masterVol * SoundManager.instance.soundVol);
                    left.collider.enabled = false;
                    Destroy(left.collider.gameObject);
                    speedProcessor.Blocked(-0.5f, 4f);
                }
                else if (left.collider.tag == "Bird")
                {
                    if (speedProcessor.speed < -0.2f)
                    {
                        SoundManager.instance.PlaySoundClip(bird, transform, SoundManager.instance.masterVol * SoundManager.instance.soundVol);
                    }
                    speedProcessor.Blocked(-0.1f, 0f);
                }
                else
                {
                    if (speedProcessor.speed < -0.2f)
                    {
                        SoundManager.instance.PlaySoundClip(crash, transform, SoundManager.instance.masterVol * SoundManager.instance.soundVol);
                    }
                    speedProcessor.Blocked(-0.1f, 0f);
                }
            }
        }
    }

    void HitSomething()
    {
        RaycastHit2D right = Physics2D.BoxCast(bc.bounds.center, new Vector2(bc.bounds.size.x - 0.16f, bc.bounds.size.y), 0, Vector2.right, 0.1f, groundLayer);
        needPush = right.collider != null && right.normal.x < -0.7f;
        if (needPush)
        {
            if (speedProcessor.speed > 8f)
            {
                deliveryBehavior.LoseOneItem();
            }

            if (right.collider.tag == "Car" && speedProcessor.speed > 0)
            {
                if (speedProcessor.speed > 0.5f)
                {
                    SoundManager.instance.PlaySoundClip(crash, transform, SoundManager.instance.masterVol * SoundManager.instance.soundVol);
                }
                speedProcessor.Blocked(-0.25f, 0f);
                needPush = false;
            }
            else if (right.collider.tag == "Cone" && speedProcessor.speed > 0)
            {
                if (speedProcessor.speed > 0.5f)
                {
                    SoundManager.instance.PlaySoundClip(crash, transform, SoundManager.instance.masterVol * SoundManager.instance.soundVol);
                }
                speedProcessor.Blocked(-0.1f, 0f);
                needPush = false;
            }
            else if (right.collider.tag == "Barricade" && speedProcessor.speed > 0)
            {
                if (speedProcessor.speed > 0.5f)
                {
                    SoundManager.instance.PlaySoundClip(crash, transform, SoundManager.instance.masterVol * SoundManager.instance.soundVol);
                }
                speedProcessor.Blocked(-0.1f, 0f);
                needPush = false;
            }
            else if (right.collider.tag == "Bird" && speedProcessor.speed > 0)
            {
                SoundManager.instance.PlaySoundClip(bird, transform, SoundManager.instance.masterVol * SoundManager.instance.soundVol);
                speedProcessor.Blocked(-0.25f, -2f);
                needPush = false;
                Destroy(right.collider.gameObject);
            }
            else if (right.collider.tag == "Bird" && speedProcessor.speed < 0)
            {
                SoundManager.instance.PlaySoundClip(bird, transform, SoundManager.instance.masterVol * SoundManager.instance.soundVol);
                speedProcessor.Blocked(0.25f, -2f);
                needPush = false;
                Destroy(right.collider.gameObject);
            }
            else if (right.collider.tag == "Balloon" && speedProcessor.speed > 0)
            {
                SoundManager.instance.PlaySoundClip(balloon, transform, SoundManager.instance.masterVol * SoundManager.instance.soundVol);
                speedProcessor.Blocked(-0.5f, -4f);
                needPush = false;
                Destroy(right.collider.gameObject);
            }
            else if (right.collider.tag == "Balloon" && speedProcessor.speed < 0)
            {
                SoundManager.instance.PlaySoundClip(balloon, transform, SoundManager.instance.masterVol * SoundManager.instance.soundVol);
                speedProcessor.Blocked(0.5f, -4f);
                needPush = false;
                Destroy(right.collider.gameObject);
            }
        }
    }

    public void DashCool()
    {
        sda.isDash = true;
        dashR.color = Color.gray;
    }

    public void DeleteCool()
    {
        sde.isDelete = true;
        deleteR.color = Color.gray;
    }
}
