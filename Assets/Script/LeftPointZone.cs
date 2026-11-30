using UnityEngine;

public class LeftPointZone : MonoBehaviour
{
    public GameObject ball,point;
    void OnTriggerEnter(Collider other)
    {
    if (other.CompareTag("Player"))
    {

    }
    }

}
