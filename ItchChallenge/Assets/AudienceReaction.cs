using UnityEngine;
using UnityEngine.UI;

public class AudienceReaction : MonoBehaviour
{
    public Sprite neutral;
    public Sprite cheering;
    public Sprite booing;

    public float jumpHeight = 15f;
    public float jumpSpeed = 8f;

    private Image audienceImage;
    private RectTransform rect;
    private Vector2 originalPosition;
    private int mood = 0;
    private float offset;

    void Awake()
    {
        audienceImage = GetComponent<Image>();
        rect = GetComponent<RectTransform>();
        originalPosition = rect.anchoredPosition;
        offset = Random.Range(0f, 6f);
    }

    void Update()
    {
        if (mood == 1)
        {
            float jump = Mathf.Abs(
                Mathf.Sin(Time.time * jumpSpeed + offset)
            ) * jumpHeight;

            rect.anchoredPosition =
                originalPosition + Vector2.up * jump;
        }
        else
        {
            rect.anchoredPosition = originalPosition;
        }
    }

    public void SetMood(int newMood)
    {
        mood = newMood;

        if (mood == 0)
            audienceImage.sprite = neutral;
        else if (mood == 1)
            audienceImage.sprite = cheering;
        else if (mood == 2)
            audienceImage.sprite = booing;
    }
}