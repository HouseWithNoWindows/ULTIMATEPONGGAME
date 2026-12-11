using UnityEngine;

public class ScaryMcScaryFaceAI : MonoBehaviour
{
    public int MinimumTimeToJumpScare;
    public int MaximunTimeToJumpScare;
    private int TimeToJumpScareTicker = 0;
    public float JumpScareDuration;
    public float MaximunJumpScareShake;
    private bool IsJumpScaring = false;

    private SpriteRenderer ScaryMcScaryFaceSprite;
    private Color ScaryMcScaryFaceSpriteColour = new Color(1, 1, 1, 0);

    private AudioSource JumpScareAudio;

    void OnEnable()
    {
        TimeToJumpScareTicker = Random.Range(MinimumTimeToJumpScare, MaximunTimeToJumpScare + 1);

        ScaryMcScaryFaceSprite = gameObject.GetComponent<SpriteRenderer>();
        ScaryMcScaryFaceSpriteColour = new Color(1, 1, 1, 0);
        ScaryMcScaryFaceSprite.color = ScaryMcScaryFaceSpriteColour;

        IsJumpScaring = false;

        JumpScareAudio = gameObject.GetComponent<AudioSource>();
    }

    void FixedUpdate()
    {
        TimeToJumpScareTicker -= 1;

        if (!IsJumpScaring)
        {
            if (TimeToJumpScareTicker <= 0)
            {
                ScaryMcScaryFaceSpriteColour.a = 1;
                ScaryMcScaryFaceSprite.color = ScaryMcScaryFaceSpriteColour;

                IsJumpScaring = true;

                JumpScareAudio.Play(0);
            }
        }
        else if (IsJumpScaring)
        {   
            ScaryMcScaryFaceSpriteColour.a -= (Time.fixedDeltaTime/JumpScareDuration);
            ScaryMcScaryFaceSprite.color = ScaryMcScaryFaceSpriteColour;

            gameObject.transform.localPosition = new Vector3(Random.Range(-MaximunJumpScareShake, MaximunJumpScareShake) * ScaryMcScaryFaceSprite.color.a, gameObject.transform.localPosition.y, gameObject.transform.localPosition.z);

            if (ScaryMcScaryFaceSprite.color.a <= 0)
            {
                TimeToJumpScareTicker = Random.Range(MinimumTimeToJumpScare, MaximunTimeToJumpScare + 1);

                ScaryMcScaryFaceSpriteColour.a = 0;
                ScaryMcScaryFaceSprite.color = ScaryMcScaryFaceSpriteColour;

                IsJumpScaring = false;
            }
        }
    }
}
