using UnityEngine;
using UnityEngine.Events;

public class Interactable : MonoBehaviour
{
    [SerializeField] GameObject questionMark;
    [SerializeField] GameObject checkMark;
    [SerializeField] GameObject promptE;

    public UnityEvent onDiscovered;
    public UnityEvent onInteract;

    public bool IsDiscovered { get; private set; }

    void Start()
    {
        if (questionMark) questionMark.SetActive(true);
        if (checkMark) checkMark.SetActive(false);
        if (promptE) promptE.SetActive(false);
    }

    public void ShowPrompt(bool show)
    {
        if (promptE) promptE.SetActive(show);
    }

    public void Interact()
    {
        if (!IsDiscovered)
        {
            IsDiscovered = true;
            if (questionMark) questionMark.SetActive(false);
            if (checkMark) checkMark.SetActive(true);
            onDiscovered.Invoke();
        }
        onInteract.Invoke();
    }
}