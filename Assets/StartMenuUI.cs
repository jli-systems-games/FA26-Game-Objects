using UnityEngine;
using UnityEngine.SceneManagement;

public class StartMenuUI : MonoBehaviour
{
    public GameObject startCanvas;
    public GameObject menuPanel;
    public GameObject gameplayCanvas;
    public Gamecontroller gameController;

    private bool gameStarted;
    private bool controllerWasEnabled;

    private void Awake()
    {
        // 开始界面期间暂停游戏，并阻止骰子控制器响应输入
        Time.timeScale = 0f;

        if (gameController != null)
            gameController.enabled = false;

        if (menuPanel != null)
            menuPanel.SetActive(false);

        // Hide gameplay HUD until the player starts the game.
        if (gameplayCanvas != null)
            gameplayCanvas.SetActive(false);
    }

    // 开始界面和游戏内的两个 Menu 按钮都绑定这个方法
    public void OpenMenu()
    {
        if (menuPanel == null) return;

        controllerWasEnabled = gameController != null && gameController.enabled;

        if (gameController != null)
            gameController.enabled = false;

        Time.timeScale = 0f;
        menuPanel.SetActive(true);
    }

    // Start 按钮绑定这个方法
    public void StartGame()
    {
        gameStarted = true;

        if (menuPanel != null)
            menuPanel.SetActive(false);

        if (startCanvas != null)
            startCanvas.SetActive(false);

        if (gameplayCanvas != null)
            gameplayCanvas.SetActive(true);

        Time.timeScale = 1f;

        if (gameController != null)
            gameController.enabled = true;
    }

    // MenuPanel 里的 Back 按钮绑定这个方法
    public void Back()
    {
        if (menuPanel != null)
            menuPanel.SetActive(false);

        if (gameStarted)
        {
            Time.timeScale = 1f;

            if (gameController != null && controllerWasEnabled)
                gameController.enabled = true;
        }
        else
        {
            // 从开始界面的 Menu 返回时，仍停留在开始界面
            Time.timeScale = 0f;
        }
    }

    // MenuPanel 里的 Restart 按钮绑定这个方法
    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
