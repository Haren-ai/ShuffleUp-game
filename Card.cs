using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Card : MonoBehaviour
{
   public CardType cardtype = CardType.none;

  
   public  Sprite frontImage;   
    public Sprite backImage;    

    public static event Action<GameObject> CardClickHandel;

    public bool isFlipped = false;

    [SerializeField] private CardImageHandler cardImageHandler;

    public float flipDuration = 0.3f;   
    public float bounceAmount = 1.1f;   

    private Vector3 originalScale;



    Image image;

   
    private void Awake()
    {
        image = GetComponent<Image>();
        originalScale = transform.localScale;
        Debug.Log(cardImageHandler);
    }

    


    public void Card_clicked()
    {
        if (!isFlipped)
        {
          
            CardClickHandel?.Invoke(this.gameObject);
           
            
           
        }
    }

    public void ShowFront()
    {
        if (frontImage != null)
        {
            StartCoroutine(Flip());
            image.sprite = frontImage;
            isFlipped = true;
        }
        else
        {
            Debug.LogWarning("Front image not set for card type: " + cardtype);
        }
    }

    public void ShowBack()
    {
        image.sprite = backImage;
    }

    public void SetupCard(CardType type)
    {
        cardtype = type;
        if (cardImageHandler != null)
        {
            frontImage= cardImageHandler.GetSprite(type);
        }
        ShowBack(); 
    }





   

     IEnumerator Flip()
    {
       
        for (float t = 0; t < flipDuration; t += Time.deltaTime)
        {
            float scale = Mathf.Lerp(1f, 0f, t / flipDuration);
            transform.localScale = new Vector3(scale, 1f, 1f);
            yield return null;
        }

        

       
        for (float t = 0; t < flipDuration; t += Time.deltaTime)
        {
            float scale = Mathf.Lerp(0f, bounceAmount, t / flipDuration);
            transform.localScale = new Vector3(scale, 1f, 1f);
            yield return null;
        }

        
        transform.localScale = originalScale;
    }
}
