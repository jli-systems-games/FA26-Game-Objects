using TMPro;
using UnityEngine;

public class PongGameController : MonoBehaviour
{
    [SerializeField] private TMP_Text _scoreText;
    [SerializeField] private Transform _p1Paddle;
    [SerializeField] private Transform _p2Paddle;
    [SerializeField] private PongBall _ball;
    [SerializeField] private Transform _ballStartingPosition;

    private int _p1Score;
    private int _p2Score;

#region Unity Functions
    private void Start()
    {
        Setup();
    }
#endregion

    private void Setup()
    {
        ResetScores();
        SetPlayerPositions();

        // Listen to Unity Events for scoring
        _ball.ReachedP1Goal.AddListener(IncrementP2Score);
        _ball.ReachedP2Goal.AddListener(IncrementP1Score);

        _ball.SetBallStartingPosition(_ballStartingPosition);
        ResetBall();
    }

    private void ResetBall()
    {
        // Do the logic for starting the game by
        // putting the ball back
        // launching it
        _ball.ResetBall();
    }

    private void ResetScores()
    {
        _p1Score = 0;
        _p2Score = 0;
        UpdateScoreText(_p1Score, _p2Score);
    }

    private void SetPlayerPositions()
    {
        _p1Paddle.position = new Vector3(-8f, 0f, 0f);
        _p2Paddle.position = new Vector3(8f, 0f, 0f);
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

    private void UpdateScoreText(int p1Score, int p2Score)
    {
        _scoreText.text = $"{p1Score} : {p2Score}";
    }
}