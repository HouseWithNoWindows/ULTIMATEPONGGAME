using UnityEngine;

public class EnemyPaddleBehaviourScript : MonoBehaviour
{
    private Rigidbody2D PongBallBody;
    private Rigidbody2D EnemyPaddleBody;

    public float StartingSpeed;
    public float MovementSpeed;
    public float SpeedIncrease;

    private int FixedUpdateTicker;
    public int FixedUpdateTickRate;

    void OnEnable()
    {
        PongBallBody = GameObject.Find("Pong Ball").GetComponent<Rigidbody2D>();
        EnemyPaddleBody = gameObject.GetComponent<Rigidbody2D>();

        transform.localPosition = new Vector3(350, 0, -4500);
        FixedUpdateTicker = 0;
    }

    void FixedUpdate()
    {
        FixedUpdateTicker += 1;

        if (FixedUpdateTicker % FixedUpdateTickRate == 0)
        {
            if (PongBallBody.transform.position.y > transform.position.y)
            {
                EnemyPaddleBody.linearVelocityY = MovementSpeed;
            }
            else if (PongBallBody.transform.position.y < transform.position.y)
            {
                EnemyPaddleBody.linearVelocityY = -MovementSpeed;
            }
        }
    }
}
