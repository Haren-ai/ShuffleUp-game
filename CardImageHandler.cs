using UnityEngine;
using UnityEngine.UIElements;





public class CardImageHandler : MonoBehaviour
{
    [System.Serializable]
    public struct CardSprites
    {
        public CardType cardType;
        public Sprite Image;

    }

    public CardSprites[] cardSprites;

    

    public Sprite GetSprite(CardType type)
    {
        foreach (var cs in cardSprites)
        {
            if (cs.cardType == type) return cs.Image;
        }
        return null;
    }
}
