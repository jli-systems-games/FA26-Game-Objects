using UnityEngine;

public class FoodSoundManager : MonoBehaviour
{
    public AudioSource audioSource;

    public AudioClip goodFoodSound;
    public AudioClip badFoodSound;

    public void PlayGoodFoodSound()
    {
        audioSource.PlayOneShot(goodFoodSound);
    }

    public void PlayBadFoodSound()
    {
        audioSource.PlayOneShot(badFoodSound);
    }
}