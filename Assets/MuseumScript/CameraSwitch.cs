using UnityEngine;

public static class CameraSwitch
{
    public static void SwitchCamera(
        GameObject mainCamera,
        GameObject dialogueCamera,
        PlayerController player,
        bool talking,
        bool restorePlayer = true)
    {
        if (talking)
        {
            player.enabled = false;
            mainCamera.SetActive(false);
            dialogueCamera.SetActive(true);
        }
        else
        {
            dialogueCamera.SetActive(false);
            mainCamera.SetActive(true);

            if (restorePlayer)
                player.enabled = true;
        }
    }
}