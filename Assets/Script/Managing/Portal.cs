using UnityEngine;
using TMPro;

public class Portal : MonoBehaviour
{
    public int targetLevel = 1;
    public GameObject[] enemies;
    public TMP_Text hintText;

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        foreach (GameObject enemy in enemies) // check if all enemies are killed
        {
            if (enemy == null) continue;  

            if (enemy.activeInHierarchy)
            {
                hintText.text = "Defeat all enemies to continue.";
                return;
            }
        }

        hintText.text = "";
        MapHolderLogic.level = targetLevel;
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        hintText.text = "";
    }
}