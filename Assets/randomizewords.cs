using System.Collections;
using TMPro;
using UnityEngine;

public class randomizewords : MonoBehaviour
{
    public TMP_Text words;
    public float typingSpeed = 0.04f;
    public string[] AltTitles = new string[6];
    public string newTitle;

    private bool isTyping = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            WordsChange();
        }
    }

    public void WordsChange()
    {
        if (isTyping == false)
        {
            newTitle = AltTitles[Random.Range(0, AltTitles.Length)];
            StartCoroutine(TypeSentence());
        }
    }

    IEnumerator TypeSentence()
    {
        isTyping = true;
        words.text = "";

        foreach (char letter in newTitle)
        {
            words.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }

        isTyping = false;
    }
}