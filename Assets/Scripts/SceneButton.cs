using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneButton : MonoBehaviour
{
    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip clickSound;

    [Header("Scene")]
    public string nextSceneName;
    public float delay = 0.35f; // Adjust this to match your sound's length

    public void OnButtonClick()
    {
        StartCoroutine(PlaySoundAndLoad());
    }

    private IEnumerator PlaySoundAndLoad()
    {
        // Play the sound if an AudioSource and AudioClip are assigned
        if (audioSource != null && clickSound != null)
        {
            audioSource.PlayOneShot(clickSound);
        }

        // Wait so the player actually hears the sound before the scene unloads
        yield return new WaitForSeconds(delay);

        // Load the next scene
        SceneManager.LoadScene(nextSceneName);
    }
}
