using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Collider))]
public class FinishZone : MonoBehaviour
{
    public RedLightGreenLight manager;
    public GameObject winPanel;            // UI panel with your "You win!" text, disabled by default
    public string nextSceneName = "NextScene"; // must be added in File > Build Settings
    public float delayBeforeSceneChange = 3f;

    bool finished;

    void Reset() { GetComponent<Collider>().isTrigger = true; }

    void Start()
    {
        if (winPanel != null) winPanel.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        if (finished || !other.CompareTag("Player")) return;
        finished = true;

        manager.StopGame();
        if (winPanel != null) winPanel.SetActive(true);
        StartCoroutine(LoadNext());
    }

    IEnumerator LoadNext()
    {
        yield return new WaitForSeconds(delayBeforeSceneChange);
        SceneManager.LoadScene(nextSceneName);
    }
}