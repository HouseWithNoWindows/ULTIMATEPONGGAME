using UnityEngine;
using UnityEngine.InputSystem.LowLevel;

public class CustomCursor : MonoBehaviour
{
    public Texture2D CursorSprite;

    void Start()
    {
        Cursor.SetCursor(CursorSprite, Vector2.zero, CursorMode.ForceSoftware);
        Cursor.lockState = CursorLockMode.Confined;
    }

    static public void HideCursor()
    {
        Cursor.visible = false;
    }

    static public void ShowCursor()
    {
        Cursor.visible = true;
    }
}
