using UnityEngine;
using TMPro;

public class Turt : MonoBehaviour
{
    public GameObject Blur;
    public GameObject[] pages;
    public TMP_Text hints;

    private PlayerMove player;
    private EnemyMove[] enemies;
    private EnemyVision[] visions;

    private int currentPage = 0;

    private string[] words =
    {
        "Your goal is to push the pear to the exit.",
        "Stay out of the enemy's sight!",
        "Press Space anywhere to distract the enemy.",
        "If the enemy notices that the pear has been moved, they will try to push it back to its original position."
    };

    void Awake()
    {
        player = FindFirstObjectByType<PlayerMove>();
        enemies = FindObjectsByType<EnemyMove>(FindObjectsSortMode.None);
        visions = FindObjectsByType<EnemyVision>(FindObjectsSortMode.None);

        SetGameplay(false);
        Blur.SetActive(true);
        hints.gameObject.SetActive(true);

        ShowPage();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            currentPage++;

            if (currentPage < pages.Length)
                ShowPage();

            else if (currentPage == pages.Length)
                ShowEnding();

            else
                EndTutorial();
        }
    }

    void ShowPage()
    {
        for (int i = 0; i < pages.Length; i++)
            pages[i].SetActive(i == currentPage);

        hints.text = words[currentPage];
    }

    void ShowEnding()
    {
        foreach (GameObject page in pages)
            page.SetActive(false);

        hints.text = "Good luck!";
    }

    void SetGameplay(bool active)
    {
        if (player != null)
            player.enabled = active;

        foreach (EnemyMove enemy in enemies)
            enemy.enabled = active;

        foreach (EnemyVision vision in visions)
            vision.enabled = active;
    }

    void EndTutorial()
    {
        SetGameplay(true);
        gameObject.SetActive(false);
    }
}