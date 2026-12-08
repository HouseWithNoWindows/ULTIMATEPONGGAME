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

    public float MovementSpeed;

    void Awake()
    {
        PongBallBody = gameObject.GetComponent<Rigidbody2D>();
        ScoreKeeper = GameObject.Find("Scores").GetComponent<ScoreKeeperScript>();

        SetNewVelocity();
    }

    void Update()
    {
        
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Wall")
        {
            PongBallVelocity.y *= -1;
            PongBallBody.linearVelocity = PongBallVelocity;

        }
        else if (collision.gameObject.tag == "Paddle")
        {
            PongBallVelocity.x *= -1;
            PongBallBody.linearVelocity = PongBallVelocity;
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
        PongBallBody.linearVelocityX = MovementSpeed * Direction[Random.Range(0, 2)];
        PongBallBody.linearVelocityY = MovementSpeed * Direction[Random.Range(0, 2)];

        PongBallVelocity = PongBallBody.linearVelocity;
    }
}