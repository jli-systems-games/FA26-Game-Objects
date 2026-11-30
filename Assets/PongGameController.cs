using UnityEditor.PackageManager.Requests;
using UnityEngine;

public class PongGameController : MonoBehaviour
{
    private void Setup()
    {
        ResetScores();
        SetPlayerPositions();

        SetBallPosition();
        ResetBall();
    }
    private void SetPlayerPositions()
    {
        
    }
    private void ResetScores()
    {
        _p1Score = 0;
        _p2Score = 0;
        UpdateScoreText(_p1Score, _p2Score);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
