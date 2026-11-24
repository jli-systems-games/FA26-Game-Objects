using UnityEngine;
using UnityEngine.InputSystem;

public class MainCharacter : MonoBehaviour
{
    public float speed = 5f;
    public static Vector3 MainCharacterPosition;
    private InputAction move;

    private CharacterController controller;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        move = GetComponent<PlayerInput>().actions["Move"];
    }

    void Update()
    {
        Vector2 direction = move.ReadValue<Vector2>();
        Vector3 movement = new Vector3(direction.x, 0f, direction.y);

        controller.Move(movement * speed * Time.deltaTime);
        MainCharacterPosition = transform.position;
    }

}