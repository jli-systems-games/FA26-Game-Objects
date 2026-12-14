using UnityEngine;

public class EdgesChapter : MonoBehaviour
{
    public Camera cam;

    [System.NonSerialized] public EdgesBody body;
    [System.NonSerialized] public EdgesBodyView bodyView;
    [System.NonSerialized] public EdgesBlade blade;
    [System.NonSerialized] public EdgesBladeView bladeView;
    [System.NonSerialized] public EdgesSound sound;
    [System.NonSerialized] public EdgesStory story;
    [System.NonSerialized] public float deform, stir, act;

    float colorT, inst, stepAcc;

    void Start()
    {
        if (cam == null) cam = Camera.main;
        cam.clearFlags = CameraClearFlags.SolidColor;
        EdgesSpace.Init(cam);

        body = GetComponent<EdgesBody>();
        bodyView = GetComponent<EdgesBodyView>();
        blade = GetComponent<EdgesBlade>();
        bladeView = GetComponent<EdgesBladeView>();
        sound = GetComponent<EdgesSound>();
        story = GetComponent<EdgesStory>();

        bodyView.Setup();
        bladeView.Init();
        sound.Init();
        blade.Init(this, body);
        ResetAll();
    }

    public void ResetAll()
    {
        body.Build(bodyView.Area);
        bodyView.Init(body);
        blade.ResetBlade(bladeView.StartTip);
        story.ResetStory();
        deform = 0f;
        stir = 0f;
        act = 0f;
        colorT = 0f;
        inst = 0f;
    }

    public void AddStir(float dA)
    {
        if (Mathf.Abs(dA) < 0.00001f) return;
        stir = Mathf.Min(0.2f, stir + Mathf.Abs(dA));
        deform = Mathf.Clamp01(deform + Mathf.Abs(dA) * 0.045f);
    }

    void Update()
    {
        float dt = Time.deltaTime;
        if (!story.PanelShown) blade.HandleInput();

        stepAcc += Mathf.Min(dt, 0.1f);
        int steps = 0;
        while (stepAcc >= 1f / 60f && steps < 4)
        {
            blade.StepBlade();
            int broke = body.Step(blade, deform, stir);
            if (broke > 0)
            {
                deform = Mathf.Clamp01(deform + broke * 0.003f);
                sound.Tick(broke);
            }
            stir *= 0.9f;
            act *= 0.96f;
            stepAcc -= 1f / 60f;
            steps++;
        }
        if (steps == 4) stepAcc = 0f;

        float depth = blade.Depth01, press = blade.Pressure01;
        inst = Mathf.Lerp(inst, Mathf.Clamp(depth * 0.75f + press * 0.25f + stir * 4f + act * 0.15f, 0f, 1.15f), EdgesSpace.Rate(0.1f, dt));
        colorT = Mathf.Lerp(colorT, Mathf.Clamp(deform * 1.15f + inst * (1f - deform * 0.3f), 0f, 2f), EdgesSpace.Rate(0.06f, dt));
        float calm = Mathf.Clamp01(colorT);

        cam.backgroundColor = EdgesPalette.Get(EdgesPalette.Background, calm);
        bodyView.Draw(colorT, deform, stir, deform * 0.7f + act * 1.3f + press * 2f);
        bladeView.Draw(blade.Tip, blade.Angle, EdgesPalette.Get(EdgesPalette.Blade, calm));

        bool started = blade.Dragging || blade.Mode != EdgesBlade.Free;
        bool canEnd = blade.HasLeft && blade.Mode == EdgesBlade.Free && !blade.Dragging && deform > 0.25f;
        story.Tick(started, canEnd, dt);

        sound.UpdateLoops(blade.Mode, depth, blade.AngleFromEntry, stir, deform, blade.frameMove);
        blade.frameMove = 0f;
    }
}