using UnityEngine;
using TMPro;

public class StartDialogue : MonoBehaviour
{
    public GameObject dialoguePanel;
    public TMP_Text dialogueText;
    public MonoBehaviour playerMovement;

    [TextArea(2, 4)]
    public string[] lines;

    private int currentLine;

    private void Start()
    {
        if (dialoguePanel == null)
        {
            Debug.LogError("StartDialogue has no Dialogue Panel assigned.", this);
            return;
        }

        // Keep the dialogue visible above the maze even if the Canvas was
        // accidentally scaled down or another screen-space Canvas is present.
        Canvas dialogueCanvas = dialoguePanel.GetComponentInParent<Canvas>(true);
        if (dialogueCanvas != null)
        {
            dialogueCanvas.gameObject.SetActive(true);
            dialogueCanvas.enabled = true;
            dialogueCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            dialogueCanvas.overrideSorting = true;
            dialogueCanvas.sortingOrder = 100;
            dialogueCanvas.transform.localScale = Vector3.one;
        }

        // Show the actual dialogue panel, not the whole Canvas.
        dialoguePanel.SetActive(true);
        dialoguePanel.transform.localScale = Vector3.one;

        Time.timeScale = 0f;
        if (playerMovement != null)
            playerMovement.enabled = false;

        if (dialogueText == null || lines == null || lines.Length == 0)
        {
            Debug.LogError("StartDialogue needs a TMP text reference and at least one line.", this);
            EndDialogue();
            return;
        }

        currentLine = 0;
        dialogueText.text = lines[currentLine];
    }

    public void NextLine()
    {
        currentLine++;

        if (currentLine < lines.Length)
        {
            dialogueText.text = lines[currentLine];
        }
        else
        {
            EndDialogue();
        }
    }

    private void EndDialogue()
    {
        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);

        if (playerMovement != null)
            playerMovement.enabled = true;

        Time.timeScale = 1f;
    }
}
