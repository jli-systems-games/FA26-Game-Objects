using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Chaseing : MonoBehaviour
{
    [Header("Story")]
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
    public float maxSpeed = 10f;
    public float minInterval = 2f;
    public float maxInterval = 3.5f;

    [Header("HP")]
    public Transform hp;
    public float hpSpacing = 1.5f;

    [Header("Hints")]
    public GameObject bulletHint;
    public GameObject frameHint;

    [Header("Medium")]
    public SpriteRenderer framePrefab;
    public float minTimingX = 1f;
    public float maxTimingX = 5f;
    public float timingWindow = 0.45f;
    public float fadeDuration = 0.5f;

    [Header("Hard")]
    public Collider2D playerBody;
    public ChaseBullet bulletPrefab;
    public float enemyScale = 0.5f;
    public float hardRange = 3.5f;
    public float shootInterval = 0.2f;

    public bool Finished { get; private set; }
    private bool forever;
    private int difficulty;
    private int catchLayer = -1;

    private float elapsed;
    private float spawnTimer;
    private float shootTimer;

    private readonly List<GameObject> hearts = new List<GameObject>();

    private class Target
    {
        public xyzEnemy enemy;
        public SpriteRenderer sprite;
        public SpriteRenderer frame;
    }

    private readonly List<Target> targets = new List<Target>();

    void Start()
    {
        forever = SceneManager.GetActiveScene().name == "RunForever";

        if (forever)
        {
            if (progress != null)
                progress.SetActive(false);

            if (progressEnd != null)
                progressEnd.SetActive(false);

            if (framePrefab != null && framePrefab.gameObject.scene.IsValid())
                framePrefab.gameObject.SetActive(false);

            if (bulletPrefab != null && bulletPrefab.gameObject.scene.IsValid())
                bulletPrefab.gameObject.SetActive(false);

            difficulty = ForeverMenu.Difficulty;

            if (bulletHint != null)
                bulletHint.SetActive(difficulty == 2);

            if (frameHint != null)
                frameHint.SetActive(difficulty == 1);

            switch (difficulty)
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
        if (Finished || ExitMenu.IsOpen)
            return;

        if (!forever)
            StoryChasing();
        else if (difficulty == 1)
            CheckTargets();
        else if (difficulty == 2)
            Shoot();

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

        headAnimator.SetFloat("ProgressTime", elapsed / progressClip.length);

        if (elapsed >= progressClip.length)
            StartCoroutine(FinishChase());
    }

    void EasyChasing()
    {
        InitializeHp(5);

        minSpeed = 4f;
        maxSpeed = 6f;
        minInterval = 3f;
        maxInterval = 4.5f;
    }

    void MediumChasing()
    {
        InitializeHp(4);

        minSpeed = 5f;
        maxSpeed = 8f;
        minInterval = 2f;
        maxInterval = 3.5f;
    }

    void HardChasing()
    {
        InitializeHp(3);

        minSpeed = 8f;
        maxSpeed = 11f;
        minInterval = 0.7f;
        maxInterval = 1.5f;
    }

    void InitializeHp(int count)
    {
        hp.gameObject.SetActive(true);
        hearts.Add(hp.gameObject);

        for (int i = 1; i < count; i++)
        {
            Vector3 position = hp.position + Vector3.right * hpSpacing * i;

            GameObject heart = Instantiate(
                hp.gameObject,
                position,
                hp.rotation
            );

            hearts.Add(heart);
        }
    }

    void SpawnObstacle()
    {
        xyzEnemy prefab = obstacles[Random.Range(0, obstacles.Length)];

        float y = Random.value < 0.5f ? -2f : 2f;

        if (forever && difficulty == 1)
            y = Random.Range(-2f, 2f);

        else if (forever && difficulty == 2)
            y = Random.Range(-hardRange, hardRange);

        Vector3 position = new Vector3(
            spawn.position.x,
            y,
            prefab.transform.position.z
        );

        xyzEnemy enemy = Instantiate(
            prefab,
            position,
            prefab.transform.rotation
        );

        if (forever && difficulty == 2)
            enemy.transform.localScale *= enemyScale;

        enemy.gameObject.SetActive(true);

        enemy.Setup(
            this,
            Random.Range(minSpeed, maxSpeed),
            end.position.x
        );

        if (forever && difficulty == 1)
            CreateTarget(enemy);
    }

    void CreateTarget(xyzEnemy enemy)
    {
        SpriteRenderer sprite = enemy.GetComponentInChildren<SpriteRenderer>();

        SpriteRenderer frame = Instantiate(framePrefab);

        frame.transform.position = new Vector3(
            Random.Range(minTimingX, maxTimingX),
            sprite.bounds.center.y,
            sprite.bounds.center.z
        );

        frame.gameObject.SetActive(true);

        targets.Add(new Target
        {
            enemy = enemy,
            sprite = sprite,
            frame = frame
        });
    }

    void CheckTargets()
    {
        bool pressed = PressedOne();

        Target selected = null;
        float nearest = timingWindow;

        for (int i = targets.Count - 1; i >= 0; i--)
        {
            Target target = targets[i];

            if (target.enemy == null ||
                !target.enemy.isActiveAndEnabled ||
                target.frame == null ||
                target.sprite == null)
            {
                RemoveTarget(target);
                continue;
            }

            float distance =
                target.sprite.bounds.center.x -
                target.frame.transform.position.x;

            if (distance < -timingWindow)
            {
                RemoveTarget(target);
                continue;
            }

            if (pressed && Mathf.Abs(distance) <= nearest)
            {
                nearest = Mathf.Abs(distance);
                selected = target;
            }
        }

        if (selected != null)
        {
            xyzEnemy enemy = selected.enemy;

            RemoveTarget(selected);
            StartCoroutine(FadeEnemy(enemy));
        }
    }

    void RemoveTarget(Target target)
    {
        if (target.frame != null)
            Destroy(target.frame.gameObject);

        targets.Remove(target);
    }

    IEnumerator FadeEnemy(xyzEnemy enemy)
    {
        enemy.StopAllCoroutines();
        enemy.enabled = false;

        foreach (Collider2D col in enemy.GetComponentsInChildren<Collider2D>())
            col.enabled = false;

        foreach (Rigidbody2D rb in enemy.GetComponentsInChildren<Rigidbody2D>())
            rb.simulated = false;

        foreach (Animator anim in enemy.GetComponentsInChildren<Animator>())
            anim.enabled = false;

        SpriteRenderer[] sprites = enemy.GetComponentsInChildren<SpriteRenderer>();
        Color[] colors = new Color[sprites.Length];

        for (int i = 0; i < sprites.Length; i++)
            colors[i] = sprites[i].color;

        float timer = 0f;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;

            float alpha = Mathf.Clamp01(1f - timer / fadeDuration);

            for (int i = 0; i < sprites.Length; i++)
            {
                Color color = colors[i];
                color.a *= alpha;
                sprites[i].color = color;
            }

            yield return null;
        }

        Destroy(enemy.gameObject);
    }

    bool PressedOne()
    {
        return Input.GetKeyDown(KeyCode.Alpha1) ||
               Input.GetKeyDown(KeyCode.Keypad1);
    }

    void Shoot()
    {
        shootTimer -= Time.deltaTime;

        if (!PressedOne() || shootTimer > 0f)
            return;

        Bounds bounds = playerBody.bounds;

        Vector3 position = new Vector3(
            bounds.max.x + 0.2f,
            bounds.center.y,
            playerBody.transform.position.z
        );

        ChaseBullet bullet = Instantiate(
            bulletPrefab,
            position,
            Quaternion.identity
        );

        bullet.gameObject.SetActive(true);
        bullet.Setup(this);

        shootTimer = shootInterval;
    }

    public bool ShootEnemy(xyzEnemy enemy)
    {
        if (Finished || ExitMenu.IsOpen || !forever || difficulty != 2)
            return false;

        if (enemy == null || !enemy.isActiveAndEnabled)
            return false;

        StartCoroutine(FadeEnemy(enemy));

        return true;
    }

    public void HitObstacle()
    {
        if (Finished || ExitMenu.IsOpen)
            return;

        if (forever)
        {
            if (hearts.Count == 0)
                return;

            int last = hearts.Count - 1;

            Destroy(hearts[last]);
            hearts.RemoveAt(last);

            if (hearts.Count == 0)
                GameOver();

            return;
        }

        elapsed = Mathf.Max(0f, elapsed - 5f);

        headAnimator.SetFloat("ProgressTime", elapsed / progressClip.length);
    }

    void GameOver()
    {
        Finished = true;
        SceneManager.LoadScene("MenuNew");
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
            !ExitMenu.IsOpen &&
            endAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f &&
            medoLiAnimator.GetCurrentAnimatorStateInfo(catchLayer).normalizedTime >= 1f
        );

        SceneManager.LoadScene("End");
    }
}
