using UnityEngine;
using UnityEngine.SceneManagement;

public class Rating : MonoBehaviour
{
    public GameObject drewRating;
    public Sprite[] ratingStars;
    public float rating;

    private SpriteRenderer dr;

    private GameObject gm;
    private GameManager gameManager;

    void Awake()
    {
        rating = 3f;

        dr = drewRating.GetComponent<SpriteRenderer>();

        gm = GameObject.FindGameObjectWithTag("GameManager");
        gameManager = gm.GetComponent<GameManager>();
    }

    void Update()
    {
        DrawRating();
        if (rating < 2.0f && gameManager.isGame)
        {
            ExitGame();
        }
    }

    public void ChangeRating(float change)
    {
        rating += change;
        if (rating > 5f)
        {
            rating = 5f;
        }
        else if (rating < 0f)
        {
            rating = 0f;
        }
    }

    private void DrawRating()
    {
        if (rating > 4.75f)
        {
            dr.sprite = ratingStars[0];
        }
        else if (rating > 4.25f)
        {
            dr.sprite = ratingStars[1];
        }
        else if (rating > 3.75f)
        {
            dr.sprite = ratingStars[2];
        }
        else if (rating > 3.25f)
        {
            dr.sprite = ratingStars[3];
        }
        else if (rating > 2.75f)
        {
            dr.sprite = ratingStars[4];
        }
        else if (rating > 2.25f)
        {
            dr.sprite = ratingStars[5];
        }
        else if (rating > 1.75f)
        {
            dr.sprite = ratingStars[6];
        }
        else if (rating > 1.25f)
        {
            dr.sprite = ratingStars[7];
        }
        else if (rating > 0.75f)
        {
            dr.sprite = ratingStars[8];
        }
        else if (rating > 0.25f)
        {
            dr.sprite = ratingStars[9];
        }
        else
        {
            dr.sprite = ratingStars[10];
        }
    }

    public void ExitGame()
    {
        gameManager.EndGame();
    }
}
