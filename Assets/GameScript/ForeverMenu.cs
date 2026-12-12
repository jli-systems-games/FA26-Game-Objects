using UnityEngine;
using UnityEngine.SceneManagement;

public class ForeverMenu : MonoBehaviour
{
    public GameObject panel;

    public static int Difficulty { get; private set; } = 1;

    void Start()
    {
        panel.SetActive(false);
    }

    public void ShowDifficulties()
    {
        panel.SetActive(true);
    }

    public void CloseDifficulties()
    {
        panel.SetActive(false);
    }

    public void Easy()
    {
        Play(0);
    }

    public void Medium()
    {
        Play(1);
    }

    public void Hard()
    {
        Play(2);
    }

    void Play(int difficulty)
    {
        Difficulty = difficulty;
        SceneManager.LoadScene("RunForever");
    }
}