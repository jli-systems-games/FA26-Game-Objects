using UnityEngine;

public class OpenCamera : MonoBehaviour
{
    public GameObject mainCamera;
    public GameObject viewCamera;

    public PlayerController playerController;
    public HintUI hintUI;

    public AudioSource viewMusic;

    private bool playerTrigger;
    private bool isViewing;

    void Start()
    {
        if (viewCamera != null)
            viewCamera.SetActive(false);
    }

    void Update()
    {
        if (Time.timeScale == 0f)
            return;

        if (isViewing)
        {
            if (Input.GetKeyDown(KeyCode.Q))
                ViewEnd();
        }
        else if (playerTrigger &&
                 playerController != null &&
                 playerController.enabled &&
                 mainCamera != null &&
                 mainCamera.activeInHierarchy &&
                 viewCamera != null &&
                 Input.GetKeyDown(KeyCode.E))
        {
            ViewStart();
        }
    }

    void ViewStart()
    {
        isViewing = true;

        if (hintUI != null)
            hintUI.BeginInteraction(this);

        CameraSwitch.SwitchCamera(
            mainCamera, viewCamera, playerController, true);

        if (viewMusic != null)
            viewMusic.Play();
    }

    void ViewEnd()
    {
        isViewing = false;

        if (viewMusic != null)
            viewMusic.Stop();

        CameraSwitch.SwitchCamera(
            mainCamera, viewCamera, playerController, false);

        if (hintUI != null)
            hintUI.EndInteraction(this);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerTrigger = true;

            if (hintUI != null)
                hintUI.EnterRange(this);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerTrigger = false;

            if (hintUI != null)
                hintUI.LeaveRange(this);

            if (isViewing)
                ViewEnd();
        }
    }
}