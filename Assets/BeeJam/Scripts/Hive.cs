using UnityEngine;
using UnityEngine.Events;

public class Hive : MonoBehaviour
{
    [SerializeField] ItemReceiver plantingSpot;

    public UnityEvent onEnterReady;
    public UnityEvent onEnterTooEarly;

    bool entered = false;

    public void TryEnter()
    {
        if (entered) return;

        if (plantingSpot.done)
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