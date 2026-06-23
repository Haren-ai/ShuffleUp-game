using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Gmmeover : MonoBehaviour
{
    [SerializeField]
    List<GameObject> CardsActive = new List<GameObject>();
    [SerializeField] float time;
    [SerializeField] TextMeshProUGUI playeroneclock;
    [SerializeField] TextMeshProUGUI playertwoclock;
    [SerializeField] GameObject winnerscrene;
    [SerializeField] TextMeshProUGUI winner;
    ScoreManager score;

  
    private bool isRunning = true;

    private void Awake()
    {
        playeroneclock.text = "00:00";
        playertwoclock.text = "00:00";
        score = GetComponent<ScoreManager>();
    }

    private void Update()
    {
        if (!isRunning) { return; }
        TImeClock();
        if(time <=0 || CardsTaken())
        {
            isRunning = false;
            if (score != null) {

                if (score.ScoreOne > score.ScoreTwo)
                {
                    winner.text = "Player 1";
                }
                else if(score.ScoreOne < score.ScoreTwo)
                {
                    winner.text = "Player 2";
                }
                else
                {
                    winner.text = "Draw";
                }
            
            }

            winnerscrene.SetActive(true);


        }
    }

    private void TImeClock()
    {
        time -= Time.deltaTime;
        int minutes = Mathf.FloorToInt(time / 60);
        int seconds = Mathf.FloorToInt(time % 60);

        playeroneclock.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        playertwoclock.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        Debug.Log(CardsTaken());
    }

    bool CardsTaken()
    {
        foreach (GameObject card in CardsActive) {

            if (card != null) {

                if (card.activeInHierarchy) { 
                return false;
                }
            }
        }
        return true;
    }


    public void relode()
    {
        SceneManager.LoadScene(1);
    }
    public void MainGo()
    {
        SceneManager.LoadScene(0);
    }
}
