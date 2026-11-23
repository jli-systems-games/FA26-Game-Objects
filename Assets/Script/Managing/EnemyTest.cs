using UnityEngine;
using UnityEngine.InputSystem;

public class EnemyTest : MonoBehaviour
{
    public GameObject[] enemies = new GameObject[5];

    void Update()
    {
        if (Keyboard.current.digit1Key.wasPressedThisFrame)
            SetEnemiesActive(true);

        if (Keyboard.current.digit2Key.wasPressedThisFrame)
            SetEnemiesActive(false);
    }

    void SetEnemiesActive(bool active)
    {
        foreach (GameObject enemy in enemies)
        {
                enemy.SetActive(active);
        }
    }
}