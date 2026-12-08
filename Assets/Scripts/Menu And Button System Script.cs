using UnityEngine;

public class MenuAndButtonSystemScript : MonoBehaviour
{
    public GameObject MainMenu;
    public GameObject SelectionMenu;
    public GameObject GameSpace;
    public GameObject WinScreen;
    public GameObject GameOverScreen;

    void Start()
    {
        MainMenu.SetActive(false);
        SelectionMenu.SetActive(false);
        GameSpace.SetActive(true);
        WinScreen.SetActive(false);
        GameOverScreen.SetActive(false);
    }

    void Update()
    {
        
    }
}
