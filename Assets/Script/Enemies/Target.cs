using UnityEngine;

public class Target : MonoBehaviour
{

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("CharacterAttack"))
        {
            Destroy(gameObject);
        }
    }

}
