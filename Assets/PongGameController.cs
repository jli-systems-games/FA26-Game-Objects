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
        SetBallPosition();
        _ball.ResetBall();
    }

    private void ResetScores()
    {
        _p1Score = 0;
        _p2Score = 0;
        UpdateScoreText(_p1Score, _p2Score);
    }

    public void IncrementP1Score()
    {
        _p1Score++;
        UpdateScoreText(_p1Score, _p2Score);
        SetBallPosition();
        _ball.ResetBall();
    }

    public void IncrementP2Score()
    {
        _p2Score++;
        UpdateScoreText(_p1Score, _p2Score);
        SetBallPosition();
        _ball.ResetBall();
    }

    private void UpdateScoreText(int p1Score, int p2Score)
    {
        _scoreText.text = $"{p1Score}:{p2Score}";
    }

    private void SetBallPosition()
    {
        _ball.transform.position = _ballStartingPosition.position;
    }
}