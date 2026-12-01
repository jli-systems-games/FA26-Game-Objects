using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public GameObject startButton;
    public TMP_Text timerText;

    public ShadowFollow shadowFollow;

    public characterScript playerScript;

    public Transform player;
    public Transform shadow;

    Vector3 playerStartPosition;
    Vector3 shadowStartPosition;

    bool gameEnded = false;

    void Start()
    {
        // Save starting positions
        playerStartPosition = player.position;
        shadowStartPosition = shadow.position;

        // Start paused
        Time.timeScale = 0f;

        startButton.SetActive(true);

        timerText.color = Color.white;

        playerScript.gameStarted = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void StartGame()
    {
        // Unpause
        Time.timeScale = 1f;

        gameEnded = false;

        // Hide button
        startButton.SetActive(false);

        // Reset timer color
        timerText.color = Color.white;

        // Reset positions
        player.position = playerStartPosition;
        shadow.position = shadowStartPosition;

        // Reset shadow timer and speed
        shadowFollow.ResetGame();

        // Allow player movement
        playerScript.gameStarted = true;

        // Lock mouse for camera
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void EndGame()
    {
        if (gameEnded)
        {
            return;
        }

        gameEnded = true;

        // Pause game
        Time.timeScale = 0f;

        // Change timer to blue
        timerText.color = Color.blue;

        // Show Start button
        startButton.SetActive(true);

        // Unlock mouse
        playerScript.gameStarted = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}