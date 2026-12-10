using System;
using System.Collections.Generic;
using UnityEngine;

public class EnemyActiveStateTracker : MonoBehaviour
{
    [SerializeField] public Dictionary<string, bool> EnemyActiveStateList;

    public GameObject ScaryMcScaryFace;
    public GameObject IPM;
    public GameObject WindGods;
    public GameObject TheMortalSnail;
    public GameObject RetroCrow;
    public GameObject TheSniper;
    public GameObject Cockroaches;
    public GameObject LegallyDistinctPuppet;
    public PongBallBehaviour PongBall;
    public ScoreKeeper Scores;

    public void ActivateEnemies()
    {   
        ScaryMcScaryFace.SetActive(EnemyActiveStateList["Scary McScaryFace"]);
        //IPM.SetActive(EnemyActiveStateList["IPM"]);
        //WindGods.SetActive(EnemyActiveStateList["Wind Gods"]);
        //TheMortalSnail.SetActive(EnemyActiveStateList["The Mortal Snail"]);
        //RetroCrow.SetActive(EnemyActiveStateList["RetroCrow"]);
        //TheSniper.SetActive(EnemyActiveStateList["The Sniper"]);
        //Cockroaches.SetActive(EnemyActiveStateList["Cockroaches"]);
        //LegallyDistinctPuppet.SetActive(EnemyActiveStateList["Legally Distinct Puppet"]);

        PongBall.IsPongHatesYouActive = EnemyActiveStateList["Pong Hates You"];
        PongBall.IsDrunkDrivingActive = EnemyActiveStateList["Drunk Driving"];

        Scores.IsDoubleOrNothingActive = EnemyActiveStateList["Double Or Nothing"];
        Scores.IsOneHitWonderActive = EnemyActiveStateList["One-Hit Wonder"];
    }

    public void CheckNeedForCursor()
    {
        if (EnemyActiveStateList["The Mortal Snail"] || EnemyActiveStateList["The Sniper"] || EnemyActiveStateList["Cockroaches"] || EnemyActiveStateList["Legally Distinct Puppet"])
        {
            CustomCursor.ShowCursor();
        }
        else
        {
            CustomCursor.HideCursor();
        }
    }
}
