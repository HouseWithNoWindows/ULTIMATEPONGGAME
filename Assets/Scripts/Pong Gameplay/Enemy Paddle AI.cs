using UnityEngine;

public class EnemyPaddleAI : MonoBehaviour
{
    private Rigidbody2D PongBallBody;
    private Rigidbody2D EnemyPaddleBody;

    private float MovementSpeed;
    public float NormalMovingSpeed;
    public float PongHatesYouMovingSpeed;

    private int FixedUpdateTicker;
    private int FixedUpdateTickRate;
    public int NormalFixedUpdateTickRate;
    public int PongHatesYouFixedUpdateTickeRate;

    void OnEnable()
    {
        PongBallBody = GameObject.Find("Pong Ball").GetComponent<Rigidbody2D>();
        EnemyPaddleBody = gameObject.GetComponent<Rigidbody2D>();

        PongBallBehaviour PongBallBehaviourScript = PongBallBody.gameObject.GetComponent<PongBallBehaviour>();
        if (!PongBallBehaviourScript.IsPongHatesYouActive)
        {
            FixedUpdateTickRate = NormalFixedUpdateTickRate;
            MovementSpeed = NormalMovingSpeed;
        }
        else if (PongBallBehaviourScript.IsPongHatesYouActive)
        {
            FixedUpdateTickRate = PongHatesYouFixedUpdateTickeRate;
            MovementSpeed = PongHatesYouMovingSpeed;
        }

        FixedUpdateTicker = 0;

        transform.localPosition = new Vector3(350, 0, -4500);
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
