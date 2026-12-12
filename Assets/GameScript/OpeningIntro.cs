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
        "These creatures are said to live in the magical forest...",
        "And so Nico, a beastfolk girl, sets off to taste this legendary soup!"
    };

    IEnumerator Start()
    {
        TMP_Text introText = GetComponent<TMP_Text>();
        introText.maxVisibleCharacters = 0;

        if (ExitMenu.SkipOpening)
        {
            cameraAnimator.Play("Base Layer.Opening", 0, 1f);
            cameraAnimator.Update(0f);
            yield break;
        }

        introText.text = string.Join("\n\n", lines);
        introText.ForceMeshUpdate();

        WaitForSeconds letterWait = new WaitForSeconds(letterDelay);
        WaitForSeconds lineWait = new WaitForSeconds(linePause);

        for (int i = 0; i < introText.textInfo.characterCount; i++)
        {
            introText.maxVisibleCharacters = i + 1;

            if (introText.textInfo.characterInfo[i].character != '\n')
                yield return letterWait;
            else if (i > 0 && introText.textInfo.characterInfo[i - 1].character != '\n')
                yield return lineWait;
        }

        yield return lineWait;

        cameraAnimator.Play("Base Layer.Opening", 0, 0f);
    }
}
