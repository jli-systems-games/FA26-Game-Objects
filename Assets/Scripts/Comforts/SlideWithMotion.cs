using UnityEngine;

public class SlideWithMotion : MonoBehaviour
{
    public PullMotion motion;
    public float amount = -3f;

    Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        Vector3 p = startPos;
        p.x += motion.x * amount;
        transform.position = p;
    }
}