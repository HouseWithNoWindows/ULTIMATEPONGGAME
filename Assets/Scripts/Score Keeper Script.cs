using UnityEngine;
using TMPro;

public class ScoreKeeperScript : MonoBehaviour
{
    private int PlayerScore = 0;
    private int EnemyScore = 0;
    public int PlayerScoreToWin;
    public int EnemyScoreToWin;

    private TextMeshProUGUI PlayerScoreText;
    private TextMeshProUGUI EnemyScoreText;

    void OnEnable()
    {
        PlayerScoreText = GameObject.Find("Player Score").GetComponent<TextMeshProUGUI>();
        EnemyScoreText = GameObject.Find("Enemy Score").GetComponent<TextMeshProUGUI>();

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
            MenuAndButtonSystemScript MenuSystemScript = GameObject.Find("Screens").GetComponent<MenuAndButtonSystemScript>();
            MenuSystemScript.WinScreen.SetActive(true);
            MenuSystemScript.GameSpace.SetActive(false);
        }
    }

    public void EnemyGoal()
    {   
        EnemyScore += 1;

        EnemyScoreText.text = EnemyScore.ToString();

        if (EnemyScore >= EnemyScoreToWin)
        {
            MenuAndButtonSystemScript MenuSystemScript = GameObject.Find("Screens").GetComponent<MenuAndButtonSystemScript>();
            MenuSystemScript.GameOverScreen.SetActive(true);
            MenuSystemScript.GameSpace.SetActive(false);
        }
    }
}
