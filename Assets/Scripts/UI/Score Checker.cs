using UnityEngine;
using TMPro;

public class ScoreChecker : MonoBehaviour
{
    private TextMeshProUGUI CurrentScoreNumberText;
    private TextMeshProUGUI NewHighScoreNumberText;

    private ButtonSystem ButtonSystemScript;
    public ScoreKeeper ScoreKeeperScript;

    [Space(10)]

    public GameObject RestartButton;
    public GameObject QuitButton;

    [Space(10)]

    private AudioSource ScoreIncreaseAudio;
    public AudioSource NewHighScoreMusicAudio;

    [Space(10)]

    public int InitialWaitDuration;
    public int HighScoreWaitDuration;
    public int ButtonActivationDuration;
    private int GeneralTicker = 0;

    [Space(10)]
    
    private int CurrentScoreNumber = 0;
    public int CurrentScoreNumberIncreaseSpeed;

    private bool IsWaiting = true;
    private bool IsScoring = false;
    private bool HasANewHighScore = false;
    private bool IsActivatingButtons = false;

    void OnEnable()
    {
        CurrentScoreNumberText = GameObject.Find("Current Score Number Text").GetComponent<TextMeshProUGUI>();
        CurrentScoreNumberText.text = "Score: 0";
        CurrentScoreNumberText.enabled = false;

        NewHighScoreNumberText = GameObject.Find("New High Score Number Text").GetComponent<TextMeshProUGUI>();
        NewHighScoreNumberText.enabled = false;

        ButtonSystemScript = GameObject.Find("Screens").GetComponent<ButtonSystem>();

        RestartButton.SetActive(false);
        QuitButton.SetActive(false);

        ScoreIncreaseAudio = GameObject.Find("Current Score Number Text").GetComponent<AudioSource>();

        GeneralTicker = 0;
        CurrentScoreNumber = 0;

        IsWaiting = true;
        IsScoring = false;
        HasANewHighScore = false;
        IsActivatingButtons = false;
    }

    void FixedUpdate()
    {
        GeneralTicker += 1;

        if (GeneralTicker == InitialWaitDuration && IsWaiting)
        {
            CurrentScoreNumberText.enabled = true;
            
            ScoreIncreaseAudio.Play(0);

            IsWaiting = false;
            IsScoring = true;
        }
        
        if (IsScoring)
        {
            CurrentScoreNumber += CurrentScoreNumberIncreaseSpeed;
            
            if (CurrentScoreNumber >= ButtonSystemScript.ScoreNumber)
            {
                CurrentScoreNumber = ButtonSystemScript.ScoreNumber;

                ScoreIncreaseAudio.Stop();

                IsScoring = false;

                if (ScoreKeeperScript.IsANewHighScore)
                {
                    GeneralTicker = 0;
                    HasANewHighScore = true;
                }
                else
                {
                    RestartButton.SetActive(true);
                    QuitButton.SetActive(true);
                }
            }

            CurrentScoreNumberText.text = "Score: " + CurrentScoreNumber;
        }
        else if (GeneralTicker == HighScoreWaitDuration && HasANewHighScore)
        {
            NewHighScoreNumberText.enabled = true;

            NewHighScoreMusicAudio.Play(0);

            GeneralTicker = 0;
            HasANewHighScore = false;
            IsActivatingButtons = true;
        }
        else if (GeneralTicker == ButtonActivationDuration && IsActivatingButtons)
        {
            RestartButton.SetActive(true);
            QuitButton.SetActive(true);       

            IsActivatingButtons = false;     
        }
    }
}
