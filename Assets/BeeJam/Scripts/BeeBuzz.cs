using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class BeeBuzz : MonoBehaviour
{
    [SerializeField] float buzzRadius = 2.5f;
    [SerializeField] float cooldown = 0.4f;
    [SerializeField] SpriteRenderer buzzRing;

    float lastBuzzTime = -999f;

    void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame && Time.time - lastBuzzTime >= cooldown)
        {
            lastBuzzTime = Time.time;
            DoBuzz();
        }
    }

    void DoBuzz()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, buzzRadius);
        foreach (Collider2D hit in hits)
        {
            Buzzable b = hit.GetComponentInParent<Buzzable>();
            if (b != null) b.OnBuzz();
        }
        StartCoroutine(ShowRing());
    }

    IEnumerator ShowRing()
    {
        buzzRing.gameObject.SetActive(true);
        float t = 0f;
        while (t < 0.25f)
        {
            t = t + Time.deltaTime;
            float size = buzzRadius * 2f * (t / 0.25f);
            buzzRing.transform.position = transform.position;
            buzzRing.transform.localScale = new Vector3(size, size, 1f);
            yield return null;
        }
        buzzRing.gameObject.SetActive(false);
    }
}