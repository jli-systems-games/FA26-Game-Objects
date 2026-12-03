using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class BeeBuzz : MonoBehaviour
{
    [SerializeField] float buzzRadius = 2f;
    [SerializeField] float cooldown = 0.4f;
    [SerializeField] SpriteRenderer buzzRing;

    float lastBuzzTime = -999f;

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;

        if (kb.spaceKey.wasPressedThisFrame && Time.time - lastBuzzTime >= cooldown)
        {
            lastBuzzTime = Time.time;
            DoBuzz();
        }
    }

    void DoBuzz()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, buzzRadius);
        foreach (var hit in hits)
        {
            var b = hit.GetComponentInParent<Buzzable>();
            if (b != null) b.OnBuzz();
        }

        if (buzzRing) StartCoroutine(ShowRing());
    }

    IEnumerator ShowRing()
    {
        float duration = 0.25f;
        float t = 0f;
        Color c = buzzRing.color;
        buzzRing.gameObject.SetActive(true);

        while (t < duration)
        {
            t += Time.deltaTime;
            float k = t / duration;
            buzzRing.transform.position = transform.position;
            float size = buzzRadius * 2f * k;
            buzzRing.transform.localScale = new Vector3(size, size, 1f);
            c.a = 0.5f * (1f - k);
            buzzRing.color = c;
            yield return null;
        }

        buzzRing.gameObject.SetActive(false);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0.64f, 0.6f, 0.69f);
        Gizmos.DrawWireSphere(transform.position, buzzRadius);
    }
}