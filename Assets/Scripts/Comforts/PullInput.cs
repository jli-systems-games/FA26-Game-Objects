using UnityEngine;
using UnityEngine.InputSystem;

public class PullInput : MonoBehaviour
{
    public bool locked;

    public int Direction()
    {
        if (locked) return 0;
        Keyboard k = Keyboard.current;
        if (k == null) return 0;
        int dir = 0;
        if (k.aKey.isPressed || k.leftArrowKey.isPressed) dir -= 1;
        if (k.dKey.isPressed || k.rightArrowKey.isPressed) dir += 1;
        return dir;
    }
}