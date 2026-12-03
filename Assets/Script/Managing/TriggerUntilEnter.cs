using UnityEngine;

public class TriggerUntilEnter : MonoBehaviour
{
    public GameObject target;

    void Start()
    {
        target.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        target.SetActive(true);
    }
}