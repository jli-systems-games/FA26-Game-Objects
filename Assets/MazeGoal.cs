using UnityEngine;

public class MazeGoal : MonoBehaviour
{
    public Gamecontroller gameController;
    private bool completed;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (completed || !other.CompareTag("Player")) return;

        completed = true;
        if (gameController != null)
            gameController.MazeSucceeded();
        else
            Debug.LogError("Assign Gamecontroller to MazeGoal in the Inspector.");
    }
}
