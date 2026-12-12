using System;
using UnityEngine;

public class CockroachKeeper : MonoBehaviour
{
    [NonSerialized] public int MovementSpeedReduction;
    public int MinimunNumberOfCockroachesNeededToReduceMovementSpeed;
    public int MovementSpeedReductionPerCockroach;
    private int ActiveCockroachCount;

    [Space(10)]

    public int CockroachHitPoints;
    public float CockroachDamageShakeStrength;
    public float CockroachDamgeShakeDuration;

    [Space(10)]

    public int CockroachMinimumCrawlSpeed;
    public int CockroachMaximunCrawlSpeed;
    public int CockroachMinimunTimeToWait;
    public int CockroachMaximunTimeToWait;
    
    [Space(10)]

    public int MinimumTimeToActivateCockroach;
    public int MaximunTimeToActivateCockroach;
    public int TimeToRecheckTimeToActivateCockroach;
    private int TimeToActivateCockroachTicker = 0;

    [Space(10)]

    public int CockroachSplatDuration;
    public int CockroachSplatFadeDuration;

    [Space(10)]

    private int [] SpawnSideIndex = new int[]
    {
        1,
        -1
    };

    public GameObject[] CockroachArray;
    public GameObject[] CockroachSplatArray;

    void OnEnable()
    {
        foreach (GameObject Cockroach in CockroachArray)
        {
            CockroachAI CockroachAIScript = Cockroach.GetComponent<CockroachAI>();

            CockroachAIScript.HitPoints = CockroachHitPoints;
            CockroachAIScript.DamageShakeStrength = CockroachDamageShakeStrength;
            CockroachAIScript.DamageShakeDuration = CockroachDamgeShakeDuration;

            CockroachAIScript.MinimumCrawlSpeed = CockroachMinimumCrawlSpeed;
            CockroachAIScript.MaximunCrawlSpeed = CockroachMaximunCrawlSpeed;
            CockroachAIScript.MinimunTimeToWait = CockroachMinimunTimeToWait;
            CockroachAIScript.MaximunTimeToWait = CockroachMaximunTimeToWait;

            Cockroach.transform.localPosition = new Vector2(0, -6);
            Cockroach.SetActive(false);
        }

        foreach (GameObject CockroachSplat in CockroachSplatArray)
        {
            CockroachSplatLogic CockroachSplatLogicScript = CockroachSplat.GetComponent<CockroachSplatLogic>();
            CockroachSplatLogicScript.Duration = CockroachSplatDuration;
            CockroachSplatLogicScript.FadeDuration = CockroachSplatFadeDuration;

            CockroachSplat.transform.localPosition = new Vector2(0, -6);
            CockroachSplat.SetActive(false);
        }

        TimeToActivateCockroachTicker = UnityEngine.Random.Range(MinimumTimeToActivateCockroach, MaximunTimeToActivateCockroach + 1);
    }

    void FixedUpdate()
    {
        TimeToActivateCockroachTicker -= 1;

        if (TimeToActivateCockroachTicker <= 0)
        {
            foreach (GameObject Cockroach in CockroachArray)
            {
                if (!Cockroach.activeSelf)
                {
                    TimeToActivateCockroachTicker = UnityEngine.Random.Range(MinimumTimeToActivateCockroach, MaximunTimeToActivateCockroach + 1);

                    Cockroach.SetActive(true);

                    CockroachAI CockroachAIScript = Cockroach.GetComponent<CockroachAI>();
                    CockroachAIScript.HitPoints = CockroachHitPoints;

                    Cockroach.transform.localPosition = new Vector2(UnityEngine.Random.Range(-6f, 6f), 6 * SpawnSideIndex[UnityEngine.Random.Range(0, 2)]);

                    UpdateMovementSpeedReduction();

                    return;
                }
            }

            TimeToActivateCockroachTicker = TimeToRecheckTimeToActivateCockroach;
        }
    }

    public void PlaceCockroachSplat(Vector2 Position)
    {
        foreach (GameObject CockroachSplat in CockroachSplatArray)
        {
            if (!CockroachSplat.activeSelf)
            {
                CockroachSplat.transform.position = Position;
                CockroachSplat.SetActive(true);
                return;
            }
        }
    }

    public void UpdateMovementSpeedReduction()
    {
        ActiveCockroachCount = 0;
        foreach (GameObject Cockroach in CockroachArray)
        {
            if (Cockroach.activeSelf)
            {
                ActiveCockroachCount += 1;
            }
        }

        if (ActiveCockroachCount >= MinimunNumberOfCockroachesNeededToReduceMovementSpeed)
        {
            MovementSpeedReduction = (ActiveCockroachCount - (MinimunNumberOfCockroachesNeededToReduceMovementSpeed - 1)) * MovementSpeedReductionPerCockroach;
        }
        else if (ActiveCockroachCount < MinimunNumberOfCockroachesNeededToReduceMovementSpeed)
        {
            MovementSpeedReduction = 0;
        }
    }
}
