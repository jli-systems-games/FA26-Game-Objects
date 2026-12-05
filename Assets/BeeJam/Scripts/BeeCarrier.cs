using UnityEngine;

public class BeeCarrier : MonoBehaviour
{
    [SerializeField] Transform carrySlot;

    public Carryable current;

    public bool TryPickUp(Carryable item)
    {
        // if bee already carry something, cannot pick up another one
        if (current != null) return false;
        current = item;
        item.PickedUpBy(this, carrySlot);
        return true;
    }

    public void Clear()
    {
        current = null;
    }
}