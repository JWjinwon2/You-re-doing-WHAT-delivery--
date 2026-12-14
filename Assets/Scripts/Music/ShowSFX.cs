using TMPro;
using UnityEngine;

public class ShowSFX : MonoBehaviour
{
    private TextMeshProUGUI tmp;
    private GameObject sm;
    private SoundManager soundManager;

    void Awake()
    {
        tmp = GetComponent<TextMeshProUGUI>();

        sm = GameObject.FindGameObjectWithTag("SoundManager");
        soundManager = sm.GetComponent<SoundManager>();
    }

    void Update()
    {
        tmp.text = ((int)(soundManager.soundVol * 100)).ToString();
    }
}
