using UnityEngine;

public class Stun : MonoBehaviour
{
    public GameObject damagePopup;
    public float stunTime = 1f;

    private float stunTimeLeft;
    private Vector3 stunPosition;

    void OnEnable()
    {
        stunTimeLeft = 0f;
        damagePopup.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("PlayerAttack")) return;
        if (stunTime <= 0f) return;

        if (stunTimeLeft <= 0f)
            stunPosition = transform.position;

        stunTimeLeft = stunTime;
        damagePopup.SetActive(true);
    }

    void LateUpdate()
    {
        if (stunTimeLeft <= 0f) return;

        transform.position = stunPosition;
        stunTimeLeft -= Time.deltaTime;

        if (stunTimeLeft <= 0f)
            damagePopup.SetActive(false);
    }
}