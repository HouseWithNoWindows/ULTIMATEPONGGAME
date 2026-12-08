using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerPaddleMovementScript : MonoBehaviour
{   
    private Rigidbody2D PlayerPaddleBody;
    private float InputDirection;
    public float MovementSpeed;

    void OnEnable()
    {
        PlayerPaddleBody = gameObject.GetComponent<Rigidbody2D>();
        InputDirection = 0;

        transform.localPosition = new Vector3(-350, 0, -4500);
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
