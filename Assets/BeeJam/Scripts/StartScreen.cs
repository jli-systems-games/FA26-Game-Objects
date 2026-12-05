using UnityEngine;
using UnityEngine.InputSystem;

public class StartScreen : MonoBehaviour
{
    [SerializeField] GameObject[] pages;

    int index = 0;

    void Start()
    {
        // pause the game and show the first page
        Time.timeScale = 0f;
        ShowPage(0);
    }

    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            index = index + 1;
            if (index >= pages.Length)
            {
                Time.timeScale = 1f;
                gameObject.SetActive(false);
                // click the last page to start the game
            }
            else
            {
                ShowPage(index);
            }
        }
    }

    void ShowPage(int i)
    {
        for (int p = 0; p < pages.Length; p++)
        {
            pages[p].SetActive(p == i);
        }
    }
}