using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerPaddleMovementScript : MonoBehaviour
{   
    private Rigidbody2D PlayerPaddleBody;
    private float InputDirection;
    public float MovementSpeed;

    void Start()
    {
        PlayerPaddleBody = gameObject.GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        PlayerPaddleBody.linearVelocityY = MovementSpeed * InputDirection;
    }

    void OnMove(InputValue inputvalue)
    {
        InputDirection = inputvalue.Get<Vector2>().y;
    }
}
