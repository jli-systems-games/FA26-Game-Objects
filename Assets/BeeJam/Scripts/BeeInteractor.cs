using UnityEngine;
using UnityEngine.InputSystem;

public class BeeInteractor : MonoBehaviour
{
    [SerializeField] float interactRadius = 1.6f;
    [SerializeField] float holdTime = 1f;

    Interactable current;
    float holdTimer = 0f;
    bool focusDone = false;

    void Update()
    {
        Interactable nearest = FindNearest();

        // if the nearest object changed
        // close the old, open the new one, and reset the hold timer
        if (nearest != current)
        {
            if (current != null)
            {
                current.ShowPrompt(false);
                current.SetPromptScale(1f);
            }
            current = nearest;
            if (current != null) current.ShowPrompt(true);
            holdTimer = 0f;
        }

        if (current == null) return;

        Keyboard kb = Keyboard.current;

        // press E: discover
        if (kb.eKey.wasPressedThisFrame)
        {
            current.Interact();
        }

        // hold E: focus
        // the scale of the prompt become bigger
        if (kb.eKey.isPressed && focusDone == false)
        {
            holdTimer = holdTimer + Time.deltaTime;
            current.SetPromptScale(1f + holdTimer / holdTime * 0.6f);

            if (holdTimer >= holdTime)
            {
                focusDone = true;
                current.SetPromptScale(1f);
                current.Focus();
            }
        }

        // release E: reset the hold timer and the scale of the prompt
        if (kb.eKey.wasReleasedThisFrame)
        {
            holdTimer = 0f;
            focusDone = false;
            current.SetPromptScale(1f);
        }
    }

    Interactable FindNearest()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, interactRadius);
        Interactable best = null;
        float bestDistance = 9999f;

        foreach (Collider2D hit in hits)
        {
            Interactable it = hit.GetComponentInParent<Interactable>();
            if (it == null) continue;

            float d = Vector2.Distance(transform.position, it.transform.position);
            if (d < bestDistance)
            {
                bestDistance = d;
                best = it;
            }
        }
        return best;
    }
}