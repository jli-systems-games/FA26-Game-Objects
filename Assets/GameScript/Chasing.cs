using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Chaseing : MonoBehaviour
{
    public GameObject progress;
    public GameObject progressEnd;
    public Animator headAnimator;
    public AnimationClip progressClip;
    public Animator medoLiAnimator;

    public xyzEnemy[] obstacles;
    public Transform spawn;
    public Transform end;

    public float minSpeed = 5f;
    public float maxSpeed = 8f;
    public float minInterval = 2f;
    public float maxInterval = 3.5f;

    public bool Finished { get; private set; }

    private float elapsed;
    private float spawnTimer;
    private int catchLayer;

    void Start()
    {
        progress.SetActive(true);
        progressEnd.SetActive(false);

        catchLayer = medoLiAnimator.GetLayerIndex("Catch");
        medoLiAnimator.SetLayerWeight(catchLayer, 0f);

        headAnimator.SetFloat("ProgressTime", 0f);
        spawnTimer = minInterval;
    }

    void Update()
    {
        if (Finished)
            return;

        elapsed = Mathf.Min(elapsed + Time.deltaTime, progressClip.length);
        headAnimator.SetFloat("ProgressTime", elapsed / progressClip.length);

        if (elapsed >= progressClip.length)
        {
            StartCoroutine(FinishChase());
            return;
        }

        spawnTimer -= Time.deltaTime;

        if (spawnTimer <= 0f)
        {
            SpawnObstacle();
            spawnTimer = Random.Range(minInterval, maxInterval);
        }
    }

    void SpawnObstacle()
    {
        xyzEnemy prefab = obstacles[Random.Range(0, obstacles.Length)];
        float y = Random.value < 0.5f ? -2f : 2f;
        Vector3 position = new Vector3(spawn.position.x, y, prefab.transform.position.z);

        xyzEnemy obstacle = Instantiate(prefab, position, prefab.transform.rotation);
        obstacle.Setup(this, Random.Range(minSpeed, maxSpeed), end.position.x);
    }

    public void HitObstacle()
    {
        if (Finished)
            return;

        elapsed = Mathf.Max(0f, elapsed - 5f);
        headAnimator.SetFloat("ProgressTime", elapsed / progressClip.length);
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