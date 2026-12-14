using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    public GameObject bc;

    private SpriteRenderer sr;

    private bool isClicked;
    private float time;

    public AudioClip on;
    public AudioClip click;

    private bool soundOn;

    void Awake()
    {
        sr = bc.GetComponent<SpriteRenderer>();

        isClicked = false;
        time = 0f;
        soundOn = false;
    }

    void Update()
    {
        time += Time.deltaTime;

        Vector2 pos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        RaycastHit2D onButton = Physics2D.Raycast(pos, Vector2.zero);

        if (onButton.collider == null)
        {
            transform.localScale = new Vector3(1f, 1f, 1f);
            soundOn = false;
        }

        if (onButton.collider != null)
        {
            if (gameObject == onButton.collider.gameObject)
            {
                transform.localScale = new Vector3(1.05f, 1.05f, 1f);
                if (!soundOn)
                {
                    SoundManager.instance.PlaySoundClip(on, transform, SoundManager.instance.masterVol * SoundManager.instance.soundVol);
                    soundOn = true;
                }
            }
            else
            {
                transform.localScale = new Vector3(1f, 1f, 1f);
                soundOn = false;
            }
        }

        if (Input.GetMouseButtonDown(0))
        {
            if (onButton.collider != null)
            {
                if (gameObject == onButton.collider.gameObject)
                {
                    SoundManager.instance.PlaySoundClip(click, transform, SoundManager.instance.masterVol * SoundManager.instance.soundVol);
                    isClicked = true;
                    time = 0f;
                }
            }
        }

        if (isClicked)
        {
            if (sr.color.a < 1f)
            {
                sr.color = new Color(sr.color.r, sr.color.g, sr.color.b, sr.color.a + 0.01f);
            }
            else
            {
                if (time >= 1f)
                {
                    SceneManager.LoadScene("Main");
                }
            }
        }
    }
}
