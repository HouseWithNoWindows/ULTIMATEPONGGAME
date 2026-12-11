using UnityEngine;

public class CustomCursor : MonoBehaviour
{
    public Texture2D CursorSprite;
    static Texture2D CursorSpriteReference;

    void Start()
    {
        Cursor.SetCursor(CursorSprite, Vector2.zero, CursorMode.ForceSoftware);
        Cursor.lockState = CursorLockMode.Confined;

        CursorSpriteReference = CursorSprite;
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

    private void SetCursor()
    {
        
    }
}
