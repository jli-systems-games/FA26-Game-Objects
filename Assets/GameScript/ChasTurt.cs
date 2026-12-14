using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ChasTurt : MonoBehaviour
{
    public Canvas chasTurt;
    public Canvas chasTurtM;
    public Canvas chasTurtH;

    [Header("Turtorial")]
    [TextArea(2, 4)]
    public string Tur1 = "Press the Up Arrow to jump, Hold the Down Arrow to duck";

    [TextArea(2, 4)]
    public string Tur2 = "Don't let enemies collide with the green hitbox!";

    [TextArea(2, 4)]
    public string Tur3 = "Keep running until the progress bar reaches the end!";

    [Header("Forever")]
    [TextArea(2, 4)]
    public string mediumGuide = "Press 1 as soon as an enemy aligns with the frame to eliminate it!";

    [TextArea(2, 4)]
    public string hardGuide = "Press 1 repeatedly to shoot and eliminate enemies! Jumping or ducking changes your shooting height!";

    public bool IsOpen => activeCanvas != null;

    private Canvas activeCanvas;
    private Transform page1;
    private Transform page2;
    private TMP_Text guide;
    private string[] lines;
    private int pageIndex;
    private int openedFrame;

    void Awake()
    {
        Hide(chasTurt);
        Hide(chasTurtM);
        Hide(chasTurtH);

        Canvas selected = chasTurt;
        lines = new[] { Tur1, Tur2, Tur3 };
        bool hard = false;

        if (SceneManager.GetActiveScene().name == "RunForever")
        {
            switch (ForeverMenu.Difficulty)
            {
                case 1:
                    selected = chasTurtM;
                    lines = new[] { mediumGuide };
                    break;

                case 2:
                    selected = chasTurtH;
                    lines = new[] { hardGuide };
                    hard = true;
                    break;

                default:
                    return;
            }
        }

        if (selected == null)
            return;

        activeCanvas = selected;
        Transform root = selected.transform;

        page1 = root.Find("Page1");
        page2 = root.Find("Page2");

        if (hard && page1 == null)
        {
            page1 = page2;
            page2 = null;
        }

        Transform guideObject = root.Find("Guide");

        if (guideObject != null)
            guide = guideObject.GetComponentInChildren<TMP_Text>(true);

        SetVisible(root.Find("Panel"), true);
        SetVisible(guideObject, true);

        Transform skip = root.Find("Skip");

        if (skip != null)
        {
            skip.gameObject.SetActive(true);

            Button button = skip.GetComponent<Button>();

            if (button != null)
                button.onClick.AddListener(Skip);
        }

        openedFrame = Time.frameCount;

        ShowPage();
        activeCanvas.gameObject.SetActive(true);
    }

    void Update()
    {
        if (!IsOpen || Time.frameCount == openedFrame ||
            !ExitMenu.DialogueClick() || PointerOverButton())
            return;

        pageIndex++;

        if (pageIndex < lines.Length)
            ShowPage();
        else
            Skip();
    }

    void ShowPage()
    {
        SetVisible(page1, pageIndex == 0);
        SetVisible(page2, pageIndex == 1);

        if (guide != null)
            guide.text = lines[pageIndex];
    }

    public void Skip()
    {
        if (!IsOpen || ExitMenu.IsOpen)
            return;

        Hide(activeCanvas);
        activeCanvas = null;
    }

    bool PointerOverButton()
    {
        if (EventSystem.current == null)
            return false;

        PointerEventData pointer = new PointerEventData(EventSystem.current)
        {
            position = Input.mousePosition
        };

        List<RaycastResult> hits = new List<RaycastResult>();
        EventSystem.current.RaycastAll(pointer, hits);

        return hits.Count > 0 &&
            hits[0].gameObject.GetComponentInParent<Button>() != null;
    }

    void SetVisible(Transform obj, bool visible)
    {
        if (obj != null)
            obj.gameObject.SetActive(visible);
    }

    void Hide(Canvas canvas)
    {
        if (canvas != null)
            canvas.gameObject.SetActive(false);
    }
}