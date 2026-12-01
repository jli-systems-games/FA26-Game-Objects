using UnityEngine;

public class ItchSpot : MonoBehaviour
{
    // how much back-and-forth rubbing it takes
    public float scratchNeeded = 2f;
    [HideInInspector] public float scratchProgress = 0f;

    Vector3 baseScale;

    void Start()
    {
        baseScale = transform.localScale;
    }

    void Update()
    {
        // pulse so the player can see "this spot itches"
        float pulse = 1f + Mathf.Sin(Time.time * 8f) * 0.15f;
        transform.localScale = baseScale * pulse;
    }
}