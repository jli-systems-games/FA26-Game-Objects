using UnityEngine;
using UnityEngine.SceneManagement;

public class Startpage : MonoBehaviour
{
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            SceneManager.LoadScene("GameScene");
        }
    }
}