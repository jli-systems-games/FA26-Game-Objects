using UnityEngine;
using UnityEngine.InputSystem;

public class BeeVision : MonoBehaviour
{
    public static bool IsOn = false;

    void Awake()
    {
        IsOn = false;
    }
    
    void Update()
    {
        if (Keyboard.current.qKey.wasPressedThisFrame)
        {
            IsOn = !IsOn;
        }
    }
}