using UnityEngine;
using UnityEngine.SceneManagement;

public class BackToBeginning : MonoBehaviour
{
    void Start()
    {
        Time.timeScale = 1f;
    }
    public void ChangeScene(string StartScene)
    {
        SceneManager.LoadScene(StartScene);
    }
}
