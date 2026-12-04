using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Carryable : MonoBehaviour
{
    [SerializeField] float followSpeed = 10f;

    Transform target;
    public bool IsCarried => target != null;

    public void Follow(Transform t) { target = t; }
    public void StopFollowing() { target = null; }

    void Update()
    {
        if (target == null) return;
        transform.position = Vector3.Lerp(transform.position, target.position, followSpeed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (IsCarried) return;
        var carrier = other.GetComponentInParent<BeeCarrier>();
        if (carrier != null) carrier.TryPickUp(this);
    }
}