using UnityEngine;

public class PlayerWeaponSelect : MonoBehaviour
{
    public GameObject selectCanvas;
    public GameObject cowboyPack;
    public GameObject roninPack;
    public GameObject guardPack;

    void OnEnable()
    {
        cowboyPack.SetActive(false);
        roninPack.SetActive(false);
        guardPack.SetActive(false);


        selectCanvas.SetActive(true);

        Time.timeScale = 0f;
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