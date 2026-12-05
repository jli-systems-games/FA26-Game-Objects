using UnityEngine;

public class Carryable : MonoBehaviour
{
    [SerializeField] float followSpeed = 10f;

    Transform target;
    BeeCarrier owner;

    public bool IsCarried()
    {
        return target != null;
    }

    public void PickedUpBy(BeeCarrier carrier, Transform slot)
    {
        owner = carrier;
        target = slot;
    }

    public void Consume()
    {
        if (owner != null) owner.Clear();
        gameObject.SetActive(false);
    }

    void Update()
    {
        if (target == null) return;
        transform.position = Vector3.Lerp(transform.position, target.position, followSpeed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (IsCarried()) return;
        BeeCarrier carrier = other.GetComponentInParent<BeeCarrier>();
        if (carrier != null) carrier.TryPickUp(this);
    }
}