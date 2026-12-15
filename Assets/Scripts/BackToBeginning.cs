using UnityEngine;
using UnityEngine.SceneManagement;

public class BackToBeginning : MonoBehaviour
{
    public void ChangeScene(string StartScene)
    {
        SceneManager.LoadScene(StartScene);
    }
}
