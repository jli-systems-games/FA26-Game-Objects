using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AreaText : MonoBehaviour
{
    public TMP_Text text;
    public Image guidePicture;

    [TextArea(3, 10)]
    public string message;
    public Sprite picture;

    public GameObject blackBackground;

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        text.text = message;
        guidePicture.sprite = picture;
        guidePicture.gameObject.SetActive(picture != null);
        blackBackground.SetActive(true);
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        guidePicture.sprite = null;
        guidePicture.gameObject.SetActive(false);
        text.text = "";
        blackBackground.SetActive(false);
    }
}