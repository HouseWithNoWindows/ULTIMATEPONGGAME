using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class SniperAI : MonoBehaviour
{
    private Camera PlayerCamera;

    private GameObject SniperScope;
    private SpriteRenderer SniperScoreSprite;
    private Color SniperScoreSpriteColour = new Color(1, 1, 1, 0);
    private SpriteRenderer SniperFlashSprite;
    private Color SniperFlashSpriteColour = new Color(1, 1, 1, 0);

    private ScoreKeeper ScoreKeeperScript;

    private AudioSource SniperShotAudio;

    public float Accuracy;
    public float AimDistance;
    public int AimTime;
    public int AimDecay;
    private int AimTicker = 0;

    private bool HasShot = false;
    public int SniperFlashDuration;

    void OnEnable()
    {
        PlayerCamera = Camera.main;

        SniperScope = GameObject.Find("Sniper Scope");
        SniperScoreSprite = SniperScope.GetComponent<SpriteRenderer>();
        SniperScoreSpriteColour = new Color(1, 1, 1, 0);
        SniperScoreSprite.color = SniperScoreSpriteColour;

        SniperFlashSprite = GameObject.Find("Sniper Flash").GetComponent<SpriteRenderer>();
        SniperFlashSpriteColour = new Color(1, 1, 1, 0);
        SniperFlashSprite.color = SniperFlashSpriteColour;

        ScoreKeeperScript = GameObject.Find("Scores").GetComponent<ScoreKeeper>();

        SniperShotAudio = GameObject.Find("Sniper Shot Audio").GetComponent<AudioSource>();

        AimTicker = 0;

        HasShot = false;

        transform.localPosition = Vector2.zero;
    }

    void FixedUpdate()
    {
        SniperScope.transform.position = Vector2.Lerp(SniperScope.transform.position, PlayerCamera.ScreenToWorldPoint(Mouse.current.position.ReadValue()), Accuracy);

        if (Vector2.Distance(SniperScope.transform.position, PlayerCamera.ScreenToWorldPoint(Mouse.current.position.ReadValue())) <= AimDistance)
        {
            if (!HasShot)
            {
                AimTicker += 1;
            }

            if (AimTicker >= AimTime)
            {

                SniperFlashSpriteColour.a = 1;
                SniperScoreSprite.color = SniperFlashSpriteColour;

                ScoreKeeperScript.EnemyGoal(1);

                SniperShotAudio.Play(0);

                AimTicker = 0;

                HasShot = true;
            }
        }
        else if (Vector2.Distance(SniperScope.transform.position, PlayerCamera.ScreenToWorldPoint(Mouse.current.position.ReadValue())) > AimDistance)
        {
            if (AimTicker > 0)
            {
                AimTicker -= AimDecay;
            }
            else if (AimTicker < 0)
            {
                AimTicker = 0;
            }
        }

        if (HasShot)
        {
            SniperFlashSpriteColour.a -= (Time.fixedDeltaTime/SniperFlashDuration);
            SniperFlashSprite.color = SniperFlashSpriteColour;

            if (SniperFlashSprite.color.a <= 0)
            {
                SniperFlashSpriteColour.a = 0;
                SniperFlashSprite.color = SniperFlashSpriteColour;

                HasShot = false;
            }
        }

        SniperScoreSpriteColour.a = (float)AimTicker/(float)AimTime;
        SniperScoreSprite.color = SniperScoreSpriteColour;
    }
}
