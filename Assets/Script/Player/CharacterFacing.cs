using UnityEngine;
using UnityEngine.InputSystem;

public class CharacterFacing : MonoBehaviour
{
    private InputAction move;

    void Start()
    {
        move = GetComponent<PlayerInput>().actions["Move"];
    }

    void LateUpdate()
    {
        if (Time.timeScale == 0f) return;

        Vector2 input = move.ReadValue<Vector2>();
        if (input == Vector2.zero) return;

        float y;

        if      (input.x > 0 && input.y > 0) y = 45f;   // 右上
        else if (input.x > 0 && input.y < 0) y = 135f;  // 右下
        else if (input.x < 0 && input.y < 0) y = 225f;  // 左下
        else if (input.x < 0 && input.y > 0) y = 315f;  // 左上
        else if (input.x > 0)                y = 90f;   // 右
        else if (input.x < 0)                y = 270f;  // 左
        else if (input.y > 0)                y = 0f;    // 上
        else                                 y = 180f;  // 下

        transform.eulerAngles = new Vector3(0f, y, 0f);
    }
}