using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

public class GameController : MonoBehaviour
{
    [SerializeField] private PongBall _ball;
    [SerializeField] private TMP_Text _scoreText;
    [SerializeField] private Transform _ballStartingPosition;
    private int _P1Score;
    private int _P2Score;
    private void Start()
    {
        Setup();
    }
    private void Setup()
    {
        ResetScore();
        SetPlayerPositions();

        SetBallPosition(_ballStartingPosition.position);
        _ball.ReachedP1Goal.AddListener(incrementP1Score);
        _ball.ReachedP2Goal.AddListener(incrementP2Score);
        _ball.ResetBall();
    }
    private void SetBallPosition (Vector3 position)
    {
        
    }
    private void ResetScore()
    {
        _P1Score = 0;
        _P2Score = 0;
        UpdateScoreText(_P1Score, _P2Score);

    }

    private void incrementP1Score()
    {
        _P1Score++;
        UpdateScoreText(_P1Score, _P2Score);
    }

    private void incrementP2Score()
    {
        _P2Score++;
        UpdateScoreText(_P1Score, _P2Score);
    }

private void UpdateScoreText(int leftScore, int rightScore)
    {
            _scoreText.text = $"{leftScore} : {rightScore}";
    }
private void SetPlayerPositions()
    { 

    }

}
