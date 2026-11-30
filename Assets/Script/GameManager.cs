using UnityEngine;

public class GameManager : MonoBehaviour
{
    public int leftPoint, rightPoint;
    
    public GameObject ball,point;

    public GameObject leftPointTMP,rightPointTMP;


        // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Setup();
    }


    private void Setup()
    {
        ResetScores();

        SetPlayerPosition();

        ball.SetBallPosition();

        ball.ResetBall();

    }

    private void ResetScores(){
        leftPoint = 0;
        rightPoint = 0; 

    }

    private void SetPlayerPosition(){


    }







    // Update is called once per frame
    void Update()
    {
        
    }
}
