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
        MainMenu.SetActive(true);
        SelectionMenu.SetActive(false);
        GameSpace.SetActive(false);
        WinScreen.SetActive(false);
        GameOverScreen.SetActive(false);
    }

    void Update()
    {
        
    }

    public void StartGame()
    {
        MainMenu.SetActive(false);
        GameSpace.SetActive(true);
    }

    public void Restart()
    {
        GameSpace.SetActive(true);
        GameOverScreen.SetActive(false);
    }
}
