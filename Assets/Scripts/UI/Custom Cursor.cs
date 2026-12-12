using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.InputSystem;

public class CustomCursor : MonoBehaviour
{
    public Texture2D CursorSprite;
    static Texture2D CursorSpriteReference;
    
    private Camera PlayerCamera;

    public GameObject CursorPosition;

    void Start()
    {

        Cursor.SetCursor(CursorSprite, Vector2.zero, CursorMode.ForceSoftware);
        Cursor.lockState = CursorLockMode.Confined;

        PlayerCamera = Camera.main;

        CursorSpriteReference = CursorSprite;
    }

    void Update()
    {
        CursorPosition.transform.position = PlayerCamera.ScreenToWorldPoint(new Vector2(Mathf.Clamp(Mouse.current.position.x.ReadValue(), 0, 800), Mathf.Clamp(Mouse.current.position.y.ReadValue(), 0, 500)));
    }

    static public void HideCursor()
    {
        Cursor.visible = false;
    }

    static public void ShowCursor()
    {
        Cursor.visible = true;
        Cursor.SetCursor(CursorSpriteReference, Vector2.zero, CursorMode.ForceSoftware);
    }
}
