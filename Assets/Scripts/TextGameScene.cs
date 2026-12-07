using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class TextGameScene : MonoBehaviour
{
    [Serializable]
    private sealed class ExploreEntry
    {
        public Button button;
        [TextArea(2, 6)] public string text;
    }

    private enum Stage
    {
        Exploring, Dialogue, Keyword, Fading, TransitionText, Ending, Restart
    }

    [Header("Exploration")]
    [SerializeField] private GameObject explorePanel;
    [SerializeField] private TMP_Text exploreText;
    [SerializeField] private ExploreEntry[] entries = Array.Empty<ExploreEntry>();
    [SerializeField, Min(1f)] private float charactersPerSecond = 28f;

    [Header("Black overlay and audio")]
    [SerializeField] private AudioSource music;
    [SerializeField] private CanvasGroup blackOverlay;
    [SerializeField] private TMP_Text overlayText;
    [SerializeField] private Button overlayClick;
    [SerializeField, Min(0f)] private float fadeSeconds = 1.5f;

    [Header("Scene 1 and Scene 2")]
    [SerializeField] private string nextScene;
    [SerializeField, TextArea(2, 6)] private string transitionText;

    [Header("Scene 3 only")]
    [SerializeField] private bool finalScene;
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField] private Button dialogueClick;
    [SerializeField, TextArea(2, 6)] private string[] dialogueLines = Array.Empty<string>();

    [SerializeField] private GameObject keywordPanel;
    [SerializeField] private TMP_InputField keywordInput;
    [SerializeField] private Button submitButton;
    [SerializeField] private TMP_Text feedbackText;
    [SerializeField] private string requiredWord;

    [SerializeField, TextArea(2, 6)] private string[] endingLines = Array.Empty<string>();
    [SerializeField] private Button restartButton;
    [SerializeField] private string firstScene = "Scene1";

    private Stage stage;
    private bool[] visited;
    private int visitedCount;
    private int lineIndex;

    private TMP_Text typingTarget;
    private int characterCount;
    private float visibleCharacters;
    private Action onTypingComplete;

    private void Start()
    {
        stage = Stage.Exploring;
        blackOverlay.gameObject.SetActive(false);
        overlayClick.onClick.AddListener(OnOverlayClick);
        exploreText.text = string.Empty;

        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);

        if (restartButton != null)
            restartButton.gameObject.SetActive(false);

        if (finalScene)
        {
            dialogueClick.onClick.AddListener(OnDialogueClick);
            submitButton.onClick.AddListener(SubmitKeyword);
            keywordInput.onSubmit.AddListener(_ => SubmitKeyword());
            restartButton.onClick.AddListener(() => SceneManager.LoadScene(firstScene));
        }

        visited = new bool[entries.Length];
        for (int i = 0; i < entries.Length; i++)
        {
            int index = i;
            entries[i].button.onClick.AddListener(() => Explore(index));
        }

        if (music != null && music.clip != null && !music.isPlaying)
            music.Play();

        if (entries.Length == 0)
            FinishExploration();
    }

    private void Update()
    {
        if (typingTarget == null)
            return;

        visibleCharacters += Time.unscaledDeltaTime * charactersPerSecond;
        if (visibleCharacters >= characterCount)
            FinishTyping();
        else
            typingTarget.maxVisibleCharacters = Mathf.FloorToInt(visibleCharacters);
    }

    private void Explore(int index)
    {
        if (stage != Stage.Exploring || typingTarget != null)
            return;

        if (!visited[index])
        {
            visited[index] = true;
            visitedCount++;
        }

        bool allVisited = visitedCount == entries.Length;
        Type(exploreText, entries[index].text, allVisited ? FinishExploration : null);
    }

    private void FinishExploration()
    {
        if (!finalScene)
        {
            StartCoroutine(FadeToBlack());
            return;
        }

        explorePanel.SetActive(false);
        dialoguePanel.SetActive(true);
        keywordPanel.SetActive(false);
        dialogueClick.gameObject.SetActive(true);
        stage = Stage.Dialogue;
        lineIndex = 0;

        if (dialogueLines.Length == 0)
            ShowKeywordPanel();
        else
            Type(dialogueText, dialogueLines[lineIndex]);
    }

    private void OnDialogueClick()
    {
        if (stage != Stage.Dialogue)
            return;

        if (typingTarget != null)
        {
            FinishTyping();
            return;
        }

        lineIndex++;
        if (lineIndex < dialogueLines.Length)
            Type(dialogueText, dialogueLines[lineIndex]);
        else
            ShowKeywordPanel();
    }

    private void ShowKeywordPanel()
    {
        stage = Stage.Keyword;
        dialogueClick.gameObject.SetActive(false);
        keywordPanel.SetActive(true);
        keywordInput.text = string.Empty;

        if (feedbackText != null)
            feedbackText.text = string.Empty;

        keywordInput.Select();
        keywordInput.ActivateInputField();
    }

    private void SubmitKeyword()
    {
        if (stage != Stage.Keyword)
            return;

        string answer = keywordInput.text.Trim();
        if (answer.Length == 0 ||
            !string.Equals(answer, requiredWord.Trim(), StringComparison.Ordinal))
        {
            if (feedbackText != null)
                feedbackText.text = "词语不匹配，请再试一次。";

            keywordInput.Select();
            keywordInput.ActivateInputField();
            return;
        }

        StartCoroutine(FadeToBlack());
    }

    private IEnumerator FadeToBlack()
    {
        stage = Stage.Fading;
        overlayText.text = string.Empty;
        blackOverlay.alpha = 0f;
        blackOverlay.blocksRaycasts = true;
        blackOverlay.interactable = false;
        blackOverlay.gameObject.SetActive(true);

        float initialVolume = music != null ? music.volume : 0f;
        float elapsed = 0f;

        while (elapsed < fadeSeconds)
        {
            elapsed += Time.unscaledDeltaTime;
            float progress = Mathf.Clamp01(elapsed / fadeSeconds);
            blackOverlay.alpha = progress;

            if (music != null)
                music.volume = initialVolume * (1f - progress);

            yield return null;
        }

        blackOverlay.alpha = 1f;
        if (music != null)
        {
            music.Stop();
            music.volume = initialVolume;
        }

        explorePanel.SetActive(false);
        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);

        blackOverlay.interactable = true;

        if (!finalScene)
    {
    stage = Stage.TransitionText;
    Type(overlayText, transitionText);
    yield break;
    }

        stage = Stage.Ending;
        lineIndex = 0;
        if (endingLines.Length == 0)
            ShowRestart();
        else
            ShowEndingLine();
    }

    private void OnOverlayClick()
    {
        if (stage != Stage.TransitionText && stage != Stage.Ending)
            return;

        if (typingTarget != null)
        {
            FinishTyping();
            return;
        }

        if (stage == Stage.TransitionText)
        {
            stage = Stage.Fading;
            SceneManager.LoadScene(nextScene);
            return;
        }

        lineIndex++;
        ShowEndingLine();
    }

    private void ShowEndingLine()
    {
        Action afterTyping = lineIndex == endingLines.Length - 1 ? ShowRestart : null;
        Type(overlayText, endingLines[lineIndex], afterTyping);
    }

    private void ShowRestart()
    {
        stage = Stage.Restart;
        overlayClick.gameObject.SetActive(false);
        restartButton.gameObject.SetActive(true);
    }

    private void Type(TMP_Text target, string text, Action afterTyping = null)
    {
        typingTarget = target;
        onTypingComplete = afterTyping;
        visibleCharacters = 0f;

        target.text = text ?? string.Empty;
        target.maxVisibleCharacters = 0;
        target.ForceMeshUpdate();
        characterCount = target.textInfo.characterCount;

        if (characterCount == 0)
            FinishTyping();
    }

    private void FinishTyping()
    {
        typingTarget.maxVisibleCharacters = int.MaxValue;
        typingTarget = null;

        Action callback = onTypingComplete;
        onTypingComplete = null;
        callback?.Invoke();
    }
}