using UnityEngine;

public class SettingsManager : MonoBehaviour
{
    public GameObject startBt;
    public GameObject howtoplayBt;
    public GameObject settingsBt;

    private GameObject sm;
    private SoundManager soundManager;

    void Awake()
    {
        sm = GameObject.FindGameObjectWithTag("SoundManager");
        soundManager = sm.GetComponent<SoundManager>();
    }

    void Update()
    {
        
    }

    public void SettingsOn()
    {
        startBt.GetComponent<TryAgain>().enabled = false;
        howtoplayBt.GetComponent<HowToPlay>().enabled = false;
        settingsBt.GetComponent<Settings>().enabled = false;
    }

    public void SettingsOff()
    {
        startBt.GetComponent<TryAgain>().enabled = true;
        howtoplayBt.GetComponent<HowToPlay>().enabled = true;
        settingsBt.GetComponent<Settings>().enabled = true;
    }

    public void SetMasterVolume(float level)
    {
        soundManager.masterVol = level;
    }

    public void SetMusicVolume(float level)
    {
        soundManager.musicVol = level;
    }

    public void SetSoundVolume(float level)
    {
        soundManager.soundVol = level;
    }
}
