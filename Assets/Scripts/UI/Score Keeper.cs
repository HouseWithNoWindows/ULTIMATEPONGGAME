using System;
using UnityEngine;
using TMPro;

public class ScoreKeeper : MonoBehaviour
{
    //[NonSerialized] 
    public int PlayerScore = 0;
    private int EnemyScore = 0;
    public int PlayerScoreToWin;
    public int EnemyScoreToWin;

    [Space(10)]
    
    [NonSerialized] public bool IsDoubleOrNothingActive = false;
    [NonSerialized] public bool IsOneHitWonderActive = false;

    [NonSerialized] public bool IsANewHighScore = false;

    private TextMeshProUGUI PlayerScoreText;
    private TextMeshProUGUI EnemyScoreText;

    public TextMeshProUGUI HighScoreNumberText;
    [NonSerialized] public int StoredScoreNumber;

    private ButtonSystem ButtonSystemScript;
    private RetroCrowAI RetroCrowAIScript;

    void Start()
    {
        HighScoreNumberText.text = PlayerPrefs.GetInt("High Score").ToString();
    }
    
    void OnEnable()
    {
        PlayerScoreText = GameObject.Find("Player Score").GetComponent<TextMeshProUGUI>();
        EnemyScoreText = GameObject.Find("Enemy Score").GetComponent<TextMeshProUGUI>();

        ButtonSystemScript = GameObject.Find("Screens").GetComponent<ButtonSystem>();
        if (GameObject.Find("RetroCrow") != null)
        {
            RetroCrowAIScript = GameObject.Find("RetroCrow").GetComponent<RetroCrowAI>();
        }

        IsANewHighScore = false;

        PlayerScore = 0;
        EnemyScore = 0;

        PlayerScoreText.text = PlayerScore.ToString();
        EnemyScoreText.text = EnemyScore.ToString();
    }

    public void PlayerGoal(int ScoreChangeValue)
    {
        PlayerScore += ScoreChangeValue;

        if (PlayerScore < 0)
        {
            PlayerScore = 0;
        }

        PlayerScoreText.text = PlayerScore.ToString();

        if (!IsDoubleOrNothingActive)
        {
            if (PlayerScore >= PlayerScoreToWin)
            {
                Win();
                return;
            }
        }
        else if (IsDoubleOrNothingActive)
        {
            if (PlayerScore >= PlayerScoreToWin * 2)
            {
                Win();
                return;
            }
        }

        RetroCrowAIScript.GoodExpressionChange();
    }

    public void EnemyGoal(int ScoreChangeValue)
    {   
        EnemyScore += ScoreChangeValue;

        EnemyScoreText.text = EnemyScore.ToString();

        if (!IsOneHitWonderActive)
        {
            if (EnemyScore >= EnemyScoreToWin)
            {
                Lose();
                return;
            }
        }
        else if (IsOneHitWonderActive)
        {
            if (EnemyScore >= 1)
            {
                Lose();
                return;
            }
        }

        RetroCrowAIScript.BadExpressionChange();
    }

    private void Win()
    {
        ButtonSystemScript.GameSpace.SetActive(false);
        ButtonSystemScript.WinScreen.SetActive(true);

        CustomCursor.ShowCursor();

        if (ButtonSystemScript.ScoreNumber > StoredScoreNumber)
        {
            StoredScoreNumber = ButtonSystemScript.ScoreNumber;
            PlayerPrefs.SetInt("High Score", StoredScoreNumber);
            HighScoreNumberText.text = StoredScoreNumber.ToString();
            IsANewHighScore = true;
        }
    }

    public void Lose()
    {
        ButtonSystemScript.GameSpace.SetActive(false);
        ButtonSystemScript.GameOverScreen.SetActive(true);

        CustomCursor.ShowCursor();
    }
}
