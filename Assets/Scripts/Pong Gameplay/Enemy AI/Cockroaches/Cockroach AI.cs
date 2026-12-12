using System;
using UnityEngine;

public class CockroachAI : MonoBehaviour
{
    [NonSerialized] public int HitPoints;
    [NonSerialized] public float DamageShakeStrength;
    [NonSerialized] public float DamageShakeDuration;
    private float DamageShakeDistance = 0;
    private bool HasBeenDamaged = false;

    [NonSerialized] public int MinimumCrawlSpeed;
    [NonSerialized] public int MaximunCrawlSpeed;
    private float CrawlSpeed = 0;
    private bool IsMoving = true;

    [NonSerialized] public int MinimunTimeToWait;
    [NonSerialized] public int MaximunTimeToWait;
    private int TimeToWaitTicker = 0;

    private Vector2 CockroachTargetPosition;
    public Animator CockroachAnimator;
    public CockroachKeeper CockroachKeeperScript;
    public GameObject CockroachSprite;

    private AudioSource CockroachDamageAudio;
    private AudioSource CockroachDeathAudio;

    void OnEnable()
    {
        CrawlSpeed = UnityEngine.Random.Range(MinimumCrawlSpeed, MaximunCrawlSpeed + 1);
        IsMoving = false;

        TimeToWaitTicker = 1;

        CockroachAnimator.SetBool("Is Moving", IsMoving);

        CockroachSprite.transform.localPosition = new Vector2(0, 0);

        CockroachDamageAudio = GameObject.Find("Cockroach Damage Audio").GetComponent<AudioSource>();
        CockroachDeathAudio = GameObject.Find("Cockroach Death Audio").GetComponent<AudioSource>();
    }

    void FixedUpdate()
    {
        if (IsMoving)
        {
            transform.localPosition = Vector2.MoveTowards(transform.localPosition, CockroachTargetPosition, CrawlSpeed * Time.fixedDeltaTime);

            if (Vector2.Distance(transform.localPosition, CockroachTargetPosition) <= 0.1)
            {
                IsMoving = false;
                CockroachAnimator.SetBool("Is Moving", IsMoving);

                TimeToWaitTicker = UnityEngine.Random.Range(MinimunTimeToWait, MaximunTimeToWait + 1);
            }
        }
        else if (!IsMoving)
        {
            TimeToWaitTicker -= 1;

            if (TimeToWaitTicker <= 0)
            {
                CrawlSpeed = UnityEngine.Random.Range(MinimumCrawlSpeed, MaximunCrawlSpeed + 1);

                IsMoving = true;
                CockroachAnimator.SetBool("Is Moving", IsMoving);

                CockroachTargetPosition = new Vector2(UnityEngine.Random.Range(-6f, 6f), UnityEngine.Random.Range(-4f, 4f));

                float CockroachAngleRadii = Mathf.Atan2(CockroachTargetPosition.y - transform.position.y, CockroachTargetPosition.x - transform.position.x);
                float CockroachAngleDegrees = (180 / Mathf.PI) * CockroachAngleRadii - 90;
                transform.eulerAngles = new Vector3(0, 0, CockroachAngleDegrees);
            }
        }

        if(HasBeenDamaged)
        {
            CockroachSprite.transform.localPosition = new Vector2(UnityEngine.Random.Range(-DamageShakeDistance, DamageShakeDistance), UnityEngine.Random.Range(-DamageShakeDistance, DamageShakeDistance));
            DamageShakeDistance -= ((Time.fixedDeltaTime * DamageShakeStrength)/DamageShakeDuration);

            if (DamageShakeDistance <= 0)
            {
                DamageShakeDistance = 0;

                CockroachSprite.transform.localPosition = new Vector2(0, 0);

                HasBeenDamaged = false;
            }
        }
    }

    public void TakeDamage()
    {
        HitPoints -= 1;

        DamageShakeDistance = DamageShakeStrength;
        HasBeenDamaged = true;

        CockroachDamageAudio.Play(0);

        if (HitPoints <= 0)
        {
            gameObject.SetActive(false);

            CockroachKeeperScript.PlaceCockroachSplat(transform.position);
            CockroachKeeperScript.UpdateMovementSpeedReduction();

            CockroachDeathAudio.Play(0);
        }
    }
}
