using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Chaseing : MonoBehaviour
{
    [Header("Progress")]
    public GameObject progress;
    public GameObject progressEnd;
    public Animator headAnimator;
    public AnimationClip progressClip;
    public Animator medoLiAnimator;

    [Header("Obstacles")]
    public xyzEnemy[] obstacles;
    public Transform spawn;
    public Transform end;

    public float minSpeed = 5f;
    public float maxSpeed = 8f;
    public float minInterval = 2f;
    public float maxInterval = 3.5f;

    public bool Finished { get; private set; }

    private bool forever;
    private float elapsed;
    private float spawnTimer;
    private int catchLayer = -1;

    void Start()
    {
        forever = SceneManager.GetActiveScene().name == "RunRunNew";

        if (forever)
        {
            if (progress != null)
                progress.SetActive(false);

            if (progressEnd != null)
                progressEnd.SetActive(false);

            switch (ForeverMenu.Difficulty)
            {
                case 0:
                    EasyChasing();
                    break;

                case 1:
                    MediumChasing();
                    break;

                case 2:
                    HardChasing();
                    break;
            }
        }
        else
        {
            progress.SetActive(true);
            progressEnd.SetActive(false);
            headAnimator.SetFloat("ProgressTime", 0f);
        }

        if (medoLiAnimator != null)
        {
            catchLayer = medoLiAnimator.GetLayerIndex("Catch");

            if (catchLayer >= 0)
                medoLiAnimator.SetLayerWeight(catchLayer, 0f);
        }

        spawnTimer = minInterval;
    }

    void Update()
    {
        if (Finished)
            return;

        if (!forever)
            StoryChasing();

        if (Finished)
            return;

        spawnTimer -= Time.deltaTime;

        if (spawnTimer <= 0f)
        {
            SpawnObstacle();
            spawnTimer = Random.Range(minInterval, maxInterval);
        }
    }

    void StoryChasing()
    {
        elapsed = Mathf.Min(elapsed + Time.deltaTime, progressClip.length);

        headAnimator.SetFloat(
            "ProgressTime",
            elapsed / progressClip.length
        );

        if (elapsed >= progressClip.length)
            StartCoroutine(FinishChase());
    }

    void EasyChasing()
    {
        minSpeed = 4f;
        maxSpeed = 6f;

        minInterval = 3f;
        maxInterval = 4.5f;
    }

    void MediumChasing()
    {
        minSpeed = 5f;
        maxSpeed = 8f;

        minInterval = 2f;
        maxInterval = 3.5f;
    }

    void HardChasing()
    {
        minSpeed = 8f;
        maxSpeed = 11f;

        minInterval = 1.5f;
        maxInterval = 2.5f;
    }

    void SpawnObstacle()
    {
        xyzEnemy prefab = obstacles[Random.Range(0, obstacles.Length)];

        float y = Random.value < 0.5f ? -2f : 2f;

        Vector3 position = new Vector3(
            spawn.position.x,
            y,
            prefab.transform.position.z
        );

        xyzEnemy obstacle = Instantiate(
            prefab,
            position,
            prefab.transform.rotation
        );

        obstacle.Setup(
            this,
            Random.Range(minSpeed, maxSpeed),
            end.position.x
        );
    }

    public void HitObstacle()
    {
        if (Finished || forever)
            return;

        elapsed = Mathf.Max(0f, elapsed - 5f);

        headAnimator.SetFloat(
            "ProgressTime",
            elapsed / progressClip.length
        );
    }

    IEnumerator FinishChase()
    {
        Finished = true;

        progress.SetActive(false);
        progressEnd.SetActive(true);

        Animator endAnimator = progressEnd.GetComponentInChildren<Animator>();

        medoLiAnimator.SetLayerWeight(catchLayer, 1f);
        medoLiAnimator.Play("Catch.Catch", catchLayer, 0f);

        yield return null;

        yield return new WaitUntil(() =>
            endAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f &&
            medoLiAnimator.GetCurrentAnimatorStateInfo(catchLayer).normalizedTime >= 1f
        );

        SceneManager.LoadScene("End");
    }
}