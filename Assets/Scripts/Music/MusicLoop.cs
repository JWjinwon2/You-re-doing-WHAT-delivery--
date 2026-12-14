using UnityEngine;

public class MusicLoop : MonoBehaviour
{
    public AudioClip intro;
    public AudioClip loop;

    void Awake()
    {
        
    }

    void Update()
    {
        
    }

    public void StartMusic()
    {
        StartCoroutine(SoundManager.instance.PlayLoop(intro, loop, transform, SoundManager.instance.masterVol * SoundManager.instance.musicVol));
    }
}
