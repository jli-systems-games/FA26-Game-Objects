using UnityEngine;
using UnityEngine.InputSystem;

// Reads A / D (and the arrow keys). Returns -1 for left, 1 for right, 0 for none or both.
public class ComfortsInput : MonoBehaviour
{
    [System.NonSerialized] public bool locked;

    public int Direction
    {
        get
        {
            Keyboard k = Keyboard.current;
            if (locked || k == null || !Application.isFocused) return 0;
            int left = k.aKey.isPressed || k.leftArrowKey.isPressed ? 1 : 0;
            int right = k.dKey.isPressed || k.rightArrowKey.isPressed ? 1 : 0;
            return right - left;
        }
    }
}
