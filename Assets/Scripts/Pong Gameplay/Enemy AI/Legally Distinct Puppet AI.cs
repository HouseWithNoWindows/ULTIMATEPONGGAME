using UnityEngine;

public class LegallyDistinctPuppetAI : MonoBehaviour
{
    private SpriteRenderer SongCubeTimerSprite;
    private SpriteRenderer LegallyDistinctPuppetSprite;
    private Color LegallyDistinctPuppetSpriteColour = new Color(1, 1, 1, 0);

    private ScoreKeeper ScoreKeeperScript;
    public EnemyActiveStateTracker EnemyActiveStateTrackerScript;
    private RetroCrowAI RetroCrowAIScript;

    private AudioSource SongCubeWindUpAudio;
    private AudioSource LegallyDistinctPuppetMadAudio;

    [Space(10)]

    public float SongCubeSongDuration;
    private float SongCubeSongDurationTimer = 0;
    public float SongCubeWindUpSpeed;
    public float MadDuration;

    private bool IsWindingUp = false;
    private bool IsMad = false;

    [Space(10)]
    
    public Sprite[] SongCubeTimerSprites;

    void OnEnable()
    {
        SongCubeTimerSprite = GameObject.Find("Song Cube Timer").GetComponent<SpriteRenderer>();
        LegallyDistinctPuppetSprite = gameObject.GetComponent<SpriteRenderer>();
        LegallyDistinctPuppetSpriteColour = new Color(1, 1, 1, 0);
        LegallyDistinctPuppetSprite.color = LegallyDistinctPuppetSpriteColour;

        ScoreKeeperScript = GameObject.Find("Scores").GetComponent<ScoreKeeper>();
        if (GameObject.Find("RetroCrow") != null)
        {
            RetroCrowAIScript = GameObject.Find("RetroCrow").GetComponent<RetroCrowAI>();
        }

        SongCubeWindUpAudio = GameObject.Find("Song Cube").GetComponent<AudioSource>();
        LegallyDistinctPuppetMadAudio = GameObject.Find("Legally Distinct Puppet Mad Audio").GetComponent<AudioSource>();

        SongCubeSongDurationTimer = SongCubeSongDuration;

        IsWindingUp = false;
        IsMad = false;

    }

    void Update()
    {
        if (!IsWindingUp)
        {
            SongCubeSongDurationTimer -= Time.deltaTime;
        }
        else if (IsWindingUp)
        {
            SongCubeSongDurationTimer += SongCubeWindUpSpeed * Time.deltaTime;
            SongCubeSongDurationTimer = Mathf.Clamp(SongCubeSongDurationTimer, 0, SongCubeSongDuration);
        }

        if (SongCubeSongDurationTimer <= 0)
        {
            LegallyDistinctPuppetSpriteColour.a = 1;
            LegallyDistinctPuppetSprite.color = LegallyDistinctPuppetSpriteColour;

            LegallyDistinctPuppetMadAudio.Play(0);

            IsMad = true;
            
            if (ScoreKeeperScript.PlayerScore > 0)
            {
                ScoreKeeperScript.PlayerGoal(-1);
                ScoreKeeperScript.EnemyGoal(1);
            }
            else if (EnemyActiveStateTrackerScript.EnemyActiveStateList["One-Hit Wonder"])
            {
                ScoreKeeperScript.Lose();
            }

            RetroCrowAIScript.BadExpressionChange();

            SongCubeSongDurationTimer = SongCubeSongDuration;
        }
        else if (SongCubeSongDurationTimer <= SongCubeSongDuration/8)
        {
            SongCubeTimerSprite.sprite = SongCubeTimerSprites[7];
        }
        else if (SongCubeSongDurationTimer <= (SongCubeSongDuration * 2)/8)
        {
            SongCubeTimerSprite.sprite = SongCubeTimerSprites[6];
        }
        else if (SongCubeSongDurationTimer <= (SongCubeSongDuration * 3)/8)
        {
            SongCubeTimerSprite.sprite = SongCubeTimerSprites[5];
        }
        else if (SongCubeSongDurationTimer <= (SongCubeSongDuration * 4)/8)
        {
            SongCubeTimerSprite.sprite = SongCubeTimerSprites[4];
        }
        else if (SongCubeSongDurationTimer <= (SongCubeSongDuration * 5)/8)
        {
            SongCubeTimerSprite.sprite = SongCubeTimerSprites[3];
        }
        else if (SongCubeSongDurationTimer <= (SongCubeSongDuration * 6)/8)
        {
            SongCubeTimerSprite.sprite = SongCubeTimerSprites[2];
        }
        else if (SongCubeSongDurationTimer <= (SongCubeSongDuration * 7)/8)
        {
            SongCubeTimerSprite.sprite = SongCubeTimerSprites[1];
        }
        else if (SongCubeSongDurationTimer > (SongCubeSongDuration * 7)/8)
        {
            SongCubeTimerSprite.sprite = SongCubeTimerSprites[0];
        }

        if(IsMad)
        {
            LegallyDistinctPuppetSpriteColour.a -= (Time.deltaTime/MadDuration);
            LegallyDistinctPuppetSprite.color = LegallyDistinctPuppetSpriteColour;

            if (LegallyDistinctPuppetSprite.color.a <= 0)
            {
                LegallyDistinctPuppetSpriteColour.a = 0;
                LegallyDistinctPuppetSprite.color = LegallyDistinctPuppetSpriteColour;

                IsMad = false;
            }
        }
    }

    public void WindUpBegin()
    {
        SongCubeWindUpAudio.Play(0);
        IsWindingUp = true;
    }

    public void WindUpEnd()
    {
        SongCubeWindUpAudio.Stop();
        IsWindingUp = false;
    }
}
