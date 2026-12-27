using System.Collections;
using UnityEngine;

public class ExitGame : MonoBehaviour
{
    [Header("Audio & Timing")]
    public AudioSource clickSound;
    
    // Set this in the Inspector (in seconds)
    public float extraDelay = 0.25f; 

    public void QuitGame()
    {
        StartCoroutine(PlaySoundAndQuit());
    }

    private IEnumerator PlaySoundAndQuit()
    {
        float waitTime = extraDelay;

        if (clickSound != null && clickSound.clip != null)
        {
            clickSound.Play();
            // Ensures the game waits at least as long as the audio clip
            waitTime = Mathf.Max(clickSound.clip.length, extraDelay);
        }

        // WaitForSecondsRealtime ensures the delay works even if the game is paused (Time.timeScale = 0)
        if (waitTime > 0f)
        {
            yield return new WaitForSecondsRealtime(waitTime);
        }

        Application.Quit();

        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}

