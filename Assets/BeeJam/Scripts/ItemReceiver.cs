using UnityEngine;
using UnityEngine.Events;

public class ItemReceiver : MonoBehaviour
{
    [SerializeField] BeeCarrier carrier;
    [SerializeField] Carryable item;
    // the item the bee has to carry

    public UnityEvent onReceived;
    public UnityEvent onMissing;
    // received: the bee has the item
    // missing: the bee does not have the item

    public bool done = false;

    public void TryReceive()
    {
        if (done) return;

        if (carrier.current == item)
        {
            item.Consume();
            done = true;
            onReceived.Invoke();
        }
        else
        {
            onMissing.Invoke();
        }
    }
}