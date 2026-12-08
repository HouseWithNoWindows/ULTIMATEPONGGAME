using UnityEngine;

public class EnemyPaddleBehaviourScript : MonoBehaviour
{
    private GameObject PongBallObject;
    private Rigidbody2D EnemyPaddleBody;

    public float MovementSpeed;

    private int FixedUpdateTicker;
    public int FixedUpdateTickRate;

    void Awake()
    {
        PongBallObject = GameObject.Find("Pong Ball");
        EnemyPaddleBody = gameObject.GetComponent<Rigidbody2D>();

        FixedUpdateTicker = 0;
    }

    void FixedUpdate()
    {
        FixedUpdateTicker += 1;

        if (FixedUpdateTicker % FixedUpdateTickRate == 0)
        {
            if (PongBallObject.transform.position.y > transform.position.y)
            {
                EnemyPaddleBody.linearVelocityY = MovementSpeed;
            }
            else if (PongBallObject.transform.position.y < transform.position.y)
            {
                EnemyPaddleBody.linearVelocityY = -MovementSpeed;
            }
        }
    }
}
