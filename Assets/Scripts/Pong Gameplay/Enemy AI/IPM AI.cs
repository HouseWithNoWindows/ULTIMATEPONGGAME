using UnityEngine;

public class IPMAI : MonoBehaviour
{
    public float FlySpeed;
    
    public int MinimumTimeToLaunch;
    public int MaximunTimeToLaunch;
    private int TimeToLaunch;
    public int LaunchWarningFlashDuration;
    public int LaunchDuration;
    public int ExplosionDuration;
    private int GeneralTicker = 0;

    public int LaunchWarningMaximunNumberOfFlashes;
    private int LaunchWarningNumberOfFlashes = 0;

    private AudioSource IPMLaunchingAudio;
    private AudioSource IPMExplosionAudio;

    private SpriteRenderer IPMSprite;
    private Collider2D IPMCollider;

    public GameObject IPMExplosion;
    public GameObject IPMLaunchWarning;
    private Vector2 IPMPosition;


    private ScoreKeeper ScoreKeeperScript;

    bool IsWarning = false;
    bool HasLaunched = false;
    bool HasHit = false;

    void OnEnable()
    {
        IPMLaunchingAudio = gameObject.GetComponent<AudioSource>();
        IPMExplosionAudio = GameObject.Find("IPM Explosion Audio").GetComponent<AudioSource>();

        IPMSprite = gameObject.GetComponent<SpriteRenderer>();
        IPMCollider = gameObject.GetComponent<Collider2D>();
        IPMCollider.enabled = true;

        IPMExplosion.SetActive(false);
        IPMLaunchWarning.SetActive(false);

        //IPMExplosion.transform.position = new Vector2(700, 200);
        IPMPosition = new Vector2(700, 200);
        transform.localPosition = IPMPosition;

        ScoreKeeperScript = GameObject.Find("Scores").GetComponent<ScoreKeeper>();

        TimeToLaunch = Random.Range(MinimumTimeToLaunch, MaximunTimeToLaunch + 1);
        GeneralTicker = 0;
        LaunchWarningNumberOfFlashes = 0;
        IsWarning = false;
        HasLaunched = false;
        HasHit = false;
    }

    void FixedUpdate()
    {
        GeneralTicker += 1;

        if (GeneralTicker >= TimeToLaunch && !IsWarning && !HasLaunched)
        {
            IPMSprite.enabled = true;
            IPMCollider.enabled = true;

            IPMPosition = new Vector2(700, Random.Range(-50, 51) * 4);
            transform.localPosition = IPMPosition;

            GeneralTicker = 0;
            LaunchWarningNumberOfFlashes = 0;
            IsWarning = true;
        }
        else if (GeneralTicker >= LaunchWarningFlashDuration && IsWarning)
        {
            IPMLaunchWarning.SetActive(!IPMLaunchWarning.activeSelf);

            if (IPMLaunchWarning.activeSelf)
            {
                LaunchWarningNumberOfFlashes += 1;
            }
            else if (LaunchWarningNumberOfFlashes >= LaunchWarningMaximunNumberOfFlashes)
            {
                IPMLaunchingAudio.Play(0);

                IsWarning = false;
                HasLaunched = true;
            }

            GeneralTicker = 0;
        }
        else if (HasLaunched)
        {
            IPMPosition.x -= FlySpeed * Time.fixedDeltaTime;
            transform.localPosition = IPMPosition;

            if (GeneralTicker >= LaunchDuration)
            {
                IPMLaunchingAudio.Stop();

                TimeToLaunch = Random.Range(MinimumTimeToLaunch, MaximunTimeToLaunch + 1);

                GeneralTicker = 0;
                HasLaunched = false;
            }
        }
        else if (HasHit)
        {
            if (GeneralTicker >= ExplosionDuration)
            {
                IPMExplosion.SetActive(false);

                TimeToLaunch = Random.Range(MinimumTimeToLaunch, MaximunTimeToLaunch + 1);

                GeneralTicker = 0;
                HasHit = false;
            }
        }
    }

    void OnTriggerEnter2D(Collider2D collider)
    {
        IPMLaunchingAudio.Stop();
        IPMExplosionAudio.Play(0);

        IPMSprite.enabled = false;
        IPMCollider.enabled = false;

        IPMExplosion.transform.position = collider.ClosestPoint(transform.position);
        IPMExplosion.SetActive(true);

        ScoreKeeperScript.EnemyGoal(1);

        GeneralTicker = 0;
        HasLaunched = false;
        HasHit = true;
    }
}
