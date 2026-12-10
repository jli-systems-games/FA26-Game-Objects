using System.Collections;
using TMPro;
using UnityEngine;

public class OpeningIntro : MonoBehaviour
{
    public Animator cameraAnimator;

    [Min(0.01f)]
    public float letterDelay = 0.04f;

    [Min(0f)]
    public float linePause = 1.5f;

    [TextArea(2, 4)]
    public string[] lines =
    {
        "Legend tells of an ancient recipe for the most delicious soup in the world.",
        "Its most important ingredient is a creature called MendoLi.",
        "These creatures are said to live in an enchanted forest...",
        "And so Nico, a beastfolk gourmet, sets off to taste this legendary soup!"
    };

    private TMP_Text introText;

    void Awake()
    {
        introText = GetComponent<TMP_Text>();
        introText.maxVisibleCharacters = 0;
        introText.text = string.Join("\n\n", lines);
    }

    IEnumerator Start()
    {
        introText.ForceMeshUpdate();

        WaitForSeconds letterWait = new WaitForSeconds(letterDelay);
        WaitForSeconds lineWait = new WaitForSeconds(linePause);

        int count = introText.textInfo.characterCount;

        for (int i = 0; i < count; i++)
        {
            introText.maxVisibleCharacters = i + 1;

            char character = introText.textInfo.characterInfo[i].character;

            if (character == '\n')
            {
                if (i > 0 && introText.textInfo.characterInfo[i - 1].character != '\n')
                    yield return lineWait;
            }
            else
            {
                yield return letterWait;
            }
        }

        yield return lineWait;
        cameraAnimator.Play("Base Layer.Opening", 0, 0f);
    }
}