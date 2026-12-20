using UnityEngine;

// The hub of the chapter. It keeps the update order and passes events between the parts.
public class ComfortsChapter : MonoBehaviour
{
    [Header("Scene")]
    public Camera cam;

    [Header("Parts (drag in from the Hierarchy)")]
    public ComfortsBackground background;
    public ComfortsZoneA zoneA;
    public ComfortsZoneB zoneB;
    public ComfortsPlayer player;
    public ComfortsTethers tethers;
    public ComfortsRing ring;
    public ComfortsTraces traces;
    public ComfortsThread thread;
    public ComfortsHints hints;
    public ComfortsStory story;
    public ComfortsCameraRig cameraRig;
    public ComfortsSound sound;

    [System.NonSerialized] public ComfortsInput input;
    [System.NonSerialized] public ComfortsPhysics physics;
    [System.NonSerialized] public ComfortsProgress progress;
    [System.NonSerialized] public ComfortsView view;
    [System.NonSerialized] public ComfortsColors colors;

    [System.NonSerialized] public bool ending;
    [System.NonSerialized] public float endTime;
    [System.NonSerialized] public float snapDone, snapPotential;

    void Start()
    {
        if (cam == null) cam = Camera.main;
        cam.clearFlags = CameraClearFlags.SolidColor;
        ComfortsSpace.Init(cam);

        input = GetComponent<ComfortsInput>();
        physics = GetComponent<ComfortsPhysics>();
        progress = GetComponent<ComfortsProgress>();
        view = GetComponent<ComfortsView>();
        colors = GetComponent<ComfortsColors>();

        physics.Init(this);
        progress.Init(this);
        view.Init(this);
        colors.Init(this);
        background.Init(this);
        zoneA.Init(this);
        zoneB.Init(this);
        player.Init(this);
        tethers.Init(this);
        ring.Init(this);
        traces.Init(this);
        thread.Init(this);
        hints.Init(this);
        story.Init(this);
        cameraRig.Init(this);
        if (sound != null) sound.Init(this);
    }

    void Update()
    {
        float dt = Mathf.Min(Time.deltaTime, 0.05f);

        physics.Tick(dt);
        progress.Read();
        view.Tick(dt);
        player.Tick(dt);
        colors.Tick(dt);

        if (!ending && physics.started && physics.playTime >= progress.backupTime) StartEnding();
        if (ending) endTime += dt;

        background.Tick(dt);
        zoneA.Tick(dt);
        zoneB.Tick(dt);
        tethers.Tick(dt);
        ring.Tick(dt);
        traces.Tick(dt);
        thread.Tick(dt);
        hints.Tick(dt);
        story.Tick(dt);
        cameraRig.Tick(dt);
        if (sound != null) sound.Tick(dt);
    }

    // Called by ComfortsPhysics when the body crosses the dynamic threshold.
    public void Broke(int from, int to, bool first, float speed)
    {
        if (first)
        {
            tethers.Regrow();
            return;
        }
        view.OnBreak();
        tethers.Snap(from);
        ring.Release(from);
        traces.Mark(from);
        player.Kick(6f);
        if (sound != null) sound.Snap(to);
    }

    // Called by ComfortsPhysics when the body reaches |x| >= zoneEdge on a new side.
    public void Arrived(int zone, bool counted)
    {
        progress.Arrive(counted);
        thread.Arrive(counted);
        player.Kick(-2.5f);
        player.NewLane(physics.switches);
        if (counted && progress.ReachedEnd()) StartEnding();
    }

    public void StartEnding()
    {
        if (ending) return;
        if (!physics.started) physics.started = true;
        progress.Read();
        snapDone = progress.done;
        snapPotential = progress.potential;
        ending = true;
        endTime = 0f;
        input.locked = true;
        physics.endingActive = true;
        cameraRig.FrameTraces(traces.Bounds());
    }

    // Ending timeline, each value goes 0 to 1 (Shapes goes 1 to 0).
    public float Shapes { get { return ending ? 1f - ComfortsSpace.Smooth((endTime - 0.3f) / 2.6f) : 1f; } }
    public float Paper { get { return ending ? ComfortsSpace.Smooth((endTime - 0.8f) / 2.6f) : 0f; } }
    public float Ink { get { return ending ? ComfortsSpace.Smooth((endTime - 1f) / 2.8f) : 0f; } }
    public float CamBlend { get { return ending ? ComfortsSpace.EaseInOut((endTime - 0.6f) / 3.8f) : 0f; } }

    // Hook this to the Preview Ending context menu while testing.
    [ContextMenu("Preview Ending")]
    void PreviewEnding()
    {
        StartEnding();
    }
}
