using Unity.VisualScripting;
using UnityEngine;

public enum CardType
{
   none, Moon,Sun,Fire,Water,Right,Wrong,Love,Hate,Cry,Smile,Sleep ,Work,Angry,Happy,God,Devil
}

public static class CardClass
{
    public static CardType GetOpp(this CardType cardtype)
    {
        switch (cardtype)
        {
            case CardType.Moon: return CardType.Sun;
            case CardType.Sun: return CardType.Moon;
            case CardType.Fire: return CardType.Water;
            case CardType.Water: return CardType.Fire;
            case CardType.Right: return CardType.Wrong;
            case CardType.Wrong: return CardType.Right;
            case CardType.Love: return CardType.Hate;
            case CardType.Hate: return CardType.Love;
            case CardType.Cry: return CardType.Smile;
            case CardType.Smile: return CardType.Cry;
            case CardType.Sleep: return CardType.Work;
            case CardType.Work: return CardType.Sleep;
            case CardType.Angry: return CardType.Happy;
            case CardType.Happy: return CardType.Angry;
            case CardType.God: return CardType.Devil;
            case CardType.Devil: return CardType.God;
            default: return CardType.none;
        }
    }
}

