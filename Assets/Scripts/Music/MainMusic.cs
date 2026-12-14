using UnityEngine;

public class MainMusic : MonoBehaviour
{
    private MusicLoop musicLoop;
    private float time;
    private bool done;

    void Awake()
    {
        musicLoop = GetComponent<MusicLoop>();
        done = false;
    }

    void Update()
    {
        time += Time.deltaTime;

        if (time >= 1f && !done)
        {
            musicLoop.StartMusic();
            done = true;
        }
    }
}
