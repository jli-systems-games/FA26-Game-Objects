using UnityEngine;
using UnityEngine.SceneManagement;

public class leave : MonoBehaviour
{
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.L))
        {
            SceneManager.LoadScene("EndScene");
        }
    }
}
