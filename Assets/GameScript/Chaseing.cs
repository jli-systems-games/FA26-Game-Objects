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
    public bool TutorialOpen => tutorial != null && tutorial.IsOpen;
    public bool Paused => ExitMenu.IsOpen || TutorialOpen;
    public bool GameplayBlocked => Finished || Paused;

    private ChasTurt tutorial;
    private bool forever;
    private int difficulty;
    private int catchLayer = -1;

    private float elapsed;
    private float spawnTimer;
    private float shootTimer;

    private bool Medium => forever && difficulty == 1;
    private bool Hard => forever && difficulty == 2;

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
        tutorial = GetComponent<ChasTurt>();
        forever = SceneManager.GetActiveScene().name == "RunForever";

        SetVisible(progress, !forever);
        SetVisible(progressEnd, false);

        if (forever)
            InitializeForever();
        else
            UpdateProgress();

        if (medoLiAnimator != null)
        {
            catchLayer = medoLiAnimator.GetLayerIndex("Catch");

            if (catchLayer >= 0)
                medoLiAnimator.SetLayerWeight(catchLayer, 0f);
        }

        spawnTimer = minInterval;
    }

    void InitializeForever()
    {
        difficulty = ForeverMenu.Difficulty;

        HideTemplate(framePrefab);
        HideTemplate(bulletPrefab);

        SetVisible(bulletHint, Hard);
        SetVisible(frameHint, Medium);

        switch (difficulty)
        {
            case 0:
                SetDifficulty(5, 4f, 6f, 3f, 4.5f);
                break;

            case 1:
                SetDifficulty(4, 5f, 8f, 2f, 3.5f);
                break;

            case 2:
                SetDifficulty(3, 8f, 11f, 0.7f, 1.5f);
                break;
        }
    }

    void SetDifficulty(int count, float min, float max,
                       float intervalMin, float intervalMax)
    {
        minSpeed = min;
        maxSpeed = max;
        minInterval = intervalMin;
        maxInterval = intervalMax;

        InitializeHp(count);
    }

    void InitializeHp(int count)
    {
        bool sceneHeart = hp.gameObject.scene.IsValid();

        for (int i = 0; i < count; i++)
        {
            Vector3 position = hp.position + Vector3.right * hpSpacing * i;

            GameObject heart = i == 0 && sceneHeart
                ? hp.gameObject
                : Instantiate(hp.gameObject, position, hp.rotation);

            heart.SetActive(true);
            hearts.Add(heart);
        }
    }

    void Update()
    {
        if (GameplayBlocked)
            return;

        if (!forever)
            StoryChasing();
        else if (Medium)
            CheckTargets();
        else if (Hard)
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
        elapsed = Mathf.Min(
            elapsed + Time.deltaTime,
            progressClip.length
        );

        UpdateProgress();

        if (elapsed >= progressClip.length)
            StartCoroutine(FinishChase());
    }

    void UpdateProgress()
    {
        headAnimator.SetFloat(
            "ProgressTime",
            elapsed / progressClip.length
        );
    }

    void SpawnObstacle()
    {
        if (obstacles == null || obstacles.Length == 0)
            return;

        xyzEnemy prefab = obstacles[Random.Range(0, obstacles.Length)];

        float y = Medium ? Random.Range(-2f, 2f) :
                  Hard ? Random.Range(-hardRange, hardRange) :
                  Random.value < 0.5f ? -2f : 2f;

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

        if (Hard)
            enemy.transform.localScale *= enemyScale;

        enemy.gameObject.SetActive(true);

        enemy.Setup(
            this,
            Random.Range(minSpeed, maxSpeed),
            end.position.x
        );

        if (Medium)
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

            float difference = Mathf.Abs(distance);

            if (pressed && difference <= nearest)
            {
                nearest = difference;
                selected = target;
            }
        }

        if (selected == null)
            return;

        RemoveTarget(selected);
        StartCoroutine(FadeEnemy(selected.enemy));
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

        while (timer < fadeDuration && enemy != null)
        {
            timer += Time.deltaTime;

            float alpha = Mathf.Clamp01(1f - timer / fadeDuration);

            for (int i = 0; i < sprites.Length; i++)
            {
                if (sprites[i] == null)
                    continue;

                Color color = colors[i];
                color.a *= alpha;
                sprites[i].color = color;
            }

            yield return null;
        }

        if (enemy != null)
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
        if (GameplayBlocked || !Hard ||
            enemy == null || !enemy.isActiveAndEnabled)
            return false;

        StartCoroutine(FadeEnemy(enemy));

        return true;
    }

    public void HitObstacle()
    {
        if (GameplayBlocked)
            return;

        if (!forever)
        {
            elapsed = Mathf.Max(0f, elapsed - 5f);
            UpdateProgress();
            return;
        }

        if (hearts.Count == 0)
            return;

        int last = hearts.Count - 1;

        Destroy(hearts[last]);
        hearts.RemoveAt(last);

        if (hearts.Count == 0)
        {
            Finished = true;
            SceneManager.LoadScene("MenuNew");
        }
    }

    IEnumerator FinishChase()
    {
        Finished = true;

        progress.SetActive(false);
        progressEnd.SetActive(true);

        Animator endAnimator = progressEnd.GetComponentInChildren<Animator>();

        bool hasCatch = medoLiAnimator != null &&
                        catchLayer >= 0 &&
                        medoLiAnimator.HasState(
                            catchLayer,
                            Animator.StringToHash("Catch.Catch")
                        );

        if (hasCatch)
        {
            medoLiAnimator.SetLayerWeight(catchLayer, 1f);
            medoLiAnimator.Play("Catch.Catch", catchLayer, 0f);
        }

        yield return null;

        yield return new WaitUntil(() =>
            !ExitMenu.IsOpen &&
            (endAnimator == null ||
             endAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f) &&
            (!hasCatch ||
             medoLiAnimator.GetCurrentAnimatorStateInfo(catchLayer).normalizedTime >= 1f)
        );

        SceneManager.LoadScene("End");
    }

    void SetVisible(GameObject obj, bool visible)
    {
        if (obj != null)
            obj.SetActive(visible);
    }

    void HideTemplate(Component template)
    {
        if (template != null && template.gameObject.scene.IsValid())
            template.gameObject.SetActive(false);
    }
}