using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ButtonSystem : MonoBehaviour
{
    public GameObject TitleScreen;
    public GameObject SelectionMenu;
    public GameObject GameSpace;
    public GameObject WinScreen;
    public GameObject GameOverScreen;

    [Space(10)]

    public EnemyActiveStateTracker EnemyActiveStateTrackerScript;

    [Space(10)]

    public TextMeshProUGUI ScoreNumberText;
    [NonSerialized] public int ScoreNumber = 0;

    [Space(10)]

    public TextMeshProUGUI EnemyDescriptionText;

    [Space(10)]
    
    public AudioSource ButtonEnterAudio;
    public AudioSource ButtonExitAudio;
    public AudioSource ButtonClickAudio;

    void Start()
    {
        TitleScreen.SetActive(true);
        SelectionMenu.SetActive(false);
        GameSpace.SetActive(false);
        WinScreen.SetActive(false);
        GameOverScreen.SetActive(false);
    }

    public void ButtonEnter()
    {
        ButtonEnterAudio.Play(0);
    }

    public void ButtonExit()
    {
        ButtonExitAudio.Play(0);
    }

    public void ButtonClick()
    {
        ButtonClickAudio.Play(0);
    }

    public void Play()
    {
        TitleScreen.SetActive(false);
        SelectionMenu.SetActive(true);
    }

    public void Return()
    {
        TitleScreen.SetActive(true);
        SelectionMenu.SetActive(false);
    }

    public void ToggleEnemy(string EnemyName)
    {
        EnemyStats EnemyStatsScript = GameObject.Find(EnemyName).GetComponent<EnemyStats>();
        Image EnemySprite = GameObject.Find(EnemyName).GetComponent<Image>();

        bool EnemyActiveState = EnemyActiveStateTrackerScript.EnemyActiveStateList[EnemyStatsScript.EnemyName];
        EnemyActiveStateTrackerScript.EnemyActiveStateList[EnemyStatsScript.EnemyName] = !EnemyActiveState;

        if (!EnemyActiveState == true)
        {
            EnemySprite.sprite = EnemyStatsScript.EnemyActivePortrait;
            ScoreNumber += EnemyStatsScript.EnemyScore;
        }
        else if (!EnemyActiveState == false)
        {
            EnemySprite.sprite = EnemyStatsScript.EnemyInactivePortrait;
            ScoreNumber -= EnemyStatsScript.EnemyScore;
        }

        ScoreNumberText.text = ScoreNumber.ToString();
    }

    public void EnemyPortraitEnter(string EnemyName)
    {
        EnemyStats EnemyStatsScript = GameObject.Find(EnemyName).GetComponent<EnemyStats>();
        EnemyDescriptionText.text = EnemyStatsScript.EnemyDescriptionText;
    }

    public void EnemyPortraitExit()
    {
        EnemyDescriptionText.text = "";
    }

    public void Begin()
    {
        EnemyActiveStateTrackerScript.ActivateEnemies();

        SelectionMenu.SetActive(false);
        GameSpace.SetActive(true);

        EnemyActiveStateTrackerScript.CheckNeedForCursor();
    }

    public void Restart()
    {
        GameSpace.SetActive(true);
        WinScreen.SetActive(false);
        GameOverScreen.SetActive(false);

        EnemyActiveStateTrackerScript.CheckNeedForCursor();
    }

    public void Quit()
    {
        SelectionMenu.SetActive(true);
        WinScreen.SetActive(false);
        GameOverScreen.SetActive(false);

        CustomCursor.ShowCursor();
    }
}

