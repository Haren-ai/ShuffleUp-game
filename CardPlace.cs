using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;


public class CardPlace : MonoBehaviour
{
    [SerializeField] GameObject cardPrefab;
    [SerializeField] List<GameObject> cards = new List<GameObject>();

    Array enumarray;


    public int NumberOfCards;
    
  //  List<int> Number_list = new List<int>();

  [SerializeField] List<GameObject> CardsSelected = new List<GameObject>();


    private void Awake()
    {
        
    }

    void Start()
    {
        enumarray = Enum.GetValues(typeof(CardType));
        SelectCards();

        SelectOppCards();  
    }

    

    void SelectCards (){
    
        for (int i = 0;i < NumberOfCards/2; i++)
        {
           
            GameObject Card_selected = cards[UnityEngine.Random.Range(0,cards.Count)];
           CardType randomtype = (CardType)enumarray.GetValue(UnityEngine.Random.Range(1, enumarray.Length));
            Card_selected.GetComponent<Card>().SetupCard(randomtype);
            cards.Remove(Card_selected);
            CardsSelected.Add(Card_selected);
            
            
        }
    }

    void SelectOppCards()
    {
        for (int i = 0; i<CardsSelected.Count; i++)
        {
            CardType opptype = CardsSelected[i].GetComponent<Card>().cardtype.GetOpp();
            cards[i].GetComponent<Card>().SetupCard(opptype);
        }
    }


}


