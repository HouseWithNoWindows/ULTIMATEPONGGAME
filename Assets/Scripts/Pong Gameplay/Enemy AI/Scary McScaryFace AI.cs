using UnityEngine;

public class ScaryMcScaryFaceAI : MonoBehaviour
{
    private int JumpScareTicker = 0;
    public int MinimumTimeToJumpScare;
    public int MaximunTimeToJumpScare;
    public float JumpScareDuration;
    public float MaximunJumpScareShake;
    private bool IsJumpScaring = false;

    private SpriteRenderer ScaryMcScaryFaceSprite;
    private Color ScaryMcScaryFaceSpriteColour = new Color(1, 1, 1, 0);

    private AudioSource JumpScareAudio;

    void OnEnable()
    {
        JumpScareTicker = Random.Range(MinimumTimeToJumpScare, MaximunTimeToJumpScare);

        ScaryMcScaryFaceSprite = gameObject.GetComponent<SpriteRenderer>();
        ScaryMcScaryFaceSprite.color = ScaryMcScaryFaceSpriteColour;

        IsJumpScaring = false;

        JumpScareAudio = gameObject.GetComponent<AudioSource>();
    }

    void FixedUpdate()
    {
        JumpScareTicker -= 1;

        if (!IsJumpScaring)
        {
            if (JumpScareTicker <= 0)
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
                JumpScareTicker = Random.Range(MinimumTimeToJumpScare, MaximunTimeToJumpScare);

                ScaryMcScaryFaceSpriteColour.a = 0;
                ScaryMcScaryFaceSprite.color = ScaryMcScaryFaceSpriteColour;

                IsJumpScaring = false;
            }
        }
    }
}
