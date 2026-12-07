using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MazeWinManager : MonoBehaviour
{
    public GameObject winPanel;
    public int requiredKeyChests = 3;

    private readonly HashSet<GameObject> collectedChests =
        new HashSet<GameObject>();

    private bool hasWon;

    private void Start()
    {
        Time.timeScale = 1f;
        winPanel.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasWon || !other.CompareTag("key"))
            return;

        // 同一只宝箱只会加入一次；禁用碰撞器，避免再次触发
        if (!collectedChests.Add(other.gameObject))
            return;

        other.enabled = false;

        if (collectedChests.Count >= requiredKeyChests)
        {
            hasWon = true;
            winPanel.SetActive(true);
            Time.timeScale = 0f;
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}