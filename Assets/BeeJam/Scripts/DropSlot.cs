using UnityEngine;
using UnityEngine.Events;

public class DropSlot : MonoBehaviour
{
    [SerializeField] float acceptRadius = 0.8f;
    public UnityEvent onAccepted;

    bool filled = false;

    public bool TryAccept(Draggable item)
    {
        if (filled) return false;

        float distance = Vector2.Distance(item.transform.position, transform.position);
        // if the item too far, cannot accept it
        if (distance > acceptRadius) return false;

        filled = true;
        item.GetComponent<Carryable>().Consume();
        onAccepted.Invoke();
        return true;
    }
}