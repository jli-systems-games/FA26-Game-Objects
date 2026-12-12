using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitMenu : MonoBehaviour
{
    public GameObject panel;

    public static bool IsOpen { get; private set; }
    public static bool SkipOpening { get; private set; }

    void Awake()
    {
        panel.SetActive(false);
    }

    void Update()
    {
        if (!IsOpen && Input.GetKeyDown(KeyCode.Escape))
            Open();
    }

    public void Open()
    {
        IsOpen = true;
        Time.timeScale = 0f;
        AudioListener.pause = true;

        panel.SetActive(true);
    }

    public void No()
    {
        panel.SetActive(false);
        Resume();
    }

    public void Yes()
    {
        bool forever = SceneManager.GetActiveScene().name == "RunForever";

        if (!forever)
            SkipOpening = true;

        No();

        SceneManager.LoadScene(forever ? "MenuNew" : "Menu");
    }

    void Resume()
    {
        if (!IsOpen)
            return;

        IsOpen = false;
        Time.timeScale = 1f;
        AudioListener.pause = false;
    }

    public static bool DialogueClick()
    {
        return !IsOpen && Input.GetMouseButtonDown(0);
    }

    void OnDestroy()
    {
        Resume();
    }
}