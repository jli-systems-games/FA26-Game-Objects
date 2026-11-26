using UnityEngine;

public class BossLauncher : MonoBehaviour
{
    public GameObject warning;
    public GameObject laserBeam;

    public float cdTime = 3f;
    public float prepareTime = 2f;
    public float fireTime = 0.4f; 

    private float timer;
    private int fireNumber;    // 0 not fire

    void OnEnable()
    {
        StartRound();
    }

    void StartRound()
    {
        timer = 0f;
        fireNumber = Random.Range(0, 2); // 0 not fire

        warning.SetActive(false);
        laserBeam.SetActive(false);
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= cdTime + prepareTime + fireTime)
        {
            StartRound();
            return;
        }

        if (fireNumber == 0) return;
        if (timer < cdTime) return;

        if (timer < cdTime + prepareTime)
        {
            warning.SetActive(true);
        }
        else
        {
            warning.SetActive(false);
            laserBeam.SetActive(true);
        }
    }
}