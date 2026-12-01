using UnityEngine;

public class Welt : MonoBehaviour
{
    public bool canBecomeItchy = true;
    public float minDelay = 2f;
    public float maxDelay = 5f;
    [Range(0f, 1f)] public float itchChance = 0.6f;

    void Start()
    {
        transform.rotation = Quaternion.Euler(0, 0, Random.Range(0f, 180f)); // random direction
        if (canBecomeItchy)
            Invoke(nameof(TryBecomeItchy), Random.Range(minDelay, maxDelay));
    }

    void TryBecomeItchy()
    {
        if (Random.value < itchChance)
            GameManager.Instance.SpawnItchSpot(transform.position);
    }
}