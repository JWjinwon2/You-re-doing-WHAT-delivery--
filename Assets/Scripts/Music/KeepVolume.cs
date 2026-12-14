using UnityEngine;

public class KeepVolume : MonoBehaviour
{
    public static GameObject sm;

    public GameObject smm;

    void Awake()
    {
        if (sm == null)
        {
            sm = smm;
            DontDestroyOnLoad(smm);
        }
        else
        {
            if (sm != smm)
            {
                Destroy(smm);
            }
        }
    }

    void Update()
    {
        
    }
}
