
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(PlayerMove), typeof(Rigidbody2D))]
public class Story : MonoBehaviour
{
    [Header("Opening")]
    public GameObject openingCamera;
    public GameObject playerCamera;
    public Animator nicoAnimator;
    public string entranceLayer = "MoveIn";

    [TextArea]
    public string[] lines =
    {
        "Here am I! The magic forest!",
        "I bet MedoLi live in groups! So I'm wearing a plushie!",
        "Let's look around!"
    };

    [Header("Dialogue")]
    public GameObject dialogueBox;
    public TMP_Text dialogueText;
    public GameObject nicoco;
    public GameObject zs;
    public GameObject yq;
    public GameObject wx;
    public float letterDelay = 0.05f;

    [Header("Turt")]
    public Animator turt;
    public TMP_Text turtText;

    [Header("Search")]
    public GameObject blackLayer;
    public float fadeDuration = 0.3f;
    public Collider2D playerBody;
    public Collider2D firstClue;
    public Collider2D secondClue;
    public GameObject hint1;
    public GameObject hint2;
    public AudioSource clueSound;

    [Header("Chase")]
    public GameObject fmCamera;
    public Animator medoLi;
    public Collider2D chasing;
    public GameObject blockWay;

    private enum Phase
    {
        Busy,
        Talk,
        NpcDialogue,
        Waiting,
        FirstSpace,
        FirstClue,
        SecondSpace,
        SecondClue,
        Follow
    }

    private Phase phase = Phase.Busy;

    private readonly List<NpcTalk> nearby = new List<NpcTalk>();
    private readonly HashSet<string> heard = new HashSet<string>();

    private PlayerMove movement;
    private Rigidbody2D body;
    private Image blackImage;
    private GameObject firstHint;
    private GameObject secondHint;
    private SpriteRenderer[] firstHintSprite;
    private SpriteRenderer[] secondHintSprite;

    private const float maxAlpha = 200f / 255f;

    private string currentPrompt;
    private Coroutine promptExit;

    void Awake()
    {
        movement = GetComponent<PlayerMove>();
        body = GetComponent<Rigidbody2D>();
        blackImage = blackLayer.GetComponent<Image>();

        SetMovement(false);

        openingCamera.SetActive(true);
        playerCamera.SetActive(false);
        fmCamera.SetActive(false);

        HideDialogue();

        turt.gameObject.SetActive(false);

        firstHint = GetClueObject(firstClue);
        secondHint = GetClueObject(secondClue);

        firstHintSprite = firstHint.GetComponentsInChildren<SpriteRenderer>(true);
        secondHintSprite = secondHint.GetComponentsInChildren<SpriteRenderer>(true);

        RefreshClues();

        hint1.SetActive(false);
        hint2.SetActive(false);

        medoLi.gameObject.SetActive(false);
        blockWay.SetActive(false);

        Color color = blackImage.color;
        color.a = 0f;
        blackImage.color = color;

        blackLayer.SetActive(false);
    }

    IEnumerator Start()
    {
        int layer = nicoAnimator.GetLayerIndex(entranceLayer);

        nicoAnimator.SetLayerWeight(layer, 1f);
        nicoAnimator.Play("Base Layer.Moving", 0, 0f);
        nicoAnimator.Update(0f);

        yield return WaitForAnimation(nicoAnimator, layer);

        Vector3 arrival = transform.position;
        nicoAnimator.speed = 0f;

        foreach (string line in lines)
            yield return Say("NICO", line);

        nicoAnimator.speed = 1f;
        nicoAnimator.SetLayerWeight(layer, 0f);

        openingCamera.SetActive(false);
        playerCamera.SetActive(true);

        movement.BeginWalking(arrival);

        SetPhase(Phase.Talk);
    }

    void Update()
    {
        if (ExitMenu.IsOpen)
            return;

        switch (phase)
        {
            case Phase.Talk:

                if (nearby.Count > 0 && Input.GetKeyDown(KeyCode.E))
                    StartCoroutine(TalkToNpc(nearby[nearby.Count - 1]));

                break;

            case Phase.FirstSpace:
            case Phase.FirstClue:
            case Phase.SecondSpace:
            case Phase.SecondClue:

                bool first = phase == Phase.FirstSpace || phase == Phase.FirstClue;

                if (Input.GetKey(KeyCode.Space))
                {
                    if (phase == Phase.FirstSpace)
                        SetPhase(Phase.FirstClue);
                    else if (phase == Phase.SecondSpace)
                        SetPhase(Phase.SecondClue);
                }

                if (Overlaps(first ? firstClue : secondClue))
                    StartCoroutine(InspectClue(first));

                break;

            case Phase.Follow:

                if (Overlaps(chasing))
                    StartCoroutine(FinishExplore());

                break;
        }

        UpdateSearch();
    }

    void UpdateSearch()
    {
        RefreshClues();

        bool searching = Input.GetKey(KeyCode.Space)
            && (phase == Phase.FirstClue || phase == Phase.SecondClue);

        float targetAlpha = searching ? maxAlpha : 0f;
        float fadeSpeed = maxAlpha / Mathf.Max(fadeDuration, 0.01f);

        Color color = blackImage.color;

        color.a = Mathf.MoveTowards(
            color.a,
            targetAlpha,
            fadeSpeed * Time.unscaledDeltaTime
        );

        blackImage.color = color;

        blackLayer.SetActive(searching || color.a > 0f);
    }

    public void EnterRange(NpcTalk npc)
    {
        if (!nearby.Contains(npc))
            nearby.Add(npc);

        RefreshPrompt();
    }

    public void LeaveRange(NpcTalk npc)
    {
        nearby.Remove(npc);
        RefreshPrompt();
    }

    IEnumerator TalkToNpc(NpcTalk npc)
    {
        SetPhase(Phase.NpcDialogue);

        string speaker = npc.speakerName;

        yield return Say(speaker, npc.line);

        heard.Add(speaker);

        if (heard.Count < 3)
        {
            SetPhase(Phase.Talk);
            yield break;
        }

        SetPhase(Phase.Waiting);

        yield return new WaitForSeconds(2f);
        while (ExitMenu.IsOpen)
            yield return null;

        SetPhase(Phase.Busy);

        yield return Say(
            "NICO",
            "I think they're hiding something. But I need proof!"
        );

        SetPhase(Phase.FirstSpace);
    }

    IEnumerator InspectClue(bool first)
    {
        SetPhase(Phase.Busy);

        GameObject picture = first ? hint1 : hint2;

        if (clueSound != null)
            clueSound.Play();

        picture.SetActive(true);

        yield return WaitForClick();

        picture.SetActive(false);

        if (first)
        {
            SetPhase(Phase.SecondSpace);
            yield break;
        }

        playerCamera.SetActive(false);
        fmCamera.SetActive(true);

        medoLi.gameObject.SetActive(true);
        medoLi.Update(0f);

        yield return WaitForAnimation(medoLi, 0);

        yield return Say("NICO", "Oh! It's MedoLi!");

        fmCamera.SetActive(false);
        playerCamera.SetActive(true);

        SetPhase(Phase.Follow);
    }

    IEnumerator FinishExplore()
    {
        SetPhase(Phase.Busy);

        foreach (GameObject npc in GameObject.FindGameObjectsWithTag("Npc"))
            npc.SetActive(false);

        blockWay.SetActive(true);

        yield return Say("", "It's ours!");

        SceneManager.LoadScene("RunRun");
    }

    IEnumerator Say(string speaker, string line)
    {
        speaker = speaker.Trim().ToUpperInvariant();

        dialogueBox.SetActive(true);
        dialogueText.gameObject.SetActive(true);

        nicoco.SetActive(speaker == "NICO");
        zs.SetActive(speaker == "ZZS");
        yq.SetActive(speaker == "XYQ");
        wx.SetActive(speaker == "YWX");

        dialogueText.text = line;
        dialogueText.maxVisibleCharacters = 0;
        dialogueText.ForceMeshUpdate();

        int count = dialogueText.textInfo.characterCount;
        float elapsed = 0f;

        while (dialogueText.maxVisibleCharacters < count)
        {
            yield return null;

            if (ExitMenu.IsOpen)
                continue;

            if (ExitMenu.DialogueClick() || letterDelay <= 0f)
            {
                dialogueText.maxVisibleCharacters = count;
                break;
            }

            elapsed += Time.unscaledDeltaTime;

            dialogueText.maxVisibleCharacters =
                Mathf.Min(count, Mathf.FloorToInt(elapsed / letterDelay));
        }

        yield return WaitForClick();

        HideDialogue();
    }

    void HideDialogue()
    {
        dialogueBox.SetActive(false);
        dialogueText.gameObject.SetActive(false);

        nicoco.SetActive(false);
        zs.SetActive(false);
        yq.SetActive(false);
        wx.SetActive(false);
    }

    void SetPhase(Phase next)
    {
        phase = next;

        SetMovement(
            next != Phase.Busy && next != Phase.NpcDialogue
        );

        RefreshPrompt();
        RefreshClues();
    }

    void SetMovement(bool canMove)
    {
        movement.enabled = canMove;

        if (!canMove)
            body.linearVelocity = Vector2.zero;
    }

    void RefreshClues()
    {
        bool first = phase == Phase.FirstSpace || phase == Phase.FirstClue;
        bool second = phase == Phase.SecondSpace || phase == Phase.SecondClue;
        bool holding = Input.GetKey(KeyCode.Space);

        SetClue(firstHint, firstHintSprite, first, first && holding);
        SetClue(secondHint, secondHintSprite, second, second && holding);
    }

    GameObject GetClueObject(Collider2D clue)
    {
        if (clue.name == "Trigger" && clue.transform.parent != null)
            return clue.transform.parent.gameObject;

        return clue.gameObject;
    }

    void SetClue(GameObject item, SpriteRenderer[] sprites, bool available, bool visible)
    {
        foreach (SpriteRenderer sprite in sprites)
        {
            if (sprite.enabled != visible)
                sprite.enabled = visible;
        }

        if (item.activeSelf != available)
            item.SetActive(available);
    }

    bool Overlaps(Collider2D area)
    {
        return area.isActiveAndEnabled
            && playerBody.Distance(area).isOverlapped;
    }

    void RefreshPrompt()
    {
        string message = null;

        if ((phase == Phase.Talk || phase == Phase.NpcDialogue)
            && nearby.Count > 0)
            message = "Press E to interact";

        else if (phase == Phase.FirstSpace || phase == Phase.SecondSpace)
            message = "Hold Space to search for clues.";

        if (message == currentPrompt)
            return;

        currentPrompt = message;

        if (promptExit != null)
        {
            StopCoroutine(promptExit);
            promptExit = null;
        }

        if (message == null)
        {
            if (turt.gameObject.activeSelf)
                promptExit = StartCoroutine(HidePrompt());

            return;
        }

        turt.gameObject.SetActive(true);
        turtText.text = message;
        turt.Play("Base Layer.TurIn", 0, 0f);
    }

    IEnumerator HidePrompt()
    {
        turt.Play("Base Layer.TurOut", 0, 0f);
        turt.Update(0f);

        yield return WaitForAnimation(turt, 0);

        turt.gameObject.SetActive(false);
        promptExit = null;
    }

    IEnumerator WaitForAnimation(Animator animator, int layer)
    {
        yield return null;

        while (ExitMenu.IsOpen || animator.GetCurrentAnimatorStateInfo(layer).normalizedTime < 1f)
            yield return null;
    }

    IEnumerator WaitForClick()
    {
        do
        {
            yield return null;
        }
        while (!ExitMenu.DialogueClick());
    }
}
