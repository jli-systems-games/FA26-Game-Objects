using UnityEngine;

public class BeeCarrier : MonoBehaviour
{
    [SerializeField] Transform carrySlot;

    public Carryable Current { get; private set; }

    public bool TryPickUp(Carryable item)
    {
        if (Current != null) return false;
        Current = item;
        item.PickedUpBy(this, carrySlot);
        return true;
    }


    public void Clear()
    {
        Current = null;
    }

    public Transform CarrySlot => carrySlot;
}