using NUnit.Framework;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class MortalSnailAI : MonoBehaviour
{
    private Rigidbody2D MortalSnailBody;
    private Collider2D MortalSnailCollider;

    private Button MortalSnailHitbox;

    private ScoreKeeper ScoreKeeperScript;
    public EnemyActiveStateTracker EnemyActiveStateTrackerScript;
    private RetroCrowAI RetroCrowAIScript;

    private AudioSource MortalSnailJumpAudio;
    private AudioSource MortalSnailMovingFrame1Audio;
    private AudioSource MortalSnailMovingFrame2Audio;
    private AudioSource MortalSnailDamageAudio;
    private AudioSource MortalSnailLaughAudio;

    [Space(10)]

    public float EnterJumpStrength;
    public float DamageJumpStrength;
    public float ExitJumpStrength;
    public float MovementSpeed;

    [Space(10)]

    public int MinimumTimeToActivateMortalSnail;
    public int MaximumTimeToActivateMortalSnail;
    public int AirTimeDuration;
    public int WaitDuration;
    public int LeaveDuration;
    private int GeneralTicker = 0;
    private int LeaveDurationTicker = 0;

    private bool IsInactive = true;
    private bool IsJumping = false;
    private bool IsWaiting = false;
    private bool IsMoving = false;
    private bool IsLeaving = false;

    private Animator MortalSnailAnimator;

    void OnEnable()
    {
        MortalSnailBody = gameObject.GetComponent<Rigidbody2D>();
        MortalSnailBody.Sleep();
        MortalSnailCollider = gameObject.GetComponent<Collider2D>();
        MortalSnailCollider.enabled = false;

        MortalSnailHitbox = GameObject.Find("Mortal Snail Hitbox").GetComponent<Button>();
        MortalSnailHitbox.enabled = false;

        ScoreKeeperScript = GameObject.Find("Scores").GetComponent<ScoreKeeper>();
        if (GameObject.Find("RetroCrow") != null)
        {
            RetroCrowAIScript = GameObject.Find("RetroCrow").GetComponent<RetroCrowAI>();
        }

        MortalSnailJumpAudio = GameObject.Find("Mortal Snail Jump Audio").GetComponent<AudioSource>();
        MortalSnailMovingFrame1Audio = GameObject.Find("Mortal Snail Moving Frame 1 Audio").GetComponent<AudioSource>();
        MortalSnailMovingFrame2Audio = GameObject.Find("Mortal Snail Moving Frame 2 Audio").GetComponent<AudioSource>();
        MortalSnailDamageAudio = GameObject.Find("Mortal Snail Damage Audio").GetComponent<AudioSource>();
        MortalSnailLaughAudio = GameObject.Find("Mortal Snail Laugh Audio").GetComponent<AudioSource>();

        GeneralTicker = Random.Range(MinimumTimeToActivateMortalSnail, MaximumTimeToActivateMortalSnail + 1);
        LeaveDurationTicker = 0;

        IsInactive = true;
        IsJumping = false;
        IsWaiting = false;
        IsMoving = false;
        IsLeaving = false;

        MortalSnailAnimator = gameObject.GetComponent<Animator>();
        MortalSnailAnimator.SetBool("Is Moving", IsMoving);

        transform.localPosition = new Vector2(117.5f, -300);
        transform.localScale = new Vector2(50, 50);
    }

    void FixedUpdate()
    {
        if (ScoreKeeperScript.PlayerScore > 0 || IsJumping || IsWaiting)
        {
            GeneralTicker -= 1;
        }

        LeaveDurationTicker -= 1;

        if (GeneralTicker <= 0 && IsInactive)
        {
            MortalSnailBody.WakeUp();
            MortalSnailBody.AddForceY(EnterJumpStrength);

            MortalSnailHitbox.enabled = true;

            MortalSnailJumpAudio.Play(0);

            GeneralTicker = AirTimeDuration;

            IsInactive = false;
            IsJumping = true;

            transform.localPosition = new Vector2(117.5f, -300);
            transform.localScale = new Vector2(50, 50);
        }
        else if (GeneralTicker <= 0 && IsJumping && !MortalSnailCollider.enabled)
        {
            MortalSnailCollider.enabled = true;
        }
        else if (GeneralTicker <= 0 && IsWaiting)
        {            
            IsWaiting = false;
            IsMoving = true;

            MortalSnailAnimator.SetBool("Is Moving", IsMoving);
        }
        else if (IsMoving)
        {
            MortalSnailBody.linearVelocityX = -MovementSpeed * Time.fixedDeltaTime;
        }
        else if (LeaveDurationTicker <= 0 && IsLeaving)
        {
            MortalSnailBody.Sleep();

            GeneralTicker = Random.Range(MinimumTimeToActivateMortalSnail, MaximumTimeToActivateMortalSnail + 1);

            IsLeaving = false;
            IsInactive = true;
        }

        if (ScoreKeeperScript.PlayerScore <= 0 && !IsJumping && !IsWaiting && !IsLeaving && !IsInactive)
        {
            Leave(ExitJumpStrength, MortalSnailJumpAudio);
        }
    }

    void OnCollisionEnter2D(Collision2D Collision)
    {
        if (Collision.gameObject.tag == "Wall")
        {
            GeneralTicker = WaitDuration;

            IsJumping = false;
            IsWaiting = true;
        }
    }

    void OnTriggerEnter2D(Collider2D Collider)
    {
        ScoreKeeperScript.PlayerGoal(-1);

        RetroCrowAIScript.BadExpressionChange();

        if (EnemyActiveStateTrackerScript.EnemyActiveStateList["One-Hit Wonder"])
        {
            ScoreKeeperScript.Lose();
        }

        Leave(ExitJumpStrength, MortalSnailLaughAudio);
    }

    public void TakeDamage()
    {
        transform.localScale = new Vector2(50, -50);

        RetroCrowAIScript.GoodExpressionChange();

        Leave(DamageJumpStrength, MortalSnailDamageAudio);
    }

    public void Leave(float JumpStrength, AudioSource Audio)
    {
        MortalSnailBody.linearVelocityX = 0;
        MortalSnailBody.AddForceY(JumpStrength);
        MortalSnailCollider.enabled = false;

        MortalSnailHitbox.enabled = false;

        Audio.Play(0);

        LeaveDurationTicker = LeaveDuration;

        IsJumping = false;
        IsWaiting = false;
        IsMoving = false;
        IsLeaving = true;

        MortalSnailAnimator.SetBool("Is Moving", IsMoving);
    }

    public void PlayMortalSnailMovingFrame1Audio()
    {
        MortalSnailMovingFrame1Audio.Play(0);
    }

    public void PlayMortalSnailMovingFrame2Audio()
    {
        MortalSnailMovingFrame2Audio.Play(0);
    }
}
