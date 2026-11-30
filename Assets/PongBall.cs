using UnityEngine;
using UnityEngine.Events;

public class PongBall : MonoBehaviour
{
    [SerializeField] private Rigidbody _rigidbody;
    [SerializeField] private UnityEvent ReachedP1Goal = new UnityEvent();
    [SerializeField] private UnityEvent ReachedP2Goal = new UnityEvent();
    private Vector3 _lastVelocity;
    private const float Speed = 10f;

    private void Awake()
    {
        if (_rigidbody == null) _rigidbody = GetComponent<Rigidbody>();
        Collider ballCollider = GetComponent<Collider>();
        foreach (Collider other in FindObjectsByType<Collider>(FindObjectsSortMode.None))
        {
            if (other.gameObject.name == "line" || other.gameObject.name.StartsWith("line ("))
                Physics.IgnoreCollision(ballCollider, other);
        }
        _rigidbody.useGravity = false;
        _rigidbody.constraints = RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezeRotation;
        _rigidbody.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        _rigidbody.interpolation = RigidbodyInterpolation.Interpolate;
    }

    public void ResetBall()
    {
        _rigidbody.angularVelocity = Vector3.zero;
        float horizontal = Random.value < 0.5f ? -1f : 1f;
        _lastVelocity = new Vector3(horizontal, Random.Range(-0.45f, 0.45f), 0f).normalized * Speed;
        _rigidbody.linearVelocity = _lastVelocity;
    }

    private void FixedUpdate()
    {
        if (_rigidbody.linearVelocity.sqrMagnitude > 0.01f)
            _lastVelocity = _rigidbody.linearVelocity;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.contactCount == 0) return;
        Vector3 direction = Vector3.Reflect(_lastVelocity, collision.GetContact(0).normal);
        direction.z = 0f;
        if (Mathf.Abs(direction.x) < 2f)
            direction.x = direction.x < 0f ? -2f : 2f;
        _lastVelocity = direction.normalized * Speed;
        _rigidbody.linearVelocity = _lastVelocity;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("P1")) ReachedP1Goal.Invoke();
        else if (other.gameObject.CompareTag("P2")) ReachedP2Goal.Invoke();
    }
}
