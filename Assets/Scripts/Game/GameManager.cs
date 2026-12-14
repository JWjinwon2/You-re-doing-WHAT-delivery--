using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameObject[] countdown;

    public bool beforeGame;
    public bool isGame;
    public bool afterGame;
    public bool pause;

    public GameObject result;
    public GameObject resultCanvas;
    public GameObject txt1;
    public GameObject txt2;
    public GameObject txt3;
    public GameObject bt1;
    public GameObject bt2;

    private float time;
    private float countdownTime;
    private float endTime;

    private TextMeshProUGUI tmp;

    public AudioClip countdown1;
    public AudioClip countdown2;
    public AudioClip end;

    public GameObject gm;
    private GameMusic gameMusic;

    void Awake()
    {
        beforeGame = true;
        isGame = false;
        afterGame = false;
        pause = false;

        time = 0f;
        countdownTime = 0f;
        endTime = 0f;

        result.SetActive(false);
        resultCanvas.SetActive(false);
        txt1.SetActive(false);
        txt2.SetActive(false);
        txt3.SetActive(false);
        bt1.SetActive(false);
        bt2.SetActive(false);

        tmp = txt3.GetComponent<TextMeshProUGUI>();
        tmp.color = new Color(tmp.color.r, tmp.color.g, tmp.color.b, 0f);

        gameMusic = gm.GetComponent<GameMusic>();
    }

    void Update()
    {
        time += Time.deltaTime;

        if (time >= 1f && countdownTime == 0f)
        {
            SoundManager.instance.PlaySoundClip(countdown1, transform, SoundManager.instance.masterVol * SoundManager.instance.soundVol);
            Instantiate(countdown[0]);
            countdownTime += 1f;
        }
        if (time >= 2f && countdownTime == 1f)
        {
            SoundManager.instance.PlaySoundClip(countdown1, transform, SoundManager.instance.masterVol * SoundManager.instance.soundVol);
            Instantiate(countdown[1]);
            countdownTime += 1f;
        }
        if (time >= 3f && countdownTime == 2f)
        {
            SoundManager.instance.PlaySoundClip(countdown1, transform, SoundManager.instance.masterVol * SoundManager.instance.soundVol);
            Instantiate(countdown[2]);
            countdownTime += 1f;
        }
        if (time >= 4f && countdownTime == 3f)
        {
            SoundManager.instance.PlaySoundClip(countdown2, transform, SoundManager.instance.masterVol * SoundManager.instance.soundVol);
            Instantiate(countdown[3]);
            countdownTime += 1f;
            beforeGame = false;
            isGame = true;
        }
        if (time >= 5f &&countdownTime == 4f)
        {
            gameMusic.GameMusicStart();
            countdownTime += 1f;
        }

        if (time >= 2f && afterGame && endTime == 0f)
        {
            SoundManager.instance.PlaySoundClip(end, transform, SoundManager.instance.masterVol * SoundManager.instance.soundVol);
            result.SetActive(true);
            resultCanvas.SetActive(true);
            endTime += 1f;
        }
        if (time >= 3f && afterGame && endTime == 1f)
        {
            SoundManager.instance.PlaySoundClip(end, transform, SoundManager.instance.masterVol * SoundManager.instance.soundVol);
            txt1.SetActive(true);
            endTime += 1f;
        }
        if (time >= 4f && afterGame && endTime == 2f)
        {
            SoundManager.instance.PlaySoundClip(end, transform, SoundManager.instance.masterVol * SoundManager.instance.soundVol);
            txt2.SetActive(true);
            txt3.SetActive(true);
            endTime += 1f;
        }
        if (time >= 5f && afterGame && endTime == 3f)
        {
            SoundManager.instance.PlaySoundClip(end, transform, SoundManager.instance.masterVol * SoundManager.instance.soundVol);
            tmp.color = new Color(tmp.color.r, tmp.color.g, tmp.color.b, 1f);
            endTime += 1f;
        }
        if (time >= 6f && afterGame && endTime == 4f)
        {
            SoundManager.instance.PlaySoundClip(end, transform, SoundManager.instance.masterVol * SoundManager.instance.soundVol);
            bt1.SetActive(true);
            bt2.SetActive(true);
            endTime += 1f;
        }

        if (isGame && Input.GetKeyDown(KeyCode.Escape))
        {
            Paused();
        }
    }

    public void EndGame()
    {
        isGame = false;
        afterGame = true;
        time = 0f;
    }

    public void Paused()
    {
        isGame = false;
        pause = true;
    }
}
