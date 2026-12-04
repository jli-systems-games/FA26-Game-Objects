using UnityEngine;
using UnityEngine.InputSystem;

public class StartScreen : MonoBehaviour
{
    [SerializeField] CanvasGroup panel;
    [SerializeField] float fadeTime = 1f;

    bool started;

    void Start()
    {
        panel.alpha = 1f;
        Time.timeScale = 0f;
    }

    void Update()
    {
        if (started)
        {
            panel.alpha -= Time.unscaledDeltaTime / fadeTime;
            if (panel.alpha <= 0f) panel.gameObject.SetActive(false);
            return;
        }

        var mouse = Mouse.current;
        var kb = Keyboard.current;
        bool pressed = (mouse != null && mouse.leftButton.wasPressedThisFrame)
                    || (kb != null && kb.anyKey.wasPressedThisFrame);

        if (pressed)
        {
            started = true;
            Time.timeScale = 1f;
        }
    }
}