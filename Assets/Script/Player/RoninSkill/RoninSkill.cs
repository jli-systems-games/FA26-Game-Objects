using UnityEngine;
using UnityEngine.InputSystem;

public class RoninSkill : MonoBehaviour
{
    public CharacterController player;
    public GameObject slashEffect;

    public float dashDistance = 3f;
    public float invincibleTime = 0.2f;
    public float effectTime = 0.1f;

    private InputAction move;
    private Vector3 lastMoveDirection = Vector3.forward;
    private float timer;

    public float CD = 10f;
    private float cdTimer = 0f;

    public GameObject cdCover;

    void OnEnable()
    {
        move = player.GetComponent<PlayerInput>().actions["Move"];
        slashEffect.SetActive(false);
        timer = 0f;
        cdTimer = 0f;
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;

        if (cdTimer > 0f)
            cdTimer -= Time.deltaTime;

        if (slashEffect.activeSelf)
        {
            timer += Time.deltaTime;

            if (timer >= effectTime)
            {
                slashEffect.SetActive(false);
                cdTimer = CD;
            }
        }

        if (!player.enabled) return;

        // record last direction
        Vector2 direction = move.ReadValue<Vector2>();

        if (direction != Vector2.zero)
        {
            lastMoveDirection = new Vector3(direction.x, 0f, direction.y).normalized;
        }

        if (cdTimer > 0f || slashEffect.activeSelf) return;

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            if (CharacterHealth.invincibleTime < invincibleTime)
                CharacterHealth.invincibleTime = invincibleTime;

            player.Move(lastMoveDirection * dashDistance);

            slashEffect.transform.rotation = Quaternion.LookRotation(lastMoveDirection);
            timer = 0f;
            slashEffect.SetActive(true);
        }
    }

    void LateUpdate()
    {
        float scale = Mathf.Max(0f, cdTimer / CD);
        cdCover.transform.localScale = new Vector3(scale, scale, 1f);
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Portal") ) return;
        cdTimer = 0f;

    }
}