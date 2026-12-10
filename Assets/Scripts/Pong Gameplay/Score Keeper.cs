using System;
using UnityEngine;
using TMPro;

public class ScoreKeeper : MonoBehaviour
{
    private int PlayerScore = 0;
    private int EnemyScore = 0;
    public int PlayerScoreToWin;
    public int EnemyScoreToWin;

    [NonSerialized] public bool IsDoubleOrNothingActive = false;
    [NonSerialized] public bool IsOneHitWonderActive = false;

    private TextMeshProUGUI PlayerScoreText;
    private TextMeshProUGUI EnemyScoreText;

    public TextMeshProUGUI HighScoreNumberText;
    private int HighScoreNumber;

    private ButtonSystem ButtonSystemScript;
    private RetroCrowAI RetroCrowAIScript;

    void OnEnable()
    {
        PlayerScoreText = GameObject.Find("Player Score").GetComponent<TextMeshProUGUI>();
        EnemyScoreText = GameObject.Find("Enemy Score").GetComponent<TextMeshProUGUI>();

        ButtonSystemScript = GameObject.Find("Screens").GetComponent<ButtonSystem>();
        RetroCrowAIScript = GameObject.Find("RetroCrow").GetComponent<RetroCrowAI>();

        PlayerScore = 0;
        EnemyScore = 0;

        PlayerScoreText.text = PlayerScore.ToString();
        EnemyScoreText.text = EnemyScore.ToString();
    }

    public void PlayerGoal(int ScoreChangeValue)
    {
        PlayerScore += ScoreChangeValue;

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

        if (ButtonSystemScript.Score > HighScoreNumber)
        {
            HighScoreNumber = ButtonSystemScript.Score;
            HighScoreNumberText.text = HighScoreNumber.ToString();
        }
    }

    private void Lose()
    {
        ButtonSystemScript.GameSpace.SetActive(false);
        ButtonSystemScript.GameOverScreen.SetActive(true);

        CustomCursor.ShowCursor();
    }
}
