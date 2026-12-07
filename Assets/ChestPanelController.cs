#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif
using UnityEngine;
using UnityEngine.SceneManagement;

public class ChestPanelController : MonoBehaviour
{
    public GameObject chestPanel;

    private bool panelOpen;
    private bool canCloseWithEsc;

    private void Start()
    {
        chestPanel.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (panelOpen || !other.CompareTag("Player"))
            return;

        // 只有 Tag 为 key 的宝箱可以用 Esc 关闭
        canCloseWithEsc = CompareTag("key");

        chestPanel.SetActive(true);
        Time.timeScale = 0f;
        panelOpen = true;
    }

    private void Update()
    {
        if (!panelOpen || !canCloseWithEsc)
            return;

        bool escPressed = false;

#if ENABLE_INPUT_SYSTEM
        escPressed |= Keyboard.current != null &&
                      Keyboard.current.escapeKey.wasPressedThisFrame;
#endif

#if ENABLE_LEGACY_INPUT_MANAGER
        escPressed |= Input.GetKeyDown(KeyCode.Escape);
#endif

        if (escPressed)
            ClosePanel();
    }

    public void ClosePanel()
    {
        chestPanel.SetActive(false);
        Time.timeScale = 1f;
        panelOpen = false;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}