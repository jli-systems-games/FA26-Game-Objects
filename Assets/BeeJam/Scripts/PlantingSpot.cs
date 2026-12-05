using UnityEngine;
using UnityEngine.Events;

public class PlantingSpot : MonoBehaviour
{
    [SerializeField] BeeCarrier carrier;
    [SerializeField] Carryable seed;

    public UnityEvent onPlanted;
    public UnityEvent onNoSeed;

    public static bool HasPlanted = false;

    void Awake()
    {
        HasPlanted = false;
    }

    public void TryPlant()
    {
        if (HasPlanted) return;

        if (carrier.current == seed)
        {
            seed.Consume();
            HasPlanted = true;
            onPlanted.Invoke();
        }
        else
        {
            onNoSeed.Invoke();
        }
    }
}