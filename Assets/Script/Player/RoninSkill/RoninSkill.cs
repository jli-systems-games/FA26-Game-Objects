using UnityEngine;
using UnityEngine.InputSystem;

public class RoninSkill : MonoBehaviour
{
    public CharacterController player;
    public GameObject slashEffect;

    public Transform slashPivot;

    public float dashDistance = 3f;
    public float invincibleTime = 0.2f;
    public float effectTime = 0.1f;

    private InputAction move;
    private Vector3 lastMoveDirection = Vector3.forward;
    private float timer;

    void OnEnable()
    {
        move = player.GetComponent<PlayerInput>().actions["Move"];
        slashEffect.SetActive(false);
        timer = 0f;
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;

        if (slashEffect.activeSelf)
        {
            timer += Time.deltaTime;

            if (timer >= effectTime)
                slashEffect.SetActive(false);
                slashPivot.rotation = Quaternion.LookRotation(lastMoveDirection);
                slashEffect.SetActive(true);
        }

        if (!player.enabled) return;
            // record last direction
        Vector2 direction = move.ReadValue<Vector2>();

        if (direction != Vector2.zero)
        {
            lastMoveDirection = new Vector3(direction.x, 0f, direction.y).normalized;
        }

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            if (CharacterHealth.invincibleTime < invincibleTime)
                CharacterHealth.invincibleTime = invincibleTime;

            player.Move(lastMoveDirection * dashDistance);

            slashEffect.SetActive(true);
            timer = 0f;
        }
    }
}