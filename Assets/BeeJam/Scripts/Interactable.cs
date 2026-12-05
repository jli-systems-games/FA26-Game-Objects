using UnityEngine;
using UnityEngine.Events;

public class Interactable : MonoBehaviour
{
    [SerializeField] GameObject questionMark;
    [SerializeField] GameObject checkMark;
    [SerializeField] GameObject promptE;
    
    // fiest time press E & every time press E
    public UnityEvent onDiscovered;
    public UnityEvent onInteract;

    bool isDiscovered = false;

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

    public void Interact()
    {
        if (isDiscovered == false)
        {
            isDiscovered = true;
            if (questionMark != null) questionMark.SetActive(false);
            if (checkMark != null) checkMark.SetActive(true);
            onDiscovered.Invoke();
        }
        onInteract.Invoke();
    }
}