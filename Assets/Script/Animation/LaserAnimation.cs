using UnityEngine;

public class LaserAnimation : MonoBehaviour
{
    public GameObject model1;
    public GameObject model2;

    private float timer;

    void OnEnable()
    {
        timer = 0f;
        model1.SetActive(true);
        model2.SetActive(false);
    }

    void Update()
    {
        timer += Time.deltaTime;

        bool showModel2 = timer % 0.2f >= 0.1f;
        model1.SetActive(!showModel2);
        model2.SetActive(showModel2);
    }
}