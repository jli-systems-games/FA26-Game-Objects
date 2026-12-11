using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

public class ScrollFeed : MonoBehaviour
{
    [Header("Input")]
    public float pixelsPerScrollUnit = 1f;
    public bool invertScroll = false;
    public bool logScroll = true;

    [Header("Feed")]
    public RectTransform[] cards;
    public Sprite[] cardSprites;
    public float cardSpacing = 370f;
    public float firstCardY = 170f;
    public float topLimit = 540f;

    [Header("Time")]
    public TMP_Text clockText;
    public int startHour = 23;
    public int startMinute = 12;
    public float minutesPerCard = 4f;

    [Header("Room")]
    public Image darkness;
    public Image phoneGlow;
    public float maxDarkness = 0.8f;
    public float cardsUntilFullDark = 40f;

    [Header("Ending")]
    public GameObject notification;
    public GameObject phoneBlack;
    public GameObject endPanel;
    public TMP_Text endLine;
    public float minCardsBeforeEnd = 8f;
    public float idleBeforeNotification = 3f;
    public float idleToEnd = 3f;
    public float endPanelDelay = 2f;

    float scrolled = 0f;
    float idleTimer = 0f;
    bool ended = false;

    void Start()
    {
        for (int i = 0; i < cards.Length; i++)
        {
            cards[i].anchoredPosition = new Vector2(0f, firstCardY - i * cardSpacing);
        }

        if (notification != null) notification.SetActive(false);
        if (phoneBlack != null) phoneBlack.SetActive(false);
        if (endPanel != null) endPanel.SetActive(false);

        UpdateClockAndRoom();
    }

    void Update()
    {
        if (ended) return;
        if (Mouse.current == null) return;

        float raw = Mouse.current.scroll.ReadValue().y;
        if (logScroll && raw != 0f) Debug.Log("scroll: " + raw);

        float delta = raw * pixelsPerScrollUnit;
        if (invertScroll) delta = -delta;

        if (delta > 0f)
        {
            MoveFeed(delta);
            scrolled += delta;
            idleTimer = 0f;
            if (notification != null) notification.SetActive(false);
            UpdateClockAndRoom();
        }
        else
        {
            idleTimer += Time.deltaTime;
        }

        if (CardsScrolled() < minCardsBeforeEnd) return;

        if (idleTimer >= idleBeforeNotification && notification != null && !notification.activeSelf)
        {
            notification.SetActive(true);
        }

        if (idleTimer >= idleBeforeNotification + idleToEnd)
        {
            End();
        }
    }

    void MoveFeed(float delta)
    {
        float loopHeight = cards.Length * cardSpacing;

        for (int i = 0; i < cards.Length; i++)
        {
            Vector2 pos = cards[i].anchoredPosition;
            pos.y += delta;

            if (pos.y > topLimit)
            {
                pos.y -= loopHeight;
                if (cardSprites != null && cardSprites.Length > 0)
                {
                    Image img = cards[i].GetComponent<Image>();
                    img.sprite = cardSprites[Random.Range(0, cardSprites.Length)];
                }
            }

            cards[i].anchoredPosition = pos;
        }
    }

    float CardsScrolled()
    {
        return scrolled / cardSpacing;
    }

    string TimeText()
    {
        int totalMinutes = startHour * 60 + startMinute + Mathf.FloorToInt(CardsScrolled() * minutesPerCard);
        int hour = (totalMinutes / 60) % 24;
        int minute = totalMinutes % 60;
        return hour.ToString("00") + ":" + minute.ToString("00");
    }

    void UpdateClockAndRoom()
    {
        if (clockText != null) clockText.text = TimeText();

        float t = Mathf.Clamp01(CardsScrolled() / cardsUntilFullDark);

        if (darkness != null)
        {
            Color c = darkness.color;
            c.a = t * maxDarkness;
            darkness.color = c;
        }

        if (phoneGlow != null)
        {
            Color g = phoneGlow.color;
            g.a = t;
            phoneGlow.color = g;
        }
    }

    void End()
    {
        ended = true;
        if (notification != null) notification.SetActive(false);
        if (phoneBlack != null) phoneBlack.SetActive(true);
        if (phoneGlow != null) phoneGlow.color = new Color(phoneGlow.color.r, phoneGlow.color.g, phoneGlow.color.b, 0f);
        if (endLine != null) endLine.text = "It was " + TimeText() + ". I cannot remember a single post.";
        Invoke(nameof(ShowEndPanel), endPanelDelay);
    }

    void ShowEndPanel()
    {
        if (endPanel != null) endPanel.SetActive(true);
    }
}