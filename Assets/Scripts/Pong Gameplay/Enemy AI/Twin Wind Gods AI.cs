using System;
using UnityEngine;

public class TwinWindGodsAI : MonoBehaviour
{
    private SpriteRenderer TwinWindGodsSprite;
    private AudioSource WindAudio;

    private int [] DirectionIndex = new int[]
    {
        1,
        -1
    };

    [NonSerialized] public float WindDirection = 0;
    public float WindStrength;

    public int MinimunTimeToStartWind;
    public int MaximunTimeToStartWind;
    public int MinimunWindDuration;
    public int MaximunWindDuration;
    private int GeneralTicker = 0;
    private bool IsWindBlowing = false;

    void OnEnable()
    {
        TwinWindGodsSprite = gameObject.GetComponent<SpriteRenderer>();
        TwinWindGodsSprite.enabled = false;
        WindAudio = gameObject.GetComponent<AudioSource>();

        WindDirection = 0;

        GeneralTicker = UnityEngine.Random.Range(MinimunTimeToStartWind, MaximunTimeToStartWind + 1);
        IsWindBlowing = false;
    }

    void FixedUpdate()
    {
        GeneralTicker -= 1;

        if (GeneralTicker <= 0 && !IsWindBlowing)
        {
            int Direction = DirectionIndex[UnityEngine.Random.Range(0, 2)];
            WindDirection = Direction * WindStrength;
            transform.localScale = new Vector2(transform.localScale.x, transform.localScale.y * Direction);

            TwinWindGodsSprite.enabled = true;
            WindAudio.Play(0);

            GeneralTicker = UnityEngine.Random.Range(MinimunWindDuration, MaximunWindDuration + 1);

            IsWindBlowing = true;
        }
        if (GeneralTicker <= 0 && IsWindBlowing)
        {
            WindDirection = 0;

            transform.localScale = new Vector2(transform.localScale.x, 100);

            TwinWindGodsSprite.enabled = false;
            WindAudio.Stop();

            GeneralTicker = UnityEngine.Random.Range(MinimunTimeToStartWind, MaximunTimeToStartWind + 1);

            IsWindBlowing = false;
        }
    }
}
