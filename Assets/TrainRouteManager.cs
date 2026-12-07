using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TrainRouteManager : MonoBehaviour
{
    [Header("Shared gameplay references")]
    [SerializeField] private TrainController train;
    [SerializeField] private Transform trainCenter;
    [SerializeField] private Transform[] stationStops = new Transform[4];

    [Header("Stopping rules")]
    [SerializeField, Min(0.01f)] private float stopTolerance = 0.5f;
    [SerializeField, Min(0f)] private float stoppedSpeed = 0.03f;
    [SerializeField, Min(0.1f)] private float boardingSeconds = 2f;

    [Header("Canvas text")]
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private TMP_Text speedText;
    [SerializeField] private TMP_Text statusText;

    private int nextStation;
    private float boardingElapsed;
    private float elapsedTime;
    private bool timerStarted;
    private bool finished;

    private void Start()
    {
        foreach (TMP_Text label in new[] { timerText, speedText, statusText })
        {
            if (label != null)
                label.raycastTarget = false;
        }

        if (train == null || trainCenter == null || stationStops == null || stationStops.Length == 0)
        {
            ShowSetupError("Assign Train, Train Center, and the Station Stops on RouteManager.");
            return;
        }

        foreach (Transform stop in stationStops)
        {
            if (stop == null)
            {
                ShowSetupError("Assign every entry in the RouteManager Station Stops list.");
                return;
            }
        }

        UpdateHud($"Station 1/{stationStops.Length}");
    }

    private void Update()
    {
        if (finished)
            return;

        float speed = Mathf.Abs(train.CurrentSpeed);
        if (!timerStarted && speed > 0.001f)
            timerStarted = true;

        if (!timerStarted)
            return;

        elapsedTime += Time.deltaTime;
        float distance = stationStops[nextStation].position.x - trainCenter.position.x;
        bool aligned = Mathf.Abs(distance) <= stopTolerance;
        bool stopped = speed <= stoppedSpeed;

        if (aligned && stopped)
            boardingElapsed += Time.deltaTime;
        else
            boardingElapsed = 0f;

        if (boardingElapsed >= boardingSeconds)
        {
            HideBoardedPassengers(stationStops[nextStation]);
            Debug.Log($"Station {nextStation + 1} completed.", this);
            nextStation++;
            boardingElapsed = 0f;

            if (nextStation == stationStops.Length)
            {
                finished = true;
                train.enabled = false;
                UpdateHud("Route complete!");
                Debug.Log($"Route complete in {elapsedTime:0.00} seconds.", this);
                return;
            }

            UpdateHud($"Station {nextStation + 1}/{stationStops.Length}");
            return;
        }

        string stationLabel = $"Station {nextStation + 1}/{stationStops.Length}";
        if (aligned && stopped)
        {
            UpdateHud($"{stationLabel} · Boarding");
        }
        else if (aligned)
        {
            UpdateHud($"{stationLabel} · Brake");
        }
        else if (distance < -stopTolerance)
        {
            UpdateHud($"{stationLabel} · Reverse");
        }
        else
        {
            UpdateHud(stationLabel);
        }
    }

    private static void HideBoardedPassengers(Transform stop)
    {

        foreach (SpriteRenderer passenger in stop.GetComponentsInChildren<SpriteRenderer>(true))
            passenger.enabled = false;
    }

    private void UpdateHud(string message)
    {
        if (timerText != null)
            timerText.text = $"Time: {elapsedTime:0.00} s";

        if (speedText != null)
            speedText.text = $"Speed: {(finished ? 0f : Mathf.Abs(train.CurrentSpeed)):0.0}";

        if (statusText != null)
            statusText.text = message;
    }

    private void ShowSetupError(string message)
    {
        Debug.LogError(message, this);
        if (statusText != null)
            statusText.text = message;
        enabled = false;
    }

    public void RestartRoute()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void OnDrawGizmosSelected()
    {
        if (stationStops == null)
            return;

        foreach (Transform stop in stationStops)
        {
            if (stop == null)
                continue;

            Gizmos.color = Color.yellow;
            Vector3 center = stop.position + Vector3.up * 0.5f;
            Gizmos.DrawWireCube(center, new Vector3(stopTolerance * 2f, 1f, 0f));
            Gizmos.DrawLine(stop.position, stop.position + Vector3.up);
        }
    }
}
