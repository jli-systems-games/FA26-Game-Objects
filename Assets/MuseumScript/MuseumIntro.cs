using UnityEngine;
using TMPro;
using System.Collections;

public class MuseumIntro : MonoBehaviour
{
    public GameObject MedoJ;
    public GameObject M3;
    public Animator MedoAnim;
    public TMP_Text MeIntro;
    public PlayerController playerController;

    public GameObject NotAMap;
    public GameObject MeNoMap;

    public GameObject musicHint;
    public GameObject mapHint;
    public Animator mapAnim;
    public GameObject todoHint;
    public GameObject todoPanel;

    public float typingSpeed = 0.05f;

    private bool waitingForMap;
    private bool mapOpened;
    private bool todoReady;
    private static bool introCompleted;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetIntro()
    {
        introCompleted = false;
    }

    void Start()
    {
        M3.SetActive(false);
        playerController.enabled = false;
        MeIntro.gameObject.SetActive(false);
        NotAMap.SetActive(false);
        MeNoMap.SetActive(false);
        musicHint.SetActive(false);
        mapHint.SetActive(false);
        todoHint.SetActive(false);

        if (todoPanel != null)
            todoPanel.SetActive(false);

        if (introCompleted)
            FinishIntro();
        else
            StartCoroutine(Intro());
    }

    void Update()
    {
        if (Time.timeScale == 0f || !Input.GetKeyDown(KeyCode.T))
            return;

        if (waitingForMap)
        {
            mapOpened = true;
        }
        else if (todoReady &&
                 todoPanel != null &&
                 playerController.enabled)
        {
            todoPanel.SetActive(!todoPanel.activeSelf);
        }
    }

    IEnumerator Intro()
    {
        yield return Say("We're here! This is my OC Museum!");

        yield return Say("This place brings together some of my artworks from the past few years!");

        musicHint.SetActive(true);
        yield return Say("Press M to switch the music!");

        yield return DialogueFlow.TypeText(MeIntro, "Press T to open the map!", typingSpeed);

        mapHint.SetActive(true);
        waitingForMap = true;

        yield return new WaitUntil(() => mapOpened);

        waitingForMap = false;
        MeIntro.gameObject.SetActive(false);

        NotAMap.SetActive(true);

        yield return new WaitForSeconds(1f);
        MeNoMap.SetActive(true);

        yield return Say("Wait, this is a tiny museum. We don't actually need a map.");

        NotAMap.SetActive(false);
        MeNoMap.SetActive(false);

        if (mapAnim != null)
            yield return PlayAnimation(mapAnim, "MapOut");

        mapHint.SetActive(false);
        todoHint.SetActive(true);
        playerController.enabled = true;
        todoReady = true;

        yield return Say("Press T to open your to-do list!");

        yield return Say("You can move with WASD now!");
        yield return Say("Press Space to jump!");

        yield return PlayAnimation(MedoAnim, "MeIntro");

        yield return Say("When you get close to that big screen, press E to play a video!");

        yield return Say("That's all! Try interacting with different things!");

        yield return Say("You might discover a few little Easter eggs!");
        yield return Say("And you can go back to the menu anytime by pressing Escape!");

        yield return Say("Have fun!");

        introCompleted = true;
        FinishIntro();
    }

    void FinishIntro()
    {
        waitingForMap = false;
        todoReady = true;

        MeIntro.gameObject.SetActive(false);
        NotAMap.SetActive(false);
        MeNoMap.SetActive(false);
        mapHint.SetActive(false);

        musicHint.SetActive(true);
        todoHint.SetActive(true);

        MedoJ.SetActive(false);
        M3.SetActive(true);

        playerController.enabled = true;
    }

    IEnumerator Say(string words)
    {
        return DialogueFlow.Speak(MeIntro, words, typingSpeed);
    }

    IEnumerator PlayAnimation(Animator animator, string animationName)
    {
        return AnimPlayer.PlayAnimation(animator, animationName, true);
    }
}