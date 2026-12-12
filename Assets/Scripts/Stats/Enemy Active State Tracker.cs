using System.Collections.Generic;
using UnityEngine;

public class EnemyActiveStateTracker : MonoBehaviour
{
    [SerializeField] public Dictionary<string, bool> EnemyActiveStateList;

    public GameObject ScaryMcScaryFace;
    public GameObject IPM;
    public GameObject TwinWindGods;
    public GameObject MortalSnail;
    public GameObject RetroCrow;
    public GameObject Sniper;
    public GameObject Cockroaches;
    public GameObject LegallyDistinctPuppet;

    [Space(10)]
    
    public PongBallBehaviour PongBall;
    public ScoreKeeper Scores;

    public void ActivateEnemies()
    {   
        ScaryMcScaryFace.SetActive(EnemyActiveStateList["Scary McScaryFace"]);
        IPM.SetActive(EnemyActiveStateList["IPM"]);
        TwinWindGods.SetActive(EnemyActiveStateList["Twin Wind Gods"]);
        MortalSnail.SetActive(EnemyActiveStateList["Mortal Snail"]);
        RetroCrow.SetActive(EnemyActiveStateList["RetroCrow"]);
        Sniper.SetActive(EnemyActiveStateList["Sniper"]);
        Cockroaches.SetActive(EnemyActiveStateList["Cockroaches"]);
        LegallyDistinctPuppet.SetActive(EnemyActiveStateList["Legally Distinct Puppet"]);

        PongBall.IsPongHatesYouActive = EnemyActiveStateList["Pong Hates You"];
        PongBall.IsDrunkDrivingActive = EnemyActiveStateList["Drunk Driving"];

        Scores.IsDoubleOrNothingActive = EnemyActiveStateList["Double Or Nothing"];
        Scores.IsOneHitWonderActive = EnemyActiveStateList["One-Hit Wonder"];
    }

    public void CheckNeedForCursor()
    {
        if (EnemyActiveStateList["IPM"] || EnemyActiveStateList["Mortal Snail"] || EnemyActiveStateList["Sniper"] || EnemyActiveStateList["Cockroaches"] || EnemyActiveStateList["Legally Distinct Puppet"])
        {
            CustomCursor.ShowCursor();
        }
        else
        {
            CustomCursor.HideCursor();
        }
    }
}
