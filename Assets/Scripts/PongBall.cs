using System;
using UnityEngine;
using UnityEngine.Events;

public class PongBall : MonoBehaviour
{
    [SerializeField] private float _initialBallSpeed = 5;
    [SerializeField] private float _startingVerticalSpeed = 5;
    [SerializeField] private Rigidbody _rigidbody;
    public UnityEvent ReachedP1ScoringZone;
    public UnityEvent ReachedP2ScoringZone;

    [SerializeField] private AudioClip _ballOnPaddleClip;
    [SerializeField] private AudioClip _ballOnWallClip;
    [SerializeField] private AudioClip _ballOnScoreClip;
    [SerializeField] private AudioSource _audioSource;

    private const string P1_SCORING_ZONE_TAG = "P1Scoring";
    private const string P2_SCORING_ZONE_TAG = "P2Scoring";
    private const string PADDLE_TAG = "PaddleTag";
    private int[] _angleIncrements = new[] { -3, -2, -1, 0, 1, 2, 3 };
    private Vector3 _startingPosition;

    public void SetStartingPosition(Vector3 startingPosition)
    {
        _startingPosition = startingPosition;
    }

    public void ResetBall()
    {
        SetBallPosition(_startingPosition);
        
        int randomIncrement = _angleIncrements[UnityEngine.Random.Range(0, _angleIncrements.Length)];
        // multiply the random increment by the height.
        float startingYSpeed = _startingVerticalSpeed * (float)randomIncrement;
        // Determines a random direction
        float leftOrRight = UnityEngine.Random.Range(0, 2) > .5 ? _initialBallSpeed : -_initialBallSpeed;
        SetBallSpeed(new Vector3(leftOrRight, startingYSpeed, 0));
    }
    private void Start()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }

    private void SetBallSpeed(Vector3 speedToSet)
    {
        _rigidbody.linearVelocity = speedToSet;
    }

    private void SetBallPosition(Vector3 ballPosition)
    {
        _rigidbody.position = ballPosition;
    }

    // The ball requires it be a trigger for simplicity sake otherwise you need to do some trickery with materials
    // or worse, track speeds
    private void OnTriggerEnter(Collider other)
    {
        // Check Scoring Triggers
        if (other.gameObject.CompareTag(P1_SCORING_ZONE_TAG))
        {
            ReachedP1ScoringZone.Invoke();
            _audioSource.PlayOneShot(_ballOnScoreClip);
            ResetBall();
            return;
        }

        if (other.gameObject.CompareTag(P2_SCORING_ZONE_TAG))
        {
            ReachedP2ScoringZone.Invoke();
            _audioSource.PlayOneShot(_ballOnScoreClip);
            ResetBall();
            return;
        }
        
        // Check collision behaviours.
        Vector3 currentVelocity = _rigidbody.linearVelocity;
        if (other.gameObject.CompareTag(PADDLE_TAG))
        {
            // depending on the distance of the hit relative to the center, we should make the bounce back more or less horizontal
            float verticalSpeed = GetVerticalSpeedFromHit(other.gameObject);
            //Collision is with a player paddle
            // Determine new direction.
            Vector3 direction = new Vector3(
                -currentVelocity.x, // reverse course
                verticalSpeed,
                currentVelocity.z);
            
            // Maintain magnitude
             _rigidbody.linearVelocity = currentVelocity.magnitude* direction.normalized;
            _audioSource.PlayOneShot(_ballOnPaddleClip);
        }
        else
        {
            // Just reflect vertically on wall hit
            _rigidbody.linearVelocity = 
                new Vector3(
                    currentVelocity.x, 
                    -currentVelocity.y, // flipped y since the only thing it can collide with is the top and bottom
                    currentVelocity.z
                );
            _audioSource.PlayOneShot(_ballOnWallClip);
        }
        
    }

    // a way to pick from the same angle increments in the base set
    private float GetVerticalSpeedFromHit(GameObject hitPaddle)
    {
        float distanceFromCenterHit = transform.position.y - hitPaddle.transform.position.y;
        // the more distant we are from the center the more we should reach out from the center
        int angleIncrementIndex =  3 + (int)Math.Clamp(Math.Round(4f*distanceFromCenterHit),-3,3);
        return _angleIncrements[angleIncrementIndex];
    }
}
