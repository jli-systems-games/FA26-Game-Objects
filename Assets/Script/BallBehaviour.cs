using UnityEngine;
using UnityEngine.Events;

public class BallBehaviour : MonoBehaviour
{   
    public GameObject ball,point;
    [SerializeField] private Rigidbody _rigidbody;

    private int[] _verticalSpeeds = new []{
        -30,-40,-20,20,40,30
    };

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        SetBallPosition();
        ResetBall();
        _rigidbody.linearVelocity = Vector3.zero;

        bool isLeft = Random.Range(0,2)>0.5;

        float horizontalSpeed = 10;
        if (isLeft){
        horizontalSpeed = -horizontalSpeed ;
        }

        int randomVerticalIndex = Random.Range(0,_verticalSpeeds.Length);
        float verticalSpeed = _verticalSpeeds[randomVerticalIndex];


    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Pleft")){}
        {
            ResetBall();
            GameManager.leftPoint ++;
        }
        if (other.CompareTag("Pright"))
        {
            SetBallPosition();
            GameManager.rightPoint ++;
        }
        if (other.CompareTag("Paddel"))
        {
            
        }
        if (other.CompareTag("Boundaries"))
        {

        }

    }

    private void SetBallPosition(){
        ball.transform.position = point.transform.position;
        ball.transform.rotation = point.transform.rotation;

    }
    private void ResetBall(){
        _rigidbody.linearVelocity = Vector3.zero;
        _rigidbody.linearVelocity = ();

    }

}
