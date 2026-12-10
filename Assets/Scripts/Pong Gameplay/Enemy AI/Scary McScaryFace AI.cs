using UnityEngine;

public class ScaryMcScaryFaceAI : MonoBehaviour
{
    private bool IsJumpScaring = false;
    private int JumpScareTicker = 0;
    public int MinimumTimeToJumpScare;
    public int MaximunTimeToJumpScare;
    public float JumpScareLength;
    public float MaximunJumpScareShake;

    private SpriteRenderer ScaryMcScaryFaceSprite;
    private Color ScaryMcScaryFaceSpriteColour = new Color(1, 1, 1, 0);

    private AudioSource JumpScareAudio;

    void OnEnable()
    {
        ScaryMcScaryFaceSprite = gameObject.GetComponent<SpriteRenderer>();
        ScaryMcScaryFaceSpriteColour.a = 0;
        ScaryMcScaryFaceSprite.color = ScaryMcScaryFaceSpriteColour;

        JumpScareAudio = gameObject.GetComponent<AudioSource>();

        JumpScareTicker = Random.Range(MinimumTimeToJumpScare, MaximunTimeToJumpScare);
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

                JumpScareAudio.Play(0);

                IsJumpScaring = true;
            }
        }
        else if (IsJumpScaring)
        {   
            ScaryMcScaryFaceSpriteColour.a -= (Time.fixedDeltaTime/JumpScareLength);
            ScaryMcScaryFaceSprite.color = ScaryMcScaryFaceSpriteColour;

            gameObject.transform.localPosition = new Vector3(Random.Range(-MaximunJumpScareShake, MaximunJumpScareShake) * ScaryMcScaryFaceSprite.color.a, gameObject.transform.localPosition.y, gameObject.transform.localPosition.z);

            if (ScaryMcScaryFaceSprite.color.a <= 0)
            {
                ScaryMcScaryFaceSpriteColour.a = 0;
                ScaryMcScaryFaceSprite.color = ScaryMcScaryFaceSpriteColour;

                JumpScareTicker = Random.Range(MinimumTimeToJumpScare, MaximunTimeToJumpScare);

                IsJumpScaring = false;
            }
        }
    }
}
