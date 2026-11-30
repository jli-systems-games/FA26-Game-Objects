using UnityEngine;

public class RghtPointZone1 : MonoBehaviour
{
    public GameObject ball,point;
    void OnTriggerEnter(Collider other)
    {
    if (other.CompareTag("Player"))
    {
        
    }
    }

}
