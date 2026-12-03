using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerWeaponSelect : MonoBehaviour
{
    public GameObject cover;
    public GameObject selectCanvas;
    public GameObject cowboyPack;
    public GameObject roninPack;
    public GameObject guardPack;

    void OnEnable()
    {
        cowboyPack.SetActive(false);
        roninPack.SetActive(false);
        guardPack.SetActive(false);

        cover.SetActive(true);
        selectCanvas.SetActive(false);

        Time.timeScale = 0f;
    }

    void Update()
    {
        if (!cover.activeSelf) return;

        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
            ShowCharacterSelect();
    }

    public void ShowCharacterSelect()
    {
        cover.SetActive(false);
        selectCanvas.SetActive(true);
    }

    public void ChooseCowboy()
    {
        cowboyPack.SetActive(true);
        selectCanvas.SetActive(false);
        Time.timeScale = 1f;
    }

    public void ChooseRonin()
    {
        roninPack.SetActive(true);
        selectCanvas.SetActive(false);
        Time.timeScale = 1f;
    }

    public void ChooseGuard()
    {
        guardPack.SetActive(true);
        selectCanvas.SetActive(false);
        Time.timeScale = 1f;
    }
}