using UnityEngine;

public class PongBallBehaviourScript : MonoBehaviour
{
    private Rigidbody2D PongBallBody;
    private Vector2 PongBallVelocity;
    private ScoreKeeperScript ScoreKeeper;

    private int [] Direction = new int[]
    {
        1,
        -1
    };

    public float StartingSpeed;
    public float SpeedIncrease;

    private int FixedUpdateTicker;
    public int FixedUpdateTickRate;

    void OnEnable()
    {
        PongBallBody = gameObject.GetComponent<Rigidbody2D>();
        ScoreKeeper = GameObject.Find("Scores").GetComponent<ScoreKeeperScript>();

        SetNewVelocity();
    }

    void FixedUpdate()
    {
        FixedUpdateTicker += 1;

        if (FixedUpdateTicker % FixedUpdateTickRate == 0)
        {
            PongBallBody.linearVelocity = PongBallVelocity;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Wall")
        {
            PongBallVelocity.y *= -1;
            PongBallBody.linearVelocity = PongBallVelocity;
            Debug.Log(PongBallVelocity);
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
            Debug.Log(PongBallVelocity);
        }       
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (PongBallVelocity.x > 0)
        {
            ScoreKeeper.PlayerGoal();
        }
        else if (PongBallVelocity.x < 0)
        {
            ScoreKeeper.EnemyGoal();
        }

        gameObject.transform.position = Vector2.zero;

        SetNewVelocity();
    }

    void SetNewVelocity()
    {

        PongBallBody.linearVelocityX = StartingSpeed * Direction[Random.Range(0, 2)];
        PongBallBody.linearVelocityY = StartingSpeed * Direction[Random.Range(0, 2)];

        PongBallVelocity = PongBallBody.linearVelocity;

    }
}