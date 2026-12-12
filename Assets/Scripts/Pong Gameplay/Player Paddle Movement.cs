using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerPaddleMovement : MonoBehaviour
{   
    private Rigidbody2D PlayerPaddleBody;

    private ButtonSystem ButtonSystemScript;
    private TwinWindGodsAI TwinWindGodsAIScript;
    private CockroachKeeper CockroachKeeperScript;

    private float InputDirection;
    public float MovementSpeed;

    void OnEnable()
    {
        PlayerPaddleBody = gameObject.GetComponent<Rigidbody2D>();

        ButtonSystemScript = GameObject.Find("Screens").GetComponent<ButtonSystem>();
        if (GameObject.Find("Twin Wind Gods") != null)
        {
            TwinWindGodsAIScript = GameObject.Find("Twin Wind Gods").GetComponent<TwinWindGodsAI>();
        }
        if (GameObject.Find("Cockroaches") != null)
        {
            CockroachKeeperScript = GameObject.Find("Cockroaches").GetComponent<CockroachKeeper>();
        }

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
