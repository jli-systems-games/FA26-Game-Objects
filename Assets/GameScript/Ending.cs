using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class Ending : MonoBehaviour
{
    public GameObject en1;
    public GameObject en2;
    public TMP_Text endText;

    public float letterDelay = 0.05f;

    IEnumerator Start()
    {
        en1.SetActive(true);
        en2.SetActive(false);

        yield return Say("Aaaaaaaaaaaaaaaa---");

        en1.SetActive(false);
        en2.SetActive(true);

        yield return Say(
            "Little puppy, I've been watching you."
        );

        yield return Say(
            "You have great potential. Become my personal detective!"
        );

        yield return Say(
            "Of course, you have no choice, because I have this creature."
        );

        en2.SetActive(false);

        yield return Say(
            "To taste the soup, Nico still has a long way to go!"
        );

        yield return Say("To be continued...");

        SceneManager.LoadScene("MenuNew");
    }

    IEnumerator Say(string line)
    {
        endText.text = line;
        endText.maxVisibleCharacters = 0;
        endText.ForceMeshUpdate();

        for (int i = 1; i <= endText.textInfo.characterCount; i++)
        {
            endText.maxVisibleCharacters = i;
            yield return new WaitForSeconds(letterDelay);
        }

        yield return null;

        yield return new WaitUntil(() => Input.GetMouseButtonDown(0));
    }
}