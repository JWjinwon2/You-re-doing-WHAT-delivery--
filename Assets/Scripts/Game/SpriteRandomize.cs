using UnityEngine;
using UnityEngine.Playables;

public class SpriteRandomize : MonoBehaviour
{
    public Sprite[] sprites;
    public AnimationClip[] clips;

    private SpriteRenderer sr;
    private Animator a;
    private int kind;

    private PlayableGraph playableGraph;

    void Awake()
    {
        kind = Random.Range(0, sprites.Length);
        sr = GetComponent<SpriteRenderer>();
        a = GetComponent<Animator>();

        sr.sprite = sprites[kind];
        transform.position = new Vector3(transform.position.x, transform.position.y, transform.position.z - Random.Range(0f, 0.5f));

        AnimationPlayableUtilities.PlayClip(a, clips[kind], out playableGraph);
    }

    void Update()
    {
        
    }

    private void OnDestroy()
    {
        if (playableGraph.IsValid())
        {
            playableGraph.Destroy();
        }
    }
}
