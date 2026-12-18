using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

// menus - start, controls, pause and the win ending
// panels get found by name under the canvas: start, controls, pause, win
public class GameMenu : MonoBehaviour
{
    [Header("Panels")]
    public Canvas canvas;
    public GameObject startPanel, controlsPanel, pausePanel, winPanel;
    public bool showStartOnLoad = true;

    [Header("Win")]
    public Transform winItem;            // the thing at the top she has to reach
    public float winReach = 1.5f;
    public float winPassedAbove = 2f;
    public float floatSpeed = 1.5f;
    public float floatEaseIn = 2f;
    public float winPanelDelay = 2.5f;
    public AudioClip winSound;

    GOIController player;
    GameObject returnTo;
    bool inGame, won;
    float wonAt;
    Bounds winBox;
    static bool playRightAway;   // restart skips the title screen

    void Awake()
    {
        if (!canvas) canvas = FindAnyObjectByType<Canvas>();
        if (canvas)
        {
            if (!startPanel) startPanel = FindChild(canvas.transform, "start");
            if (!controlsPanel) controlsPanel = FindChild(canvas.transform, "controls");
            if (!pausePanel) pausePanel = FindChild(canvas.transform, "pause");
            if (!winPanel) winPanel = FindChild(canvas.transform, "win");
        }
        if (winPanel) winPanel.SetActive(false);
        player = FindAnyObjectByType<GOIController>();
    }

    void Start()
    {
        if (winItem) winBox = ItemBox(winItem);
        if (showStartOnLoad && !playRightAway) Show(startPanel);
        else StartPlaying();
        playRightAway = false;
    }

    void Update()
    {
        if (won)
        {
            if (winPanel && !winPanel.activeSelf && Time.unscaledTime >= wonAt + winPanelDelay)
            {
                winPanel.SetActive(true);
                Cursor.lockState = CursorLockMode.None; Cursor.visible = true;
            }
            return;
        }

        if (inGame && winItem && player && player.hammerPivot)
        {
            Vector3 p = player.Pivot;
            if (Dist(winBox, p) <= winReach || (winPassedAbove > 0f && p.y >= winBox.max.y + winPassedAbove)) Win();
        }

        var kb = Keyboard.current;
        if (kb == null || !kb.escapeKey.wasPressedThisFrame) return;
        if (controlsPanel && controlsPanel.activeSelf) CloseControls();
        else if (inGame && pausePanel) Pause();
        else if (pausePanel && pausePanel.activeSelf) Resume();
    }

    // ---------------- buttons

    public void StartGame() => StartPlaying();

    public void OpenControls()
    {
        returnTo = (pausePanel && pausePanel.activeSelf) ? pausePanel : startPanel;
        Show(controlsPanel);
    }

    public void CloseControls() => Show(returnTo ? returnTo : startPanel);
    public void ToggleFullscreen() => Screen.fullScreen = !Screen.fullScreen;
    public void Pause() => Show(pausePanel);
    public void Resume() => StartPlaying();

    // restart on the title screen just starts, in game it goes back to the bottom
    public void RestartLevel()
    {
        if (!inGame && !won && startPanel && startPanel.activeSelf) { StartPlaying(); return; }
        playRightAway = true;
        Reload();
    }

    public void BackToMainMenu() { playRightAway = false; Reload(); }

    // ---------------- win

    void Win()
    {
        won = true; inGame = false; wonAt = Time.unscaledTime;
        player.StartFloating(floatSpeed, floatEaseIn);
        if (winSound)
        {
            var a = new GameObject("WinSound").AddComponent<AudioSource>();
            a.spatialBlend = 0f; a.clip = winSound; a.Play();
        }
    }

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

    // ---------------- helpers

    void Reload()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void StartPlaying()
    {
        HideAll();
        if (EventSystem.current) EventSystem.current.SetSelectedGameObject(null);
        if (player) player.enabled = true;
        Time.timeScale = 1f;
        inGame = true;
    }

    // show a panel, pause the game, free the mouse
    void Show(GameObject panel)
    {
        HideAll();
        if (panel) panel.SetActive(true);
        if (player) player.enabled = false;
        Time.timeScale = 0f;
        inGame = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void HideAll()
    {
        if (startPanel) startPanel.SetActive(false);
        if (controlsPanel) controlsPanel.SetActive(false);
        if (pausePanel) pausePanel.SetActive(false);
        if (winPanel) winPanel.SetActive(false);
    }

    static GameObject FindChild(Transform root, string name)
    {
        foreach (var t in root.GetComponentsInChildren<Transform>(true))
            if (t != root && t.name.Equals(name, System.StringComparison.OrdinalIgnoreCase)) return t.gameObject;
        return null;
    }

#if UNITY_EDITOR
    // ---------------- one time setup stuff (right click the component)

    // copies my old setup (voice lines, wind, win spot, camera) into the new combined scripts
    [ContextMenu("Copy settings from old scripts")]
    void CopyOldSettings()
    {
        var audio = GetComponent<GameAudio>();
        if (!audio) audio = gameObject.AddComponent<GameAudio>();

        foreach (var o in Old("VoiceLine"))
        {
            var l = new GameAudio.Line { item = ((Component)o).transform, clip = Get<AudioClip>(o, "clip"), volume = Get<float>(o, "volume") };
            if (!audio.lines.Exists(x => x.item == l.item && x.clip == l.clip)) audio.lines.Add(l);
        }
        foreach (var o in Old("AmbientLoop"))
        { audio.windClip = Get<AudioClip>(o, "clip"); audio.windVolume = Get<float>(o, "volume"); audio.windFadeIn = Get<float>(o, "fadeIn"); }

        foreach (var o in Old("WinZone"))
        {
            winItem = ((Component)o).transform;
            if (!winPanel) winPanel = Get<GameObject>(o, "winPanel");
            winSound = Get<AudioClip>(o, "winSound");
            floatSpeed = Get<float>(o, "floatSpeed"); winPanelDelay = Get<float>(o, "panelDelay");
        }

        var p = FindAnyObjectByType<GOIController>();
        foreach (var o in Old("GOICamera"))
        {
            if (!p) break;
            p.viewHeight = Get<float>(o, "viewHeight"); p.camDistance = Get<float>(o, "distance");
            p.camSmoothTime = Get<float>(o, "smoothTime"); p.camOffset = Get<Vector2>(o, "screenOffset");
            p.orthographic = Get<bool>(o, "orthographic");
            UnityEditor.EditorUtility.SetDirty(p);
        }

        UnityEditor.EditorUtility.SetDirty(audio);
        UnityEditor.EditorUtility.SetDirty(this);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(gameObject.scene);
        Debug.Log($"copied {audio.lines.Count} voice lines, wind: {(audio.windClip ? audio.windClip.name : "none")}, win item: {(winItem ? winItem.name : "none")}");
    }

    static Object[] Old(string type)
    {
        var t = System.Type.GetType(type);
        return t == null ? new Object[0] : FindObjectsByType(t, FindObjectsInactive.Include, FindObjectsSortMode.None);
    }

    static T Get<T>(object o, string field)
    {
        var f = o.GetType().GetField(field);
        return f != null && f.GetValue(o) is T v ? v : default(T);
    }

    // after deleting the old script files
    [ContextMenu("Remove missing scripts")]
    void RemoveMissing()
    {
        int n = 0;
        foreach (var root in gameObject.scene.GetRootGameObjects())
            foreach (var t in root.GetComponentsInChildren<Transform>(true))
                n += UnityEditor.GameObjectUtility.RemoveMonoBehavioursWithMissingScript(t.gameObject);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(gameObject.scene);
        Debug.Log($"removed {n} missing scripts");
    }
#endif
}
