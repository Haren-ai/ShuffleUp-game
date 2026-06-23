using System.Collections;
using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI PlayerOneScore;
    [SerializeField] TextMeshProUGUI PlayerTwoScore;
    [SerializeField] GameObject Clashone;
    [SerializeField] GameObject Clashtwo;
    [SerializeField] GameObject Ahhone;
    [SerializeField] GameObject Ahhtwo;

    [SerializeField] float ScoreBounceTime;
    [SerializeField] float ScoreBounceSize;
    [SerializeField] float ScoreRotateTime;
    [SerializeField] float ScoreRotateSpeed;
    [SerializeField] float WordScale;


   public int ScoreOne = 0;
    public int ScoreTwo = 0;

  


    public void ScoreAdd(player currentplayer)
    {
        switch (currentplayer)
        {
            case player.Player1:
                ScoreOne++;
                PlayerOneScore.text = ScoreOne.ToString();
                BounceEffect(PlayerOneScore.gameObject);
                return;

            case player.Player2:
                ScoreTwo++;
                PlayerTwoScore.text = ScoreTwo.ToString();
                BounceEffect(PlayerTwoScore.gameObject);
                return;
        }
    }

      public void ClashAlert(player currentplayer)
    {
        switch (currentplayer)
        {
            case player.Player1:
               
                StartCoroutine(JumpEffet(Clashone));

                return;
            case player.Player2:
                
                StartCoroutine(JumpEffet(Clashtwo));
                return;


        }
    }

     public void Ahh(player currentplayer)
    {
        switch (currentplayer)
        {

            case player.Player1:
                StartCoroutine(JumpEffet(Ahhone));

                return;
            case player.Player2:
                StartCoroutine(JumpEffet(Ahhtwo));
                return;

        }
    }

    private void BounceEffect(GameObject target)
    {
       
        target.transform.localScale = Vector3.one;
        target.transform.rotation = Quaternion.identity;

      
        LeanTween.scale(target, Vector3.one *ScoreBounceSize, ScoreBounceTime)
            .setEaseOutBack()
            .setOnComplete(() =>
            {
                LeanTween.rotateZ(target, 10f, ScoreRotateSpeed).setEaseShake();
                LeanTween.rotateZ(target, -10f, ScoreRotateSpeed).setEaseShake()
                    .setDelay(ScoreRotateTime);
                LeanTween.scale(target, Vector3.one,0.5f)
                    .setEaseInOutBack()
                    .setDelay(ScoreRotateTime);
                LeanTween.rotateZ(target, 0f, 0.2f)
                    .setEaseOutQuad()
                    .setDelay(ScoreRotateSpeed);
            });
    }


    IEnumerator JumpEffet(GameObject target) {

        target.transform.localScale = Vector3.one;
        target.transform.rotation = Quaternion.identity;
        target.SetActive(true) ;

        LeanTween.scale(target, Vector3.one * WordScale, ScoreBounceTime)
            .setEaseOutBack();
        yield return new WaitForSeconds(ScoreBounceTime + 1);
        target.SetActive(false) ;

    }



}
