using UnityEngine;

public class Wobble : MonoBehaviour
{
    [SerializeField] float angle = 12f;
    [SerializeField] float speed = 5f;

    void Update()
    {
        transform.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(Time.time * speed) * angle);
    }
}