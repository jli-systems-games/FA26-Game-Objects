using TMPro;
using UnityEngine;

public class PongGameController : MonoBehaviour
{

    [SerializeField] private Transform _ballStartingPosition;
    [SerializeField] private TMP_Text _scoreText;
    private int _p1Score;
    private int _p2Score;
    
    
#region Unity Behaviour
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
        // this will be on the ball

        //Currently empty functions
        SetBallPosition(_ballStartingPosition.position);
        ResetBall();
    }

    private void ResetBall()
    {
        // Do the logic for starting the game by 
        // putting the ball back
        // launching it
    }

    private void SetBallPosition(Vector3 position)
    {
        // do something with _ballStartingPosition
    }

    private void SetPlayerPositions()
    {
        // Does nothing
    }

    private void ResetScores()
    {
        _p1Score = 0;
        _p2Score = 0;
        UpdateScoreText(_p1Score, _p2Score);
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
        // Dollar sign allows us to interpolate the string
        // i.e. - put the variable inside of the string itself
        _scoreText.text = $"{leftScore}   {rightScore}";
        // instead of leftScore.ToString() + "     " + rightScore.ToString();
    }
    
}
