using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class DialogueTrigger : MonoBehaviour
{
    public GameObject dialogueBox;
    public TMP_Text dialogueText;
    public string words;

    public PlayerController playerController;
    public TodoList todoList;
    public HintUI hintUI;

    public float typingSpeed = 0.05f;

    public Button selection1;
    public Button selection2;

    public string question1;
    public string answer1;

    public string question2;
    public string answer2;

    private bool playerTrigger;
    private bool isTalking;
    private bool isChoosing;
    private int choice;

    private bool cursorChanged;
    private CursorLockMode previousCursorLock;
    private bool previousCursorVisible;

    void Start()
    {
        dialogueBox.SetActive(false);
        ShowChoices(false);
    }

    void Update()
    {
        if (isTalking)
        {
            if (Input.GetKeyDown(KeyCode.Q))
            {
                ConEnd();
                return;
            }

            if (isChoosing)
            {
                if (Input.GetKeyDown(KeyCode.Alpha1))
                    Select1();

                if (Input.GetKeyDown(KeyCode.Alpha2))
                    Select2();
            }
        }
        else if (playerTrigger &&
                 playerController.enabled &&
                 Input.GetKeyDown(KeyCode.E))
        {
            StartCoroutine(Talk());
        }
    }

    IEnumerator Talk()
    {
        isTalking = true;

        if (hintUI != null)
            hintUI.BeginInteraction(this);

        dialogueBox.SetActive(true);

        yield return DialogueFlow.TypeText(
            dialogueText, words, typingSpeed);

        if (todoList != null)
            todoList.MarkTalked(this);

        if (string.IsNullOrWhiteSpace(question1) &&
            string.IsNullOrWhiteSpace(question2))
        {
            yield return DialogueFlow.WaitNext();
            ConEnd();
            yield break;
        }

        if (selection1 != null)
            selection1.onClick.AddListener(Select1);

        if (selection2 != null)
            selection2.onClick.AddListener(Select2);

        previousCursorLock = Cursor.lockState;
        previousCursorVisible = Cursor.visible;
        cursorChanged = true;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        while (isTalking)
        {
            choice = 0;
            isChoosing = true;

            ShowChoices(true);

            yield return new WaitUntil(() => choice != 0);

            ShowChoices(false);
            isChoosing = false;

            string answer = choice == 1 ? answer1 : answer2;

            DialogueFlow.Clear(dialogueText);

            yield return DialogueFlow.TypeText(
                dialogueText, answer, typingSpeed);
        }
    }

    void ShowChoices(bool show)
    {
        SetChoice(selection1, question1, show);
        SetChoice(selection2, question2, show);
    }

    void SetChoice(Button button, string question, bool show)
    {
        if (button == null)
            return;

        bool active = show && !string.IsNullOrWhiteSpace(question);

        button.gameObject.SetActive(active);

        if (active)
        {
            TMP_Text text = button.GetComponentInChildren<TMP_Text>(true);

            if (text != null)
                text.text = question;
        }
    }

    void Select1()
    {
        if (isChoosing && !string.IsNullOrWhiteSpace(question1))
        {
            choice = 1;
            isChoosing = false;
        }
    }

    void Select2()
    {
        if (isChoosing && !string.IsNullOrWhiteSpace(question2))
        {
            choice = 2;
            isChoosing = false;
        }
    }

    void ConEnd()
    {
        StopAllCoroutines();

        ShowChoices(false);

        if (selection1 != null)
            selection1.onClick.RemoveListener(Select1);

        if (selection2 != null)
            selection2.onClick.RemoveListener(Select2);

        DialogueFlow.Clear(dialogueText);
        dialogueBox.SetActive(false);

        isTalking = false;
        isChoosing = false;
        choice = 0;

        if (cursorChanged)
        {
            Cursor.lockState = previousCursorLock;
            Cursor.visible = previousCursorVisible;
            cursorChanged = false;
        }

        if (hintUI != null)
            hintUI.EndInteraction(this);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerTrigger = true;

            if (hintUI != null)
                hintUI.EnterRange(this);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerTrigger = false;

            if (hintUI != null)
                hintUI.LeaveRange(this);

            if (isTalking)
                ConEnd();
        }
    }
}