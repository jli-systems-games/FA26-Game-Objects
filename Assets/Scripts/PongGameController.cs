 using System;
using TMPro;
using UnityEngine;
using Random = UnityEngine.Random;

public class PongGameController : MonoBehaviour
{
    [SerializeField] private PongBall _ball;
    [SerializeField] private TMP_Text _scoreText;

    [SerializeField] private Transform _ballStartPosition;
    [SerializeField] private Transform _p1StartPosition;
    [SerializeField] private Transform _p2StartPosition;
    private int[] _angleIncrements = new[] { -3, -2, -1, 0, 1, 2, 3 };

    private int _p1Score, _p2Score;
    private void Start()
    {
        Setup();
    }
    
    private void Setup()
    {
        // reset scores
        ResetScores();
        
        // reset Position
        SetPlayerPositions();
        
        //register to the ball's events
        _ball.ReachedP1ScoringZone.AddListener(IncrementP1Score);
        _ball.ReachedP2ScoringZone.AddListener(IncrementP2Score);
        _ball.SetStartingPosition(_ballStartPosition.position);
        _ball.ResetBall();
    }

    private void SetPlayerPositions()
    {
        // Nothing for now
    }

    private void ResetGame()
    {
        // Nothing for now
    }

    private void ResetScores()
    {
        _p1Score = 0;
        _p2Score = 0;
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
        _scoreText.text = $"{leftScore} : {rightScore}";
    }
}
