using System;
using UnityEngine;

public class PongBallBehaviour : MonoBehaviour
{
    private Rigidbody2D PongBallBody;
    private Vector2 PongBallVelocity;
    private ScoreKeeper ScoreKeeperScript;
    private AudioSource PongBallHitAudio;

    private AudioSource PlayerGoalAudio;
    private AudioSource EnemyGoalAudio;

    private int [] Direction = new int[]
    {
        1,
        -1
    };

    public float StartingSpeed;
    public float SpeedIncrease;

    [NonSerialized] public bool IsPongHatesYouActive = false;
    [NonSerialized] public bool IsDrunkDrivingActive = false;

    public int DrunkDrivingMinimumTimeToChangeDirection;
    public int DrunkDrivingMaximumTimeToChangeDirection;
    private int DrunkDrivingChangeDirectionTicker = 0;

    private int FixedUpdateTicker = 0;
    public int FixedUpdateTickRate;

    void OnEnable()
    {
        PongBallBody = gameObject.GetComponent<Rigidbody2D>();
        ScoreKeeperScript = GameObject.Find("Scores").GetComponent<ScoreKeeper>();
        PongBallHitAudio = gameObject.GetComponent<AudioSource>();

        PlayerGoalAudio = GameObject.Find("Player Goal Audio").GetComponent<AudioSource>();
        EnemyGoalAudio = GameObject.Find("Enemy Goal Audio").GetComponent<AudioSource>();

        SetNewVelocity();
    }

    void FixedUpdate()
    {
        FixedUpdateTicker += 1;

        if (FixedUpdateTicker % FixedUpdateTickRate == 0)
        {
            PongBallBody.linearVelocity = PongBallVelocity;
        }

        if (IsDrunkDrivingActive)
        {
            DrunkDrivingChangeDirectionTicker -= 1;

            if (DrunkDrivingChangeDirectionTicker <= 0)
            {
                PongBallVelocity.y *= -1;
                PongBallBody.linearVelocity = PongBallVelocity;
                DrunkDrivingChangeDirectionTicker = UnityEngine.Random.Range(DrunkDrivingMinimumTimeToChangeDirection, DrunkDrivingMaximumTimeToChangeDirection);
            }
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        PongBallHitAudio.Play(0);

        if (collision.gameObject.tag == "Wall")
        {
            PongBallVelocity.y *= -1;
            PongBallBody.linearVelocity = PongBallVelocity;
        }
        else if (collision.gameObject.tag == "Paddle")
        {
            PongBallVelocity.x *= -1;

            if (PongBallVelocity.x > 0)
            {
                PongBallVelocity.x += SpeedIncrease;
            }
            else if (PongBallVelocity.x < 0)
            {
                PongBallVelocity.x -= SpeedIncrease;
            }

            if (PongBallVelocity.y > 0)
            {
                PongBallVelocity.y += SpeedIncrease;
            }
            else if (PongBallVelocity.y < 0)
            {
                PongBallVelocity.y -= SpeedIncrease;
            }

            PongBallBody.linearVelocity = PongBallVelocity;
        }       
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (PongBallVelocity.x > 0)
        {
            ScoreKeeperScript.PlayerGoal(1);
            PlayerGoalAudio.Play(0);
        }
        else if (PongBallVelocity.x < 0)
        {
            ScoreKeeperScript.EnemyGoal(1);
            EnemyGoalAudio.Play(0);
        }

        SetNewVelocity();
    }

    void SetNewVelocity()
    {
        gameObject.transform.position = Vector2.zero;

        PongBallBody.linearVelocityY = StartingSpeed * Direction[UnityEngine.Random.Range(0, 2)];
        if (IsPongHatesYouActive)
        {
            PongBallBody.linearVelocityX = -1 * StartingSpeed;
            PongBallBody.linearVelocity *= 2;
        }
        else if (!IsPongHatesYouActive)
        {
            PongBallBody.linearVelocityX = StartingSpeed * Direction[UnityEngine.Random.Range(0, 2)];
        }

        PongBallVelocity = PongBallBody.linearVelocity;

        DrunkDrivingChangeDirectionTicker = UnityEngine.Random.Range(DrunkDrivingMinimumTimeToChangeDirection, DrunkDrivingMaximumTimeToChangeDirection);
    }
}