using UnityEngine;
using UnityEngine.Events;

public class DropSlot : MonoBehaviour
{
    [SerializeField] Draggable acceptedItem;
    [SerializeField] float acceptRadius = 0.6f;
    public UnityEvent onAccepted;

    bool filled;

    public bool TryAccept(Draggable item)
    {
        if (filled || item != acceptedItem) return false;
        if (Vector2.Distance(item.transform.position, transform.position) > acceptRadius) return false;

        filled = true;
        var c = item.GetComponent<Carryable>();
        if (c) c.Consume();
        else item.gameObject.SetActive(false);

        onAccepted.Invoke();
        return true;
    }


    void OnDrawGizmos()
    {
        Gizmos.color = new Color(0.53f, 0.46f, 0.6f);
        Gizmos.DrawWireSphere(transform.position, acceptRadius);
    }
}