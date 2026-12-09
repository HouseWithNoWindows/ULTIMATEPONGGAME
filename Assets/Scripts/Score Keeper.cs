using UnityEngine;
using TMPro;

public class ScoreKeeper : MonoBehaviour
{
    private int PlayerScore = 0;
    private int EnemyScore = 0;
    public int PlayerScoreToWin;
    public int EnemyScoreToWin;

    private TextMeshProUGUI PlayerScoreText;
    private TextMeshProUGUI EnemyScoreText;

    private ButtonSystem ButtonSystemScript;

    void OnEnable()
    {
        PlayerScoreText = GameObject.Find("Player Score").GetComponent<TextMeshProUGUI>();
        EnemyScoreText = GameObject.Find("Enemy Score").GetComponent<TextMeshProUGUI>();

        ButtonSystemScript = GameObject.Find("Screens").GetComponent<ButtonSystem>();

        PlayerScore = 0;
        EnemyScore = 0;

        PlayerScoreText.text = PlayerScore.ToString();
        EnemyScoreText.text = EnemyScore.ToString();
    }

    public void PlayerGoal()
    {
        PlayerScore += 1;

        PlayerScoreText.text = PlayerScore.ToString();

        if (PlayerScore >= PlayerScoreToWin)
        {
            ButtonSystemScript.GameSpace.SetActive(false);
            ButtonSystemScript.WinScreen.SetActive(true);
        }
    }

    public void EnemyGoal()
    {   
        EnemyScore += 1;

        EnemyScoreText.text = EnemyScore.ToString();

        if (EnemyScore >= EnemyScoreToWin)
        {
            ButtonSystemScript.GameSpace.SetActive(false);
            ButtonSystemScript.GameOverScreen.SetActive(true);
        }
    }
}
