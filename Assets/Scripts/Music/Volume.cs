using UnityEngine;

public class Volume : MonoBehaviour
{
    private AudioSource audioSource;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (gameObject.tag == "Music")
        {
            audioSource.volume = SoundManager.instance.masterVol * SoundManager.instance.musicVol;
        }
        else if (gameObject.tag == "SoundFX")
        {
            audioSource.volume = SoundManager.instance.masterVol * SoundManager.instance.soundVol;
        }
    }
}
