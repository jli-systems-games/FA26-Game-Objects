using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class OpenScene : MonoBehaviour
{
    public Animator MedoAnim;
    public TMP_Text MedoText;
    public float typingSpeed = 0.05f;
    public float txtTime = 1f;

    public Button StartButton;
    public GameObject BlackScreen;

    public AudioSource soundSource;
    public AudioClip appearSound;
    public AudioClip bounceSound;
    public AudioClip switchSound;

    public float waitTime = 10f;

    private bool clicked;

    void Start()
    {
        MedoText.gameObject.SetActive(false);
        StartButton.gameObject.SetActive(false);
        StartButton.interactable = true;
        BlackScreen.SetActive(false);

        StartButton.onClick.AddListener(LetsGo);

        StartCoroutine(Opening());
    }

    IEnumerator Opening()
    {
        if (appearSound != null)
            soundSource.PlayOneShot(appearSound);

        yield return PlayAnimation("open1");
        yield return new WaitForSeconds(txtTime);

        yield return PlayAnimation("open2");

        if (bounceSound != null)
            soundSource.PlayOneShot(bounceSound);

        yield return new WaitForSeconds(txtTime);

        yield return DialogueFlow.TypeText(MedoText, "A new visitor!", typingSpeed);

        yield return new WaitForSeconds(txtTime);

        yield return DialogueFlow.TypeText(MedoText, "Welcome! Welcome!", typingSpeed);

        yield return new WaitForSeconds(txtTime);

        yield return PlayAnimation("open3");

        MedoAnim.Play("open4", 0, 0f);

        yield return DialogueFlow.TypeText(MedoText, "I want to show you my artworks!", typingSpeed);

        yield return new WaitForSeconds(txtTime);

        MedoText.gameObject.SetActive(false);
        StartButton.gameObject.SetActive(true);

        float startTime = Time.time;

        while (!clicked && Time.time - startTime < waitTime)
        {
            yield return null;
        }

        if (!clicked)
        {
            yield return DialogueFlow.TypeText(
                MedoText, "No worries! I'm still here, waiting!", typingSpeed);

            yield return new WaitUntil(() => clicked);
        }

        StartButton.interactable = false;

        BlackScreen.SetActive(true);

        if (switchSound != null)
        {
            soundSource.PlayOneShot(switchSound);
            yield return new WaitForSeconds(switchSound.length);
        }
        else
        {
            yield return new WaitForSeconds(txtTime);
        }

        SceneManager.LoadScene("OCMuseum");
    }

    IEnumerator PlayAnimation(string animationName)
    {
        return AnimPlayer.PlayAnimation(
            MedoAnim, animationName);
    }

    public void LetsGo()
    {
        if (clicked)
            return;

        clicked = true;
        StartButton.interactable = false;
    }
}