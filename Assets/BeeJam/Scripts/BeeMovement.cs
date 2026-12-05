using UnityEngine;
using UnityEngine.InputSystem;

public class BeeMovement : MonoBehaviour
{
    [SerializeField] float maxSpeed = 6f;
    [SerializeField] float acceleration = 30f;
    [SerializeField] float deceleration = 20f;

    Rigidbody2D rb;
    SpriteRenderer sr;
    Vector2 input;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        Keyboard kb = Keyboard.current;
        float x = 0f;
        float y = 0f;
        if (kb.aKey.isPressed) x = x - 1f;
        if (kb.dKey.isPressed) x = x + 1f;
        if (kb.sKey.isPressed) y = y - 1f;
        if (kb.wKey.isPressed) y = y + 1f;

        // normalize the speed of diagonal movement
        input = new Vector2(x, y).normalized;

        if (x < 0) sr.flipX = true;
        if (x > 0) sr.flipX = false;
    }

    void FixedUpdate()
    {
        Vector2 targetVelocity = input * maxSpeed;
        
        float rate;
        if (input == Vector2.zero) rate = deceleration;
        else rate = acceleration;

        rb.linearVelocity = Vector2.MoveTowards(rb.linearVelocity, targetVelocity, rate * Time.fixedDeltaTime);
    }
}