using UnityEngine;

public class SettingsManager : MonoBehaviour
{
    public GameObject startBt;
    public GameObject howtoplayBt;
    public GameObject settingsBt;

    void Awake()
    {

    }

    void Update()
    {
        
    }

    public void SettingsOn()
    {
        startBt.GetComponent<TryAgain>().enabled = false;
        settingsBt.GetComponent<Settings>().enabled = false;
    }

    public void SettingsOff()
    {
        startBt.GetComponent<TryAgain>().enabled = true;
        settingsBt.GetComponent<Settings>().enabled = true;
    }
}
