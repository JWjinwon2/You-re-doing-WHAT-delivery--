using UnityEngine;
using UnityEngine.SceneManagement;

public class Settings : MonoBehaviour
{
    public GameObject setting;
    public GameObject settingCanvas;

    private bool isClicked;

    public AudioClip on;
    public AudioClip click;

    private bool soundOn;

    private GameObject sm;
    private SettingsManager settingsManager;

    void Awake()
    {
        setting.SetActive(false);
        settingCanvas.SetActive(false);

        isClicked = false;
        soundOn = false;

        sm = GameObject.FindGameObjectWithTag("SettingsManager");
        settingsManager = sm.GetComponent<SettingsManager>();
    }

    void Update()
    {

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
                }
            }
        }

        if (isClicked)
        {
            setting.SetActive(true);
            settingCanvas.SetActive(true);
            isClicked = false;
            settingsManager.SettingsOn();
        }
    }
}
