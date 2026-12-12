
using UnityEngine;
using TMPro;

public class WINTRIGGER : MonoBehaviour
{
    public int count = 0;

    public GameObject winPopup;
    public TMP_Text countText;

    void Start()
    {
        winPopup.SetActive(false);

        countText.text = "Count: " + count;
    }

    public void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Trigger Entered");

        count++;

        // Update the UI number
        countText.text = " " + count;

        if (count >= 5)
        {
            winPopup.SetActive(true);
            Time.timeScale = 0f;
        }
    }
}
