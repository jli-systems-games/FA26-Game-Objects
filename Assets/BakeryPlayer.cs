using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

[RequireComponent(typeof(SpriteRenderer))]
public class BakeryPlayer : MonoBehaviour
{
    public float speed = 2f;
    public float leftLimit = -4.5f;
    public float rightLimit = 4.5f;
    public bool canMove = true;
    public bool wearingUniform = false;

    public Sprite homeIdle;
    public Sprite workIdle;
    public Sprite[] homeWalk;
    public Sprite[] workWalk;
    public float framesPerSecond = 8f;

    private SpriteRenderer character;
    private float animationTime;

    void Awake()
    {
        character = GetComponent<SpriteRenderer>();
        ShowIdle();
    }

    void Update()
    {
        float direction = 0f;
        if (canMove)
        {
#if ENABLE_INPUT_SYSTEM
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null)
            {
                if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) direction -= 1f;
                if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) direction += 1f;
            }
#else
            if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) direction -= 1f;
            if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) direction += 1f;
#endif
        }

        Vector3 position = transform.position;
        float oldX = position.x;
        position.x = Mathf.Clamp(position.x + direction * speed * Time.deltaTime, leftLimit, rightLimit);
        transform.position = position;

        if (direction != 0f) character.flipX = direction < 0f;
        bool moving = !Mathf.Approximately(oldX, position.x);
        Sprite[] frames = wearingUniform ? workWalk : homeWalk;

        if (moving && frames != null && frames.Length > 0)
        {
            animationTime += Time.deltaTime;
            int frame = Mathf.FloorToInt(animationTime * framesPerSecond) % frames.Length;
            if (frames[frame] != null) character.sprite = frames[frame];
        }
        else
        {
            animationTime = 0f;
            ShowIdle();
        }
    }

    public void ChangeOutfit(bool putOnUniform)
    {
        wearingUniform = putOnUniform;
        animationTime = 0f;
        ShowIdle();
    }

    private void ShowIdle()
    {
        Sprite idle = wearingUniform ? workIdle : homeIdle;
        if (idle != null) character.sprite = idle;
    }
}
