using UnityEngine;

public class GameMusic : MonoBehaviour
{
    private MusicLoop musicLoop;

    void Awake()
    {
        musicLoop = GetComponent<MusicLoop>();
    }

    void Update()
    {
        
    }

    public void GameMusicStart()
    {
        musicLoop.StartMusic();
    }
}
