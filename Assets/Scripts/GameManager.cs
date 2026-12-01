using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Prefabs")]
    public ItchSpot itchSpotPrefab;
    public Welt weltPrefab;

    [Header("References")]
    public Camera cam;
    public Collider2D bodyCollider;
    public SpriteRenderer bodyRenderer;
    public GameObject endText;              // optional, add tomorrow

    [Header("Skin")]
    public Color skinColor = new Color(1f, 0.85f, 0.75f);
    public Color rashColor = new Color(0.95f, 0.45f, 0.45f);

    [Header("Close-up")]
    public Vector2 closeUpCenter = new Vector2(1f, 1f);
    public float closeUpSize = 1.5f;

    [Header("Rules")]
    public float spawnInterval = 1.5f;
    public float scratchRadius = 0.3f;
    public int weltsPerScratch = 2;
    public int hiddenWeltsPerScratch = 4;   // welts appearing where the player can't see
    public int scratchesToEnd = 30;

    [Header("Reveal")]
    public Vector2 revealCenter = Vector2.zero;
    public float revealSize = 9f;
    public float revealDuration = 4f;

    List<ItchSpot> spots = new List<ItchSpot>();
    int scratchCount = 0;
    float spawnTimer = 0f;
    bool ended = false;
    bool canRestart = false;
    Vector2 lastMouseWorld;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        cam.orthographicSize = closeUpSize;
        cam.transform.position = new Vector3(closeUpCenter.x, closeUpCenter.y, -10f);
        bodyRenderer.color = skinColor;
        if (endText != null) endText.SetActive(false);
        lastMouseWorld = MouseWorld();
    }

    void Update()
    {
        if (ended)
        {
            if (canRestart && (Mouse.current.leftButton.wasPressedThisFrame || Keyboard.current.rKey.wasPressedThisFrame))
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            return;
        }

        // 1. a new itch appears on its own every few seconds
        spawnTimer += Time.deltaTime;
        if (spawnTimer >= spawnInterval)
        {
            spawnTimer = 0f;
            SpawnItchSpot(RandomPointInView());
        }

        // 2. scratching = holding the mouse and rubbing over a spot
        Vector2 mouseWorld = MouseWorld();
        float moved = Vector2.Distance(mouseWorld, lastMouseWorld);
        lastMouseWorld = mouseWorld;

        if (Mouse.current.leftButton.isPressed && moved > 0f)
        {
            for (int i = spots.Count - 1; i >= 0; i--)
            {
                ItchSpot spot = spots[i];
                if (Vector2.Distance(mouseWorld, spot.transform.position) < scratchRadius)
                {
                    spot.scratchProgress += moved;
                    if (spot.scratchProgress >= spot.scratchNeeded)
                        Scratch(spot);
                }
            }
        }
    }

    public void SpawnItchSpot(Vector2 pos)
    {
        if (ended) return;
        ItchSpot s = Instantiate(itchSpotPrefab, pos, Quaternion.identity);
        spots.Add(s);
    }

    void Scratch(ItchSpot spot)
    {
        Vector2 pos = spot.transform.position;
        spots.Remove(spot);
        Destroy(spot.gameObject);
        scratchCount++;

        // welts right where you scratched (visible)
        for (int i = 0; i < weltsPerScratch; i++)
            SpawnWelt(pos + Random.insideUnitCircle * 0.3f, true);

        // welts elsewhere on the body (you don't notice them)
        for (int i = 0; i < hiddenWeltsPerScratch; i++)
            SpawnWelt(RandomPointOnBody(), false);

        float t = (float)scratchCount / scratchesToEnd;
        bodyRenderer.color = Color.Lerp(skinColor, rashColor, t);

        if (scratchCount >= scratchesToEnd)
            StartCoroutine(Reveal());
    }

    void SpawnWelt(Vector2 pos, bool canItch)
    {
        Welt w = Instantiate(weltPrefab, pos, Quaternion.identity);
        w.canBecomeItchy = canItch;
    }

    IEnumerator Reveal()
    {
        ended = true;
        yield return new WaitForSeconds(0.8f);

        Vector3 startPos = cam.transform.position;
        Vector3 endPos = new Vector3(revealCenter.x, revealCenter.y, -10f);
        float startSize = cam.orthographicSize;

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / revealDuration;
            float e = Mathf.SmoothStep(0f, 1f, t);
            cam.orthographicSize = Mathf.Lerp(startSize, revealSize, e);
            cam.transform.position = Vector3.Lerp(startPos, endPos, e);
            yield return null;
        }

        if (endText != null) endText.SetActive(true);
        canRestart = true;
    }

    Vector2 MouseWorld()
    {
        Vector2 screen = Mouse.current.position.ReadValue();
        return cam.ScreenToWorldPoint(new Vector3(screen.x, screen.y, 0f));
    }

    Vector2 RandomPointInView()
    {
        float h = closeUpSize * 0.8f;
        float w = h * cam.aspect;
        return closeUpCenter + new Vector2(Random.Range(-w, w), Random.Range(-h, h));
    }

    Vector2 RandomPointOnBody()
    {
        Bounds b = bodyCollider.bounds;
        for (int i = 0; i < 30; i++)
        {
            Vector2 p = new Vector2(Random.Range(b.min.x, b.max.x), Random.Range(b.min.y, b.max.y));
            if (bodyCollider.OverlapPoint(p)) return p;
        }
        return b.center;
    }
}