
using UnityEngine;
using TMPro;

public class LOSETRIGGER : MonoBehaviour
{
    public int count = 0;

    public GameObject losePopup;
    public TMP_Text countText;

    void Start()
    {
        losePopup.SetActive(false);

    }

    public void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Trigger Entered");

        count++;


        if (count == 1)
        {
            losePopup.SetActive(true);
            Time.timeScale = 0f;
        }
    }
}
