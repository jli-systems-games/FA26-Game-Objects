using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class Buzzable : MonoBehaviour
{
    [SerializeField] bool shakeOnBuzz = true;
    [SerializeField] float shakeAmount = 0.1f;
    [SerializeField] float shakeDuration = 0.4f;

    public UnityEvent onBuzz;
    public UnityEvent onFirstBuzz;

    bool buzzedOnce;
    bool shaking;

    public void OnBuzz()
    {
        if (shakeOnBuzz && !shaking) StartCoroutine(Shake());

        if (!buzzedOnce)
        {
            buzzedOnce = true;
            onFirstBuzz.Invoke();
        }
        onBuzz.Invoke();
    }

    IEnumerator Shake()
    {
        shaking = true;
        Vector3 original = transform.localPosition;
        float t = 0f;

        while (t < shakeDuration)
        {
            t += Time.deltaTime;
            float strength = 1f - t / shakeDuration;
            float offset = Mathf.Sin(t * 50f) * shakeAmount * strength;
            transform.localPosition = original + new Vector3(offset, 0f, 0f);
            yield return null;
        }

        transform.localPosition = original;
        shaking = false;
    }
}