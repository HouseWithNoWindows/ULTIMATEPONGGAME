using System;
using Unity.VisualScripting;
using UnityEngine;

public class CockroachSplatLogic : MonoBehaviour
{
    public SpriteRenderer CockroachSplatSprite;
    private Color CockroachSplatSpriteColour = new Color(1, 1, 1, 1);


    [NonSerialized] public int Duration;
    [NonSerialized] public int FadeDuration;
    private int CockroachSplatDurationTicker;

    void OnEnable()
    {
        CockroachSplatSpriteColour = new Color(1, 1, 1, 1);
        CockroachSplatSprite.color = CockroachSplatSpriteColour;

        CockroachSplatDurationTicker = Duration;
    }

    void FixedUpdate()
    {
        CockroachSplatDurationTicker -= 1;

        if (CockroachSplatDurationTicker <= 0)
        {
            CockroachSplatSpriteColour.a -= (Time.fixedDeltaTime/FadeDuration);
            CockroachSplatSprite.color = CockroachSplatSpriteColour;

            if (CockroachSplatSprite.color.a <= 0)
            {
                CockroachSplatSpriteColour.a = 0;
                CockroachSplatSprite.color = CockroachSplatSpriteColour;

                gameObject.SetActive(false);
            }
        }
    }
}
