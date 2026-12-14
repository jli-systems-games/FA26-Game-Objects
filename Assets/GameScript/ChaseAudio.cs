using UnityEngine;
using UnityEngine.SceneManagement;

public class ChaseAudio : MonoBehaviour
{
    [Header("Sounds")]
    public AudioSource upSound;
    public AudioSource downSound;

    [Header("Musics")]
    public AudioSource bgm;
    public AudioClip easyMusic;
    public AudioClip mediumMusic;
    public AudioClip hardMusic;

    private Chaseing chase;

    void Start()
    {
        chase = GetComponent<Chaseing>();

        if (SceneManager.GetActiveScene().name != "RunForever" ||
            bgm == null)
            return;

        switch (ForeverMenu.Difficulty)
        {
            case 0:
                bgm.clip = easyMusic;
                break;

            case 1:
                bgm.clip = mediumMusic;
                break;

            case 2:
                bgm.clip = hardMusic;
                break;
        }

        bgm.loop = true;
        bgm.Play();
    }

    void Update()
    {
        if (chase.GameplayBlocked)
            return;

        if (Input.GetKeyDown(KeyCode.UpArrow) && upSound != null)
            upSound.Play();

        if (Input.GetKeyDown(KeyCode.DownArrow) && downSound != null)
            downSound.Play();
    }
}