using UnityEngine;
using UnityEngine.Events;

public class Interactable : MonoBehaviour
{
    [SerializeField] GameObject questionMark;
    [SerializeField] GameObject checkMark;
    [SerializeField] GameObject promptE;
    [SerializeField] bool focusOnlyOnce = false;   // 勾：长按只会生效一次
    // press E first time: discover
    public UnityEvent onDiscovered;
    // press E for a long time: focus
    public UnityEvent onFocus;

    bool isDiscovered = false;
    bool hasFocused = false;

    void Start()
    {
        if (questionMark != null) questionMark.SetActive(true);
        if (checkMark != null) checkMark.SetActive(false);
        if (promptE != null) promptE.SetActive(false);
    }

    public void ShowPrompt(bool show)
    {
        if (promptE != null) promptE.SetActive(show);
    }

    public void SetPromptScale(float s)
    {
        if (promptE != null) promptE.transform.localScale = new Vector3(s, s, 1f);
    }

    public void Interact()
    {
        if (isDiscovered == false)
        {
            isDiscovered = true;
            if (questionMark != null) questionMark.SetActive(false);
            if (checkMark != null) checkMark.SetActive(true);
            onDiscovered.Invoke();
        }
    }

    public void Focus()
    {
        if (focusOnlyOnce && hasFocused) return;
        hasFocused = true;
        onFocus.Invoke();
    }
}