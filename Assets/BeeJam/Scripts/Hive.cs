using UnityEngine;
using UnityEngine.Events;

public class Hive : MonoBehaviour
{
    public UnityEvent onEnterReady;
    public UnityEvent onEnterTooEarly;

    bool entered;

    public void TryEnter()
    {
        if (entered) return;

        if (PlantingSpot.HasPlanted)
        {
            entered = true;
            onEnterReady.Invoke();
        }
        else
        {
            onEnterTooEarly.Invoke();
        }
    }
}