using UnityEngine;

public class Portal : MonoBehaviour
{
    public int targetLevel = 1;  // 这扇门通往第几关

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            MapHolderLogic.level = targetLevel;
        }
    }
}