using UnityEngine;

public class DisappearOnTime : MonoBehaviour
{
    public float duration = 1f;
    private float timer = 0f;

    void OnEnable()
    {
        timer = 0f;
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= duration)
            gameObject.SetActive(false);
    }
}