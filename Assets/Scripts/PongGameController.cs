using TMPro;
using UnityEngine;

public class PongGameController : MonoBehaviour
{
    [SerializeField] private PongBall _ball;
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
    
    // Resets the ball's position, game scores
    // Tells ball to reset
    // listens to the ball's events with AddListener()
    private void Setup()
    {
        ResetScores();
        SetPlayerPositions();
        
        // Listen to Unity Events for scoring
        _ball.ReachedP1Goal.AddListener(IncrementP2Score);
        _ball.ReachedP2Goal.AddListener(IncrementP1Score);

        //Currently empty functions
        _ball.SetBallStartingPosition(_ballStartingPosition.position);
        ResetBall();
    }

    // Tells ball to reset
    private void ResetBall()
    {
        // Do the logic for starting the game by 
        // putting the ball back
        // launching it
        _ball.ResetBall();
    }

    // Sets the ball starting position
    private void SetBallPosition(Vector3 position)
    {
        // do something with _ballStartingPosition
    }

    // Does nothing
    private void SetPlayerPositions()
    {
        // Does nothing
    }

    // Sets both scores to 0
    // Updates the ui
    private void ResetScores()
    {
        _p1Score = 0;
        _p2Score = 0;
        UpdateScoreText(_p1Score, _p2Score);
    }

    // Add to the score and also update UI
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
