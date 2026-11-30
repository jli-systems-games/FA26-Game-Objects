using TMPro;
using UnityEngine;

public class PongGameController : MonoBehaviour
{

[SerializeField] private pongBall _ball;
[SerializeField] private Transform _ballStartingPosition;
[SerializeField] private TMP_Text _scoreText;

 private int _p1Score;
 private int _p2Score;

// public ball2 IncrementP2Score;
// public ball2 IncrementP1Score;


    private void Start()
    {
        Setup();
    }




        private void Setup()
        {
            ResetScore();
            SetPlayerPosition();


            _ball.ReachedP1Goal.AddListener(IncrementP2Score);
            _ball.ReachedP2Goal.AddListener(IncrementP1Score);

            SetBallPosition(set);
            ResetBall();

            
            
        }

         private void ResetBall() 
        {
            _ball.ResetBall();
        }


        // private void SetPlayerPosition {}{
        //     //does nothing
        // }



        private void ResetScore()
            {
                _p1Score = 0;
                _p2Score = 0;

            }




        private void ResetScore()
            {
                _p1Score = 0;
                _p2Score = 0;

            }



        private void IncrementP1Score()
            {
                _p1Score++;
                UpdateScoreText(_p1Score, _p2Score);
            }

    private void UopdateScoreText(int leftScore, int rightScore)
        {
            _scoreText.text = $"{leftScore} {rightScore}";
        }

}
