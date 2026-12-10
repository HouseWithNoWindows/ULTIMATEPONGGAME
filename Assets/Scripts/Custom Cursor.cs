using UnityEngine;

public class CustomCursor : MonoBehaviour
{
    public Texture2D CursorSprite;

    void Start()
    {
        Cursor.SetCursor(CursorSprite, Vector2.zero, CursorMode.ForceSoftware);
        Cursor.lockState = CursorLockMode.Confined;
    }
}
