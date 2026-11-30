using System.Collections;
using TMPro;
using UnityEngine;

public class TypewriterText : MonoBehaviour
{
    [SerializeField] private TMP_Text storyText;
    [SerializeField] private float charactersPerSecond = 35f;

    private Coroutine typingCoroutine;

    private void Start()
    {
        storyText.text = "";
    }

    public void ShowText(string message)
    {
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }

        typingCoroutine = StartCoroutine(TypeText(message));
    }

    private IEnumerator TypeText(string message)
    {
        storyText.text = "";

        foreach (char letter in message)
        {
            storyText.text += letter;
            yield return new WaitForSeconds(1f / charactersPerSecond);
        }

        typingCoroutine = null;
    }
}