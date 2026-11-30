using TMPro;
using UnityEngine;

public class PongGameController : MonoBehaviour
{
    
    [SerializeField] private PongBall _ball;
   [SerializeField] private Transform _ballStartingPosition;
   [SerializeField] private TMP_Text _scoreText;
    private int _p1Score;
    private int _p2Score;

    private void Start()
    {
        Setup();
    }
  private void Setup()
    {
        ResetScores();
        SetPlayerPosition();

        _ball.ReachedP1Goal.AddListener(IncrementP2Score);
        _ball.ReachedP2Goal.AddListener(IncrementP1Score);

        _ball.SetBallPosition(_ballStartingPosition.position);
        ResetBall();
    }

    private void SetBallPosition (Vector3 position)
    {
        //does soething
    }
    private void SetPlayerPosition()
    {
        //does nothing?
    }

    private void ResetScores()
    {
        _p1Score = 0;
        _p2Score = 0;
    }

    private void ResetBall()
    {
        _ball.ResetBall();
    }

    private void IncrementP1Score()
    {
        _p1Score++;
        UpdateScoreText(_p1Score, _p2Score);
    }

    private void IncrementP2Score()
    {
        _p2Score++;
        UpdateScoreText(_p1Score, _p2Score);
    }

    private void UpdateScoreText(int leftScore, int rightScore)
    {
        //puts these into the string
        _scoreText.text = $"{leftScore}    {rightScore}";
    }
}
