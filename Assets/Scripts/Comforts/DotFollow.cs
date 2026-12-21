using UnityEngine;

public class DotFollow : MonoBehaviour
{
    public PullMotion motion;
    public Transform comfortA;
    public Transform comfortB;
    public float shake = 0.04f;

    void Update()
    {
        float t = (motion.x + 1f) / 2f;
        Vector3 pos = Vector3.LerpUnclamped(comfortA.position, comfortB.position, t);
        float s = Mathf.Min(motion.strain, 3f) * shake;
        pos.x += Random.Range(-s, s);
        pos.y += Random.Range(-s, s);
        pos.z = 0f;
        transform.position = pos;
    }
}