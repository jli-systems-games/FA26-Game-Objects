using UnityEngine;
using UnityEngine.Events;

public class ball2 : MonoBehaviour
{

    [SerializeField] private Rigidbody _rigidbody;

    public UnityEvent ReachedP1Goal;
    public UnityEvent ReachedP2Goal;


    private Vector3 _startingPosition;

    private int[] _verticalSpeeds = new[]{-30,-20,-18,0,10,20,30};


public void ResetBall()

    {
        _rigidbody.linearVelocity = Vector3.zero;

        bool isLeft = UnityEngine.Random.Range(0,2)>.5;
        float horizontalSpeed = 10;

        if (isLeft)
        {
            horizontalSpeed = -horizontalSpeed;
        }


        _rigidbody.linearVelocity = new Vector3(horizontalSpeed,0,0);

        // if(UnityEngine.Random.Range(0,2)>.5){
        //  horizontalSpeed = -horizontalSpeed;
        // }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("P!"))
        {
            ReachedP2Goal.Invoke();
            ResetBall();
        }

        if (other.gameObject.CompareTag("P2"))
        {
            ReachedP1Goal.Invoke();
            ResetBall();
        }


        Vector3 currentVelocity = _rigidbody.linearVelocity;

        if (other.gameObject.CompareTag("Paddle"))
        {
            // int randomVerticalIndex = Random.Range(0,_verticalSpeeds.LLength)
             
        }



    }

}
