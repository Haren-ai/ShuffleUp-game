using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Manager : MonoBehaviour
{

    List<GameObject> selectedCards = new List<GameObject>();
    player Current_player;
    bool isResolving = false;
    [SerializeField] GameObject Arrowone;
    [SerializeField] GameObject Arrowtwo;
    ScoreManager scoreManager;

    private void Start()
    {
        Current_player = player.Player1;
        Debug.Log(Current_player + " " + "turn");
        scoreManager = GetComponent<ScoreManager>();
    }
    void OnEnable()
    {
        Card.CardClickHandel += HandleCardClick;
    }

    void OnDisable()
    {
        Card.CardClickHandel -= HandleCardClick;
    }

    private void Update()
    {
        switch (Current_player)
        {
            case player.Player1:
                Arrowone.SetActive(true);
                Arrowtwo.SetActive(false);
                break;
             case player.Player2:
                Arrowtwo.SetActive(true);
                Arrowone.SetActive(false);
                    break;
        }
    }


    void HandleCardClick(GameObject card)
    {
        if (isResolving) return;

        var cardComp = card.GetComponent<Card>();
        if (!cardComp.isFlipped)
        {
            cardComp.ShowFront();
            AudioManager.PlaySFX(SFXType.cardflip);
            selectedCards.Add(card);
        }

        if (selectedCards.Count == 2)
        {
            
            StartCoroutine(ResolvePairAfterDelay(0.8f));
        }
    }

    private IEnumerator ResolvePairAfterDelay(float delay)
    {
        isResolving = true;

        yield return new WaitForSeconds(delay);
        

        CardType first = selectedCards[0].GetComponent<Card>().cardtype;
        CardType second = selectedCards[1].GetComponent<Card>().cardtype;

        if (first.GetOpp() == second)
        {
            Debug.Log("Match found!");
            foreach (GameObject c in selectedCards)
            {
                c.SetActive(false);
            }
           
            scoreManager.ScoreAdd(Current_player);
            scoreManager.ClashAlert(Current_player);
            AudioManager.PlaySFX(SFXType.correctmatch);
        }
        else
        {
            Debug.Log("Not a match!");
            scoreManager.Ahh(Current_player);
            AudioManager.PlaySFX(SFXType.wrongmatch);
            foreach (GameObject c in selectedCards)
            {
                var cardComp = c.GetComponent<Card>();

                cardComp.ShowBack();
                cardComp.isFlipped = false;
            }
        }

        Changeturn();
        selectedCards.Clear();
        isResolving = false;
    }


    private void Changeturn()
    {
        Current_player = Current_player.ChangeTurn();
        Debug.Log(Current_player + " " + "turn");
    }
}
