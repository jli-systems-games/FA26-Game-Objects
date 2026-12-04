using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Collider2D))]
public class Draggable : MonoBehaviour
{
    [SerializeField] bool onlyWhenCarried = true;

    Collider2D col;
    Carryable carryable;
    bool dragging;
    Vector3 grabOffset;

    void Awake()
    {
        col = GetComponent<Collider2D>();
        carryable = GetComponent<Carryable>();
    }

    void Update()
    {
        var mouse = Mouse.current;
        if (mouse == null) return;
        Vector3 mouseWorld = MouseWorld(mouse);

        if (!dragging && mouse.leftButton.wasPressedThisFrame)
        {
            bool allowed = !onlyWhenCarried || (carryable != null && carryable.IsCarried);
            if (allowed && col.OverlapPoint(mouseWorld))
            {
                dragging = true;
                grabOffset = transform.position - mouseWorld;
                if (carryable) carryable.Pause(true);
            }
        }

        if (dragging)
        {
            transform.position = mouseWorld + grabOffset;
            if (mouse.leftButton.wasReleasedThisFrame)
            {
                dragging = false;
                TryDrop();
            }
        }
    }

    void TryDrop()
    {
        foreach (var slot in FindObjectsByType<DropSlot>(FindObjectsSortMode.None))
        {
            if (slot.TryAccept(this)) return;
        }

        if (carryable) carryable.Pause(false);
    }

    static Vector3 MouseWorld(Mouse mouse)
    {
        Vector3 p = Camera.main.ScreenToWorldPoint(mouse.position.ReadValue());
        p.z = 0f;
        return p;
    }
}