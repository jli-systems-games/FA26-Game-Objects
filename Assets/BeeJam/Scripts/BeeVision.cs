using UnityEngine;
using UnityEngine.InputSystem;

public class BeeVision : MonoBehaviour
{
    public static bool IsOn { get; private set; }

    void Awake()
    {
        IsOn = false;
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb != null && kb.qKey.wasPressedThisFrame)
        {
            IsOn = !IsOn;
        }
    }
}