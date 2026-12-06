using UnityEngine;

public class MazeGoal : MonoBehaviour
{
    public GameObject mazeCanvas;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            mazeCanvas.SetActive(false);
        }
    }
}