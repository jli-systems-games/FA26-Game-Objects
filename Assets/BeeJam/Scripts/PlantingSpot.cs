using UnityEngine;
using UnityEngine.Events;

public class PlantingSpot : MonoBehaviour
{
    [SerializeField] BeeCarrier carrier;
    [SerializeField] Carryable seed;

    public UnityEvent onPlanted;
    public UnityEvent onNoSeed;  

    public static bool HasPlanted { get; private set; }

    void Awake()
    {
        HasPlanted = false;
    }

    public void TryPlant()
    {
        if (HasPlanted) return;

        if (carrier.Current == seed)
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