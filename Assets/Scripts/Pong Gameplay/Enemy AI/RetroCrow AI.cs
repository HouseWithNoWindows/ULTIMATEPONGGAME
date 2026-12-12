using UnityEngine;

public class RetroCrowAI : MonoBehaviour
{
    private SpriteRenderer RetroCrowSprite;
    public Sprite RetroCrowNeutralSprite;
    public Sprite RetroCrowGoodSprite;
    public Sprite RetroCrowBadSprite;

    [Space(10)]
    
    public int RetroCrowExpressionChangeDuration;
    private int RetroCrowExpressionChangeDurationTicker = 0;
    private bool HasChangedExpression;
    void OnEnable()
    {
        RetroCrowSprite = gameObject.GetComponent<SpriteRenderer>();
        RetroCrowSprite.sprite = RetroCrowNeutralSprite;

        RetroCrowExpressionChangeDurationTicker = 0;
        HasChangedExpression = false;

    }

    void FixedUpdate()
    {
        if (HasChangedExpression)
        {
            RetroCrowExpressionChangeDurationTicker -= 1;

            if (RetroCrowExpressionChangeDurationTicker <= 0)
            {
                RetroCrowSprite.sprite = RetroCrowNeutralSprite;
            }
        }
    }

    public void GoodExpressionChange()
    {
        RetroCrowSprite.sprite = RetroCrowGoodSprite;

        RetroCrowExpressionChangeDurationTicker = RetroCrowExpressionChangeDuration;
        HasChangedExpression = true;
    }

    public void BadExpressionChange()
    {
        RetroCrowSprite.sprite = RetroCrowBadSprite;

        RetroCrowExpressionChangeDurationTicker = RetroCrowExpressionChangeDuration;
        HasChangedExpression = true;
    }
}
