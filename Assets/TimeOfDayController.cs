using UnityEngine;

public class TimeOfDayController : MonoBehaviour
{
    [Header("Existing background groups (tracks may be inside these)")]
    [SerializeField] private GameObject dayBackground;
    [SerializeField] private GameObject sunsetBackground;
    [SerializeField] private GameObject nightBackground;

    [Header("Additional visual objects: train and station artwork")]
    [SerializeField] private GameObject[] dayVisuals = new GameObject[0];
    [SerializeField] private GameObject[] sunsetVisuals = new GameObject[0];
    [SerializeField] private GameObject[] nightVisuals = new GameObject[0];

    private void Awake()
    {
        SetDay();
    }

    public void SetDay()
    {
        ShowTime(0);
    }

    public void SetSunset()
    {
        ShowTime(1);
    }

    public void SetNight()
    {
        ShowTime(2);
    }

    private void ShowTime(int selectedTime)
    {
        if (dayBackground == null || sunsetBackground == null || nightBackground == null)
        {
            Debug.LogError("Assign all three background groups on TimeOfDayController.", this);
            return;
        }

        dayBackground.SetActive(selectedTime == 0);
        sunsetBackground.SetActive(selectedTime == 1);
        nightBackground.SetActive(selectedTime == 2);

        SetVisualsActive(dayVisuals, selectedTime == 0);
        SetVisualsActive(sunsetVisuals, selectedTime == 1);
        SetVisualsActive(nightVisuals, selectedTime == 2);
    }

    private static void SetVisualsActive(GameObject[] visuals, bool active)
    {
        if (visuals == null)
            return;

        foreach (GameObject visual in visuals)
        {
            if (visual != null)
                visual.SetActive(active);
        }
    }
}
