using UnityEngine;

public class TutorialGameManager : MonoBehaviour
{
    public GameObject[] countdown;

    private float time;
    private float countdownTime;

    public AudioClip countdown1;
    public AudioClip countdown2;

    public bool beforeTutorial;
    public bool isTutorial;
    public bool isJump;
    public bool isButton;
    public bool isObstacle;
    public bool isBalloon;
    public bool isBird;
    public bool isCone;
    public bool isBarricadeCar;
    public bool isA;
    public bool isS;
    public bool isHome;
    public bool endPlay;

    void Awake()
    {
        beforeTutorial = true;
        isTutorial = false;
        isJump = false;
        isButton = false;
        isObstacle = false;
        isBalloon = false;
        isBird = false;
        isCone = false;
        isBarricadeCar = false;
        isA = false;
        isS = false;
        isHome = false;
        endPlay = false;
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
            beforeTutorial = false;
            isTutorial = true;
        }
        if (time >= 5f && countdownTime == 4f)
        {
            countdownTime += 1f;
        }
    }
}
