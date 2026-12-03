using UnityEngine;
using UnityEngine.InputSystem;

public class BeeInteractor : MonoBehaviour
{
    [SerializeField] float interactRadius = 1.2f;

    Interactable current;

    void Update()
    {
        Interactable nearest = FindNearest();


        if (nearest != current)
        {
            if (current) current.ShowPrompt(false);
            current = nearest;
            if (current) current.ShowPrompt(true);
        }

        var kb = Keyboard.current;
        if (current && kb != null && kb.eKey.wasPressedThisFrame)
        {
            current.Interact();
        }
    }

    Interactable FindNearest()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, interactRadius);
        Interactable best = null;
        float bestDist = float.MaxValue;

        foreach (var hit in hits)
        {
            var it = hit.GetComponentInParent<Interactable>();
            if (it == null) continue;

            float d = Vector2.Distance(transform.position, it.transform.position);
            if (d < bestDist)
            {
                bestDist = d;
                best = it;
            }
        }
        return best;
    }


    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactRadius);
    }
}