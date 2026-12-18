using System.Collections.Generic;
using UnityEngine;

// all the game audio - wind loop + voice lines
// voice lines play once when she gets to their item, one at a time
public class GameAudio : MonoBehaviour
{
    [Header("Wind")]
    public AudioClip windClip;
    [Range(0f, 1f)] public float windVolume = 0.4f;
    public float windFadeIn = 2f;

    [System.Serializable]
    public class Line
    {
        public Transform item;
        public AudioClip clip;
        [Range(0f, 1f)] public float volume = 1f;
        [HideInInspector] public bool played;
        [HideInInspector] public Bounds box;
        [HideInInspector] public float dist;
    }

    [Header("Voice lines")]
    public List<Line> lines = new List<Line>();
    public float reachDistance = 1.5f;   // how close she has to get to the item
    public float passedAbove = 3f;       // or how far above it she has to climb
    public float pauseBetween = 0.4f;

    static AudioSource wind;   // survives restart so the wind doesn't cut out
    AudioSource voice;
    GOIController player;
    readonly Queue<Line> waiting = new Queue<Line>();
    readonly List<Line> reached = new List<Line>();
    Line current;
    float nextStart;
    bool pausedByMenu;

    void Awake()
    {
        if (!wind && windClip)
        {
            var go = new GameObject("Wind");
            DontDestroyOnLoad(go);
            wind = go.AddComponent<AudioSource>();
            wind.clip = windClip; wind.loop = true; wind.spatialBlend = 0f; wind.priority = 200;
            wind.volume = windFadeIn > 0f ? 0f : windVolume;
            wind.Play();
        }
        voice = gameObject.AddComponent<AudioSource>();
        voice.playOnAwake = false; voice.spatialBlend = 0f;
    }

    void Start()
    {
        player = FindFirstObjectByType<GOIController>();
        foreach (var l in lines) if (l.item) l.box = ItemBox(l.item);
    }

    // use what you see, not the pivot (blender pivots are at the bottom of the map)
    static Bounds ItemBox(Transform t)
    {
        bool any = false; Bounds b = new Bounds(t.position, Vector3.zero);
        foreach (var r in t.GetComponentsInChildren<Renderer>())
        {
            if (r is LineRenderer || r is ParticleSystemRenderer) continue;
            if (!any) { b = r.bounds; any = true; } else b.Encapsulate(r.bounds);
        }
        return b;
    }

    static float Dist(Bounds b, Vector3 p)
    {
        float dx = Mathf.Max(b.min.x - p.x, 0f, p.x - b.max.x);
        float dy = Mathf.Max(b.min.y - p.y, 0f, p.y - b.max.y);
        return Mathf.Sqrt(dx * dx + dy * dy);
    }

    void Update()
    {
        // wind fade in (unscaled so it works in the menu)
        if (wind && windFadeIn > 0f) wind.volume = Mathf.MoveTowards(wind.volume, windVolume, Time.unscaledDeltaTime * windVolume / windFadeIn);
        else if (wind) wind.volume = windVolume;

        // check which items she's reached
        if (player && player.hammerPivot && Time.timeScale > 0f)
        {
            Vector3 p = player.Pivot;
            foreach (var l in lines)
            {
                if (l.played || !l.item || !l.clip) continue;
                l.dist = Dist(l.box, p);
                if (l.dist <= reachDistance || (passedAbove > 0f && p.y >= l.box.max.y + passedAbove))
                {
                    l.played = true;
                    reached.Add(l);
                }
            }
            // if a few got reached at once, closest one first
            reached.Sort((a, b) => a.dist.CompareTo(b.dist));
            foreach (var l in reached) waiting.Enqueue(l);
            reached.Clear();
        }

        // pause with the menu
        if (Time.timeScale == 0f)
        {
            if (voice.isPlaying) { voice.Pause(); pausedByMenu = true; }
            return;
        }
        if (pausedByMenu) { voice.UnPause(); pausedByMenu = false; }

        // one at a time
        if (voice.isPlaying) return;
        if (current != null) { nextStart = Time.unscaledTime + pauseBetween; current = null; }
        if (Time.unscaledTime < nextStart || waiting.Count == 0) return;
        current = waiting.Dequeue();
        voice.clip = current.clip; voice.volume = current.volume;
        voice.Play();
    }

    void OnDrawGizmos()
    {
        // yellow box = how close she has to get to each item
        Gizmos.color = new Color(1f, 0.85f, 0.1f, 0.9f);
        foreach (var l in lines)
        {
            if (!l.item) continue;
            var b = Application.isPlaying ? l.box : ItemBox(l.item);
            Gizmos.DrawWireCube(b.center, new Vector3(b.size.x + 2f * reachDistance, b.size.y + 2f * reachDistance, 0.05f));
        }
    }
}
