using System.Collections;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Experimental.GlobalIllumination;

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;

    public float masterVol;
    public float musicVol;
    public float soundVol;

    private AudioSource soundfx;
    private AudioSource music;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(this);
        }
        else
        {
            Destroy(this);
        }

        soundfx = GameObject.FindGameObjectWithTag("SoundFX").GetComponent<AudioSource>();
        music = GameObject.FindGameObjectWithTag("Music").GetComponent<AudioSource>();
    }

    void Update()
    {
        if (soundfx == null)
        {
            soundfx = GameObject.FindGameObjectWithTag("SoundFX").GetComponent<AudioSource>();
        }
        if (music == null)
        {
            music = GameObject.FindGameObjectWithTag("Music").GetComponent<AudioSource>();
        }
    }

    public async Task PlaySoundClip(AudioClip ac, Transform spawn, float volume)
    {
        AudioSource audiosource = Instantiate(soundfx, spawn.position, Quaternion.identity);

        audiosource.clip = ac;
        audiosource.volume = volume;
        audiosource.Play();

        float cliplength = audiosource.clip.length;

        Destroy(audiosource.gameObject, cliplength);
    }

    public IEnumerator PlayLoop(AudioClip intro, AudioClip loop, Transform spawn, float volume)
    {
        AudioSource audiosource = Instantiate(music, spawn.position, Quaternion.identity);

        audiosource.clip = intro;
        audiosource.volume = volume;
        audiosource.loop = false;
        audiosource.Play();

        float cliplength = audiosource.clip.length;

        yield return new WaitForSeconds(cliplength);

        audiosource.clip = loop;
        audiosource.loop = true;
        audiosource.Play();
    }

    public void SetMasterVolume(float level)
    {
        masterVol = level;
    }

    public void SetMusicVolume(float level)
    {
        musicVol = level;
    }

    public void SetSoundVolume(float level)
    {
        soundVol = level;
    }
}
