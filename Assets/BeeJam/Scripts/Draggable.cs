using UnityEngine;
using UnityEngine.InputSystem;

public class Draggable : MonoBehaviour
{
    // the slot that drag the object to
    [SerializeField] DropSlot slot;

    Collider2D col;
    Carryable carryable;
    bool dragging = false;

    void Awake()
    {
        col = GetComponent<Collider2D>();
        carryable = GetComponent<Carryable>();
    }

    void Update()
    {
        // the mouse position = the world position
        Vector3 mouse = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        mouse.z = 0f;

        // if left mouse pressed & carried & the mouse is on the object, then start dragging
        if (Mouse.current.leftButton.wasPressedThisFrame && carryable.IsCarried() && col.OverlapPoint(mouse))
        {
            dragging = true;
            carryable.Pause(true);
        }

        if (dragging)
        {
            transform.position = mouse;

            if (Mouse.current.leftButton.wasReleasedThisFrame)
            {
                dragging = false;
                bool accepted = slot.TryAccept(this);
                if (accepted == false) carryable.Pause(false);
            }
        }
    }
}