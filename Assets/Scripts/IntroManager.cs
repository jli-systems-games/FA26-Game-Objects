using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;

public class IntroManager : MonoBehaviour
{
    public TMP_Text words;

    public float typingSpeed = 0.04f;

    [TextArea(5, 15)]
    public string introText;

    bool isTyping = false;

    void Start()
    {
        StartCoroutine(TypeSentence());
    }

    IEnumerator TypeSentence()
    {
        isTyping = true;
        words.text = "";

        foreach (char letter in introText)
        {
            words.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }

        isTyping = false;
    }

    public void ChangeScene(string gameScene)
    {
        SceneManager.LoadScene(gameScene);
    }
}
