using UnityEngine;
using TMPro;

public class ScoreKeeperScript : MonoBehaviour
{
    private int PlayerScore = 0;
    private int EnemyScore = 0;

    private TextMeshProUGUI PlayerScoreText;
    private TextMeshProUGUI EnemyScoreText;

    void Awake()
    {
        PlayerScoreText = GameObject.Find("Player Score").GetComponent<TextMeshProUGUI>();
        EnemyScoreText = GameObject.Find("Enemy Score").GetComponent<TextMeshProUGUI>();

        PlayerScore = 0;
        EnemyScore = 0;

        PlayerScoreText.text = PlayerScore.ToString();
        EnemyScoreText.text = EnemyScore.ToString();
    }

    void Update()
    {
        
    }

    public void PlayerGoal()
    {
        PlayerScore += 1;

        PlayerScoreText.text = PlayerScore.ToString();
    }

    public void EnemyGoal()
    {   
        EnemyScore += 1;

        EnemyScoreText.text = EnemyScore.ToString();
    }
}
