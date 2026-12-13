using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerPaddleMovement : MonoBehaviour
{   
    private Rigidbody2D PlayerPaddleBody;

    private ButtonSystem ButtonSystemScript;
    private TwinWindGodsAI TwinWindGodsAIScript;
    public CockroachKeeper CockroachKeeperScript;

    [Space(10)]

    public float MovementSpeed;
    private float InputDirection;

    void OnEnable()
    {
        PlayerPaddleBody = gameObject.GetComponent<Rigidbody2D>();

        ButtonSystemScript = GameObject.Find("Screens").GetComponent<ButtonSystem>();
        if (GameObject.Find("Twin Wind Gods") != null)
        {
            TwinWindGodsAIScript = GameObject.Find("Twin Wind Gods").GetComponent<TwinWindGodsAI>();
        }

        CockroachKeeperScript.MovementSpeedReduction = 0;


        InputDirection = 0;

        transform.localPosition = new Vector3(-350, 0, -4500);
    }

    void FixedUpdate()
    {
        PlayerPaddleBody.linearVelocityY = (MovementSpeed - CockroachKeeperScript.MovementSpeedReduction)  * InputDirection + TwinWindGodsAIScript.WindDirection;
    }

    void OnMove(InputValue inputvalue)
    {
        InputDirection = inputvalue.Get<Vector2>().y;
    }

    void OnExit()
    {
        ButtonSystemScript.SelectionMenu.SetActive(true);
        ButtonSystemScript.GameSpace.SetActive(false);
        
        CustomCursor.ShowCursor();
    }
}
