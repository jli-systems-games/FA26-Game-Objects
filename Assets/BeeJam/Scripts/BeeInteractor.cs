using UnityEngine;
using UnityEngine.InputSystem;

public class BeeInteractor : MonoBehaviour
{
    [SerializeField] float interactRadius = 1.6f;

    Interactable current;

    void Update()
    {
        Interactable nearest = FindNearest();

        // if the nearest interactable object changed, 
        // close the old one and open the new one
        if (nearest != current)
        {
            if (current != null) current.ShowPrompt(false);
            current = nearest;
            if (current != null) current.ShowPrompt(true);
        }

        if (current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            current.Interact();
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