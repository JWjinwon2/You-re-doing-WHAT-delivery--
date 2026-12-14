using System.Collections.Generic;
using UnityEngine;

public class TutorialGlobalDistance : MonoBehaviour
{
    public float distance;
    public int score;
    public float time;
    public GameObject[] ratingChanges;
    public GameObject t;

    private Rigidbody2D rb;
    private GameObject sp;
    private TutorialGlobalSpeedProcessor speedProcessor;
    private GameObject dm;
    private TutorialDeliveryBehavior deliveryBehavior;
    private TutorialNextDelivery nextDelivery;
    private GameObject r;
    private TutorialRating rr;
    private float lastR;
    private int streak;

    private float extra;
    private bool fail;
    private float ratingChange;

    private GameObject gm;
    private TutorialGameManager gameManager;

    public AudioClip success;
    public AudioClip done;

    void Awake()
    {
        score = 0;
        streak = 0;

        rb = GetComponent<Rigidbody2D>();

        sp = GameObject.FindGameObjectWithTag("SpeedController");
        speedProcessor = sp.GetComponent<TutorialGlobalSpeedProcessor>();

        dm = GameObject.FindGameObjectWithTag("DeliveryController");
        deliveryBehavior = dm.GetComponent<TutorialDeliveryBehavior>();
        nextDelivery = dm.GetComponent<TutorialNextDelivery>();

        r = GameObject.FindGameObjectWithTag("RatingController");
        rr = r.GetComponent<TutorialRating>();

        gm = GameObject.FindGameObjectWithTag("GameManager");
        gameManager = gm.GetComponent<TutorialGameManager>();
    }

    void Update()
    {
        if (gameManager.isHome)
        {
            time += Time.deltaTime;

            rb.linearVelocity = new Vector2(speedProcessor.speed, rb.linearVelocityY);

            distance = transform.position.x;

            if (distance >= 100)
            {
                ratingChange = 0f;
                lastR = rr.rating;
                if (time <= 10f)
                {
                    extra = 1.5f;
                    ratingChange += 0.2f;

                    GameObject rat = Instantiate(ratingChanges[0], t.transform);
                    ShowRatingChange src = rat.GetComponent<ShowRatingChange>();

                    src.Move(0, -0.2f);
                }
                else if (time <= 12f)
                {
                    extra = 1f;
                    ratingChange -= 0.2f;

                    GameObject rat = Instantiate(ratingChanges[3], t.transform);
                    ShowRatingChange src = rat.GetComponent<ShowRatingChange>();

                    src.Move(0, -0.2f);
                }
                else if (time <= 15f)
                {
                    extra = 0.8f;
                    ratingChange -= 0.5f;

                    GameObject rat = Instantiate(ratingChanges[4], t.transform);
                    ShowRatingChange src = rat.GetComponent<ShowRatingChange>();

                    src.Move(0, -0.2f);
                }
                else
                {
                    extra = 0.5f;
                    ratingChange -= 1f;

                    GameObject rat = Instantiate(ratingChanges[5], t.transform);
                    ShowRatingChange src = rat.GetComponent<ShowRatingChange>();

                    src.Move(0, -0.2f);
                }

                if (lastR >= 4f)
                {
                    extra *= 1.5f;
                }

                Reset();
            }
        }
    }

    void Reset()
    {
        List<bool> list = new List<bool>();

        for (int i = 0; i < deliveryBehavior.isEnabled.Count; i++)
        {
            if (nextDelivery.deliveryList.Contains(i))
            {
                list.Add(true);
            }
            else
            {
                list.Add(false);
            }
        }

        fail = false;
        for (int i = 0; i < deliveryBehavior.isEnabled.Count; i++)
        {
            if (list[i] == deliveryBehavior.isEnabled[i] && deliveryBehavior.isEnabled[i] == true)
            {
                score += (int)(extra * 10f);
                ratingChange += 0.1f;

                GameObject rat = Instantiate(ratingChanges[1], deliveryBehavior.buttons[i].transform);
                ShowRatingChange src = rat.GetComponent<ShowRatingChange>();

                src.Move(0, 0.1f);
            }
            else if (list[i] != deliveryBehavior.isEnabled[i] && deliveryBehavior.isEnabled[i] == true)
            {
                if (lastR >= 4f)
                {
                    ratingChange -= 0.2f;

                    GameObject rat = Instantiate(ratingChanges[3], deliveryBehavior.buttons[i].transform);
                    ShowRatingChange src = rat.GetComponent<ShowRatingChange>();

                    src.Move(0, 0.1f);
                }
                else
                {
                    ratingChange -= 0.1f;

                    GameObject rat = Instantiate(ratingChanges[2], deliveryBehavior.buttons[i].transform);
                    ShowRatingChange src = rat.GetComponent<ShowRatingChange>();

                    src.Move(0, 0.1f);
                }
                fail = true;
            }
            else if (list[i] != deliveryBehavior.isEnabled[i] && deliveryBehavior.isEnabled[i] == false)
            {
                if (lastR >= 4f)
                {
                    ratingChange -= 0.5f;

                    GameObject rat = Instantiate(ratingChanges[4], deliveryBehavior.buttons[i].transform);
                    ShowRatingChange src = rat.GetComponent<ShowRatingChange>();

                    src.Move(0, 0.1f);
                }
                else
                {
                    ratingChange -= 0.2f;

                    GameObject rat = Instantiate(ratingChanges[3], deliveryBehavior.buttons[i].transform);
                    ShowRatingChange src = rat.GetComponent<ShowRatingChange>();

                    src.Move(0, 0.1f);
                }
                fail = true;
            }
        }

        if (!fail)
        {
            SoundManager.instance.PlaySoundClip(success, transform, SoundManager.instance.masterVol * SoundManager.instance.soundVol);

            streak += 1;
            score += 90 + streak * 10;
        }
        else
        {
            streak = 0;
            SoundManager.instance.PlaySoundClip(done, transform, SoundManager.instance.masterVol * SoundManager.instance.soundVol);
        }

        rr.ChangeRating(ratingChange);
        nextDelivery.needNext = true;
        transform.position = Vector3.zero;
        time = 0f;

        for (int i = 0; i < deliveryBehavior.isEnabled.Count; i++)
        {
            deliveryBehavior.isEnabled[i] = false;
        }
        deliveryBehavior.ChangeSlots();
    }
}
