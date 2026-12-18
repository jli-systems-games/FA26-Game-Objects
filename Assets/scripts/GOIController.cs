using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// player controller - hammer movement is based on bennett foddy's getting over it code, running on 2d physics
// also does her arms (ik) and the camera follow
public class GOIController : MonoBehaviour
{
    [Header("Parts")]
    public Transform hammerPivot, hammer, hammerHead, hammerHandleEnd;
    public Camera cam;

    [Header("Mouse")]
    public float mouseSpeed = 1f;
    public float webSensitivity = 0.5f;   // only used in the itch build
    public float maxMouseJump = 1.5f;     // stops browser mouse glitches
    public float referenceHeight = 800f;  // mouse speed is worked out like the screen is always this tall, so window size doesn't matter
    public bool sensitivityKeys = true;   // - and = change the mouse speed while playing

    [Header("Foddy values")]
    public float cursorRadius = 3.5f;
    public float angleEpsilon = 5f;
    public float deadzone = 1f;
    public float foddyUnitsPerHammer = 2f;

    [Header("Physics")]
    public float bodyMass = 1f;
    public float tipMass = 0.2f;
    public float hingeStrength = 6f;
    public float sliderStrength = 8f;
    public float minReach = 0.3f, maxReach = 1.7f;
    public bool keepHammerInHands = true;
    public float headRadius = 0.1f;
    public float gravity = 15f;
    [Range(0f, 2f)] public float hammerGrip = 1f;
    [Range(0f, 2f)] public float potGrip = 1f;
    public float linearDrag = 0f;

    [Header("Pot lean")]
    public bool leanWithSlope = true;
    public float slopeLeanMax = 25f;
    public float slopeLeanTime = 0.15f;

    [Header("Placement")]
    public bool placeInFrontOfMap = true;
    public float frontMargin = 0.3f;
    public float hammerDepth = 0.36f;
    public LayerMask groundMask = ~0;

    [Header("Arms")]
    [Range(0.5f, 1f)] public float gripAt = 0.96f;
    public float handSpacing = 0.09f;
    public float handsBelowPivot = 0.12f;
    public float shoulderReachForward = 40f;
    public float elbowsForward = 0.4f, elbowsDown = 0.6f, elbowsOut = 0.2f;
    public bool avoidBody = true;
    [Range(0, 1)] public float chestLean = 0.15f;

    [Header("Camera")]
    public bool orthographic = true;
    public float viewHeight = 4f;
    public float perspectiveFov = 40f;
    public float camDistance = 20f;
    public float camSmoothTime = 0.25f;
    public Vector2 camOffset = new Vector2(0f, 0.6f);

    public Vector3 Head => tipRB ? (Vector3)tipRB.position : Vector3.zero;
    public Vector3 Pivot => hammerPivot.position;
    public float HandleLength => handleLength;
    public bool Planted { get; private set; }
    public bool Floating { get; private set; }
    public Vector3 FrontDir => new Vector3(0f, 0f, (cam && cam.transform.forward.z < 0f) ? 1f : -1f);

    Rigidbody2D bodyRB, hjRB, tipRB, fakeCursorRB;
    HingeJoint2D hj; SliderJoint2D sj;
    JointMotor2D motor, slider;
    Collider2D bodyCol, tipCol;
    PhysicsMaterial2D tipMat, potMat;
    Transform bodyT, tipT;
    float handleLength, k, z, mouseVelocityAverage = 0.1f, oldAngle, dotProd, posDelta;
    float hingeSign = 1f, sliderSign = 1f; int hingeVotes; bool sliderKnown;
    float lastAng; bool first = true;
    Quaternion modelBaseRot;
    float reachCap = float.MaxValue;
    float frameDt = 0.016f;
    float potBottom, lean, leanVel;
    readonly RaycastHit2D[] rayHits = new RaycastHit2D[6];
    readonly Collider2D[] hits = new Collider2D[8];
    Vector2 mouseAccum, bodyToPivot;
    Vector3 visualOffset;
    Vector2 baseDir; Quaternion baseRot;
    float floatSpeed, floatEase, floatTime;
    Vector3 camVel; float camZ;

    void Awake()
    {
        if (!hammerPivot) hammerPivot = Find("HammerPivot");
        if (!hammer) hammer = Find("Hammer");
        if (!hammerHead) hammerHead = Find("HammerHead");
        if (!hammerHandleEnd) hammerHandleEnd = Find("HammerHandleEnd");
        if (!cam) cam = Camera.main;
        if (placeInFrontOfMap) PlaceInFrontOfMap();
        z = transform.position.z;

        handleLength = Vector3.Distance(hammerHead.position, hammerHandleEnd.position);
        float L = handleLength; k = L / foddyUnitsPerHammer;
        Physics2D.gravity = new Vector2(0f, -gravity * L);
        Physics2D.velocityIterations = Mathf.Max(Physics2D.velocityIterations, 20);   // stops the joints stretching
        Physics2D.positionIterations = Mathf.Max(Physics2D.positionIterations, 10);
        baseDir = ((Vector2)(hammerHandleEnd.position - hammerHead.position)).normalized;
        baseRot = hammer.rotation;

        // turn off her 3d physics, the 2d bodies drive her now
        var rb3 = GetComponent<Rigidbody>();
        if (rb3) { rb3.isKinematic = true; rb3.detectCollisions = false; }
        foreach (var c in GetComponentsInChildren<Collider>()) c.enabled = false;

        // pot body
        var potT = Find("Pot");
        var potR = potT ? potT.GetComponent<Renderer>() : null;
        Bounds pb = potR ? potR.bounds : new Bounds(transform.position, Vector3.one * 0.5f * L);
        bodyT = new GameObject(name + "_Body2D").transform;
        bodyT.position = new Vector3(transform.position.x, transform.position.y, z);
        visualOffset = transform.position - bodyT.position;
        modelBaseRot = transform.rotation;
        bodyRB = bodyT.gameObject.AddComponent<Rigidbody2D>();
        bodyRB.mass = bodyMass; bodyRB.linearDamping = linearDrag;
        bodyRB.constraints = RigidbodyConstraints2D.FreezeRotation;   // stays upright so she doesn't rock
        bodyRB.interpolation = RigidbodyInterpolation2D.Interpolate;
        bodyRB.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        var pot = bodyT.gameObject.AddComponent<PolygonCollider2D>();
        Vector2 potC = (Vector2)(pb.center - bodyT.position);
        float w = pb.size.x * 0.5f, hh = pb.size.y * 0.5f;
        pot.SetPath(0, new[] {
            potC + new Vector2(-0.45f * w, -hh), potC + new Vector2(0.45f * w, -hh),
            potC + new Vector2(0.92f * w, -0.45f * hh), potC + new Vector2(w, 0.05f * hh),
            potC + new Vector2(0.78f * w, hh), potC + new Vector2(-0.78f * w, hh),
            potC + new Vector2(-w, 0.05f * hh), potC + new Vector2(-0.92f * w, -0.45f * hh) });
        potMat = new PhysicsMaterial2D("Pot") { friction = potGrip, bounciness = 0f };
        pot.sharedMaterial = potMat; bodyCol = pot;
        potBottom = potC.y - hh;

        // arm on a hinge at the chest
        bodyToPivot = (Vector2)(hammerPivot.position - bodyT.position);
        var armGo = new GameObject(name + "_HingeArm2D");
        armGo.transform.position = new Vector3(hammerPivot.position.x, hammerPivot.position.y, z);
        hjRB = armGo.AddComponent<Rigidbody2D>();
        hjRB.mass = 0.4f * bodyMass; hjRB.gravityScale = 0f;
        hjRB.interpolation = RigidbodyInterpolation2D.Interpolate;
        hj = armGo.AddComponent<HingeJoint2D>();
        hj.connectedBody = bodyRB; hj.autoConfigureConnectedAnchor = false;
        hj.anchor = Vector2.zero; hj.connectedAnchor = bodyToPivot;
        hj.useMotor = true; hj.enableCollision = false;
        float bodyWeight = bodyMass * gravity * L;
        motor = new JointMotor2D { motorSpeed = 0f, maxMotorTorque = hingeStrength * bodyWeight * L };
        hj.motor = motor;

        // max reach = how far her arms can actually hold the handle
        if (keepHammerInHands)
        {
            var up = Find("UpperArm.R", false); var lo = Find("LowerArm.R", false); var ha = Find("Hand.R", false);
            if (up && lo && ha)
            {
                float arm = Vector3.Distance(up.position, lo.position) + Vector3.Distance(lo.position, ha.position);
                float shoulder = Vector2.Distance(up.position, hammerPivot.position);
                float handsMax = (0.96f * L + 0.9f * arm + 0.5f * shoulder) / L;
                if (handsMax < maxReach) reachCap = handsMax;
            }
        }
        float maxR = Mathf.Min(maxReach, reachCap);

        // hammer tip on a slider along the arm
        float rMid = 0.5f * (minReach + maxR) * L;
        tipT = new GameObject(name + "_HammerTip2D").transform;
        tipT.position = new Vector3(hammerPivot.position.x + rMid, hammerPivot.position.y, z);
        tipRB = tipT.gameObject.AddComponent<Rigidbody2D>();
        tipRB.mass = tipMass; tipRB.linearDamping = linearDrag;
        tipRB.interpolation = RigidbodyInterpolation2D.Interpolate;
        tipRB.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        var circ = tipT.gameObject.AddComponent<CircleCollider2D>();
        circ.radius = headRadius * L;
        tipMat = new PhysicsMaterial2D("HammerTip") { friction = hammerGrip, bounciness = 0f };
        circ.sharedMaterial = tipMat; tipCol = circ;
        Physics2D.IgnoreCollision(tipCol, bodyCol);
        sj = tipT.gameObject.AddComponent<SliderJoint2D>();
        sj.connectedBody = hjRB; sj.autoConfigureConnectedAnchor = false; sj.autoConfigureAngle = false;
        sj.anchor = Vector2.zero; sj.connectedAnchor = Vector2.zero; sj.angle = 0f;
        sj.useLimits = false;   // limits get set in SetUpSlider
        sj.useMotor = true; sj.enableCollision = false;
        slider = new JointMotor2D { motorSpeed = 0f, maxMotorTorque = sliderStrength * bodyWeight };
        sj.motor = slider;

        // fake cursor the motors chase
        var cur = new GameObject(name + "_FakeCursor2D");
        cur.transform.position = tipT.position;
        fakeCursorRB = cur.AddComponent<Rigidbody2D>();
        fakeCursorRB.bodyType = RigidbodyType2D.Kinematic;

        SetUpArms();
        SetUpCamera();
    }

    // ---------------- input

    void Update()
    {
        if (Floating) return;
        var mouse = Mouse.current;
        if (mouse == null) return;
        if (mouse.leftButton.wasPressedThisFrame) Cursor.lockState = CursorLockMode.Locked;
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) Cursor.lockState = CursorLockMode.None;
        // tune the speed while playing (web build changes webSensitivity, editor changes mouseSpeed)
        var kb = Keyboard.current;
        if (sensitivityKeys && kb != null && (kb.minusKey.wasPressedThisFrame || kb.equalsKey.wasPressedThisFrame))
        {
            float step = kb.minusKey.wasPressedThisFrame ? -0.05f : 0.05f;
#if UNITY_WEBGL && !UNITY_EDITOR
            webSensitivity = Mathf.Max(0.05f, webSensitivity + step);
#else
            mouseSpeed = Mathf.Max(0.05f, mouseSpeed + step);
#endif
        }

        Vector2 px = mouse.delta.ReadValue();
        float cap = maxMouseJump * ScreenH();
        if (px.magnitude > cap) px = px.normalized * cap;
        float speed = mouseSpeed;
#if UNITY_WEBGL && !UNITY_EDITOR
        speed *= webSensitivity;
#endif
        Vector2 d = px * WorldPerPixel() * speed;
        frameDt = Mathf.Max(Time.unscaledDeltaTime, 1e-4f);
        Vector3 wd = cam ? cam.transform.right * d.x + cam.transform.up * d.y : new Vector3(d.x, d.y, 0f);
        mouseAccum += new Vector2(wd.x, wd.y);
    }

    float ScreenH() => referenceHeight > 0f ? referenceHeight : Mathf.Max(1, Screen.height);

    // metres per pixel of mouse movement
    float WorldPerPixel()
    {
        if (!cam) return 0.005f;
        if (cam.orthographic) return 2f * cam.orthographicSize / ScreenH();
        float dist = Mathf.Abs(Vector3.Dot(transform.position - cam.transform.position, cam.transform.forward));
        return 2f * dist * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad) / ScreenH();
    }

    // ---------------- physics

    void FixedUpdate()
    {
        if (Floating) { FloatStep(); return; }
        if (!sliderKnown) SetUpSlider();
        Planted = false;
        var filter = new ContactFilter2D { useLayerMask = true, layerMask = groundMask, useTriggers = false };
        int n = Physics2D.OverlapCircle(tipRB.position, headRadius * handleLength * 1.15f, filter, hits);
        for (int i = 0; i < n; i++) if (hits[i] != tipCol && hits[i] != bodyCol && !hits[i].isTrigger) { Planted = true; break; }
        ApplySurface();

        // spread the mouse movement over the physics steps (browser runs slower)
        float share = Mathf.Clamp01(Time.fixedDeltaTime / Mathf.Max(frameDt, Time.fixedDeltaTime));
        Vector2 mouseInput = mouseAccum * share; mouseAccum -= mouseInput;
        Vector2 mi = mouseInput / k;

        // ---- foddy's code (scaled by k)
        Vector2 mw = fakeCursorRB.position;
        mouseVelocityAverage = Mathf.Lerp(mouseVelocityAverage, Mathf.Max(0.1f * mi.magnitude, 0.001f), 0.05f) + 0.005f;

        Vector2 newPosition = fakeCursorRB.position + mouseInput;

        // keep the cursor within reach of her chest
        Vector2 me = hjRB.position;
        float radius = Mathf.Max(cursorRadius * k * 0.5f, Mathf.Min(maxReach, reachCap) * handleLength * 1.1f);
        if ((me - newPosition).magnitude > radius) newPosition = me + (newPosition - me).normalized * radius;

        Vector2 tipDelta = tipRB.position - mw;
        Vector2 poleDir = (tipRB.position - hjRB.position).normalized;
        dotProd = tipDelta.sqrMagnitude > 1e-12f ? Vector2.Dot(poleDir, tipDelta.normalized) : 0f;
        posDelta = tipDelta.magnitude * dotProd;

        // drift back to the hammer head when the mouse is slow
        newPosition += 0.5f * tipDelta * Mathf.Clamp(0.2f - Mathf.Min(mouseVelocityAverage, 0.2f), 0f, 0.2f);

        fakeCursorRB.MovePosition(newPosition);
        fakeCursorRB.linearVelocity = newPosition - fakeCursorRB.position;

        Vector2 mwDelta = hjRB.position - mw;
        Vector2 tDelta = hjRB.position - tipRB.position;
        float angleDelta = Vector2.SignedAngle(tDelta, mwDelta);
        angleDelta = Mathf.Sign(angleDelta) * Mathf.Max(Mathf.Abs(angleDelta / 2f), Mathf.Abs(angleDelta * angleDelta));
        angleDelta *= Mathf.Clamp01(Mathf.Abs(angleDelta) / angleEpsilon);

        float hingeCmd = Mathf.Clamp(angleDelta * 3f * Mathf.Pow(Mathf.Clamp01(mwDelta.magnitude / (deadzone * k)), 2), -800f, 800f);
        float bw = bodyMass * gravity * handleLength;
        motor.maxMotorTorque = hingeStrength * bw * handleLength;
        slider.maxMotorTorque = sliderStrength * bw;
        motor.motorSpeed = hingeSign * hingeCmd;
        hj.motor = motor;

        float speedFactor = 16f - Mathf.Max(sj.reactionTorque * 0.008f, 5f);
        float axisBlend = Mathf.Pow(dotProd, 4);
        float pd = posDelta / k;
        float sliderCmd = Mathf.Clamp(-pd * Mathf.Abs(pd) * speedFactor * axisBlend, -50f, 50f) * k;
        slider.motorSpeed = sliderSign * sliderCmd;
        sj.motor = slider;
        oldAngle = angleDelta;
        // ----

        MeasureHingeDirection();
    }

    // figure out which way unity counts the slider, then set the reach limits
    void SetUpSlider()
    {
        float tr = sj.jointTranslation;
        if (Mathf.Abs(tr) < 0.05f * handleLength) return;
        sliderSign = Mathf.Sign(tr);
        float L = handleLength, maxR = Mathf.Min(maxReach, reachCap);
        sj.limits = sliderSign > 0 ? new JointTranslationLimits2D { min = minReach * L, max = maxR * L }
                                   : new JointTranslationLimits2D { min = -maxR * L, max = -minReach * L };
        sj.useLimits = true;
        sliderKnown = true;
    }

    // same for the hinge direction
    void MeasureHingeDirection()
    {
        Vector2 rel = tipRB.position - hjRB.position;
        float ang = Mathf.Atan2(rel.y, rel.x) * Mathf.Rad2Deg;
        if (first) { lastAng = ang; first = false; return; }
        float armRate = Mathf.DeltaAngle(lastAng, ang) / Time.fixedDeltaTime - bodyRB.angularVelocity;
        lastAng = ang;
        float js = hj.jointSpeed;
        if (Mathf.Abs(armRate) < 40f || Mathf.Abs(js) < 40f) return;
        float s = Mathf.Sign(js * armRate);
        if (s == hingeSign) hingeVotes = Mathf.Min(hingeVotes + 1, 10);
        else if (--hingeVotes < 0) { hingeSign = s; hingeVotes = 3; }
    }

    // slippery zones change the friction
    void ApplySurface()
    {
        var hz = SlipperyZone.At(new Vector3(tipRB.position.x, tipRB.position.y, z));
        float hf = hz ? hz.friction : hammerGrip;
        if (!Mathf.Approximately(tipMat.friction, hf)) { tipMat.friction = hf; tipCol.sharedMaterial = tipMat; }
        var pz = SlipperyZone.At(new Vector3(bodyRB.position.x, bodyRB.position.y, z));
        float pf = pz ? pz.friction : potGrip;
        if (!Mathf.Approximately(potMat.friction, pf)) { potMat.friction = pf; bodyCol.sharedMaterial = potMat; }
    }

    // ---------------- ending (called from the menu when she wins)

    public void StartFloating(float speed = 1.5f, float easeIn = 2f)
    {
        if (Floating) return;
        Floating = true; floatSpeed = speed; floatEase = Mathf.Max(0.01f, easeIn); floatTime = 0f;
        mouseAccum = Vector2.zero;
        if (bodyCol) bodyCol.enabled = false;   // so nothing above blocks her
        if (tipCol) tipCol.enabled = false;
        Cursor.lockState = CursorLockMode.None; Cursor.visible = true;
    }

    void FloatStep()
    {
        floatTime += Time.fixedDeltaTime;
        float t = Mathf.Clamp01(floatTime / floatEase);
        float v = floatSpeed * t * t * (3f - 2f * t);
        foreach (var rb in new[] { bodyRB, hjRB, tipRB, fakeCursorRB })
        {
            if (!rb) continue;
            rb.gravityScale = 0f;
            rb.linearVelocity = new Vector2(0f, v);
            rb.angularVelocity = 0f;
        }
        hj.useMotor = false; sj.useMotor = false;
    }

    // ---------------- visuals

    void LateUpdate()
    {
        // model follows the 2d body, pot leans with the slope
        if (leanWithSlope && bodyRB) lean = Mathf.SmoothDampAngle(lean, SlopeUnderPot(), ref leanVel, slopeLeanTime);
        else lean = 0f;
        var rot = Quaternion.AngleAxis(lean, Vector3.forward);
        Vector3 basePt = new Vector3(bodyT.position.x, bodyT.position.y + potBottom, z);
        transform.rotation = rot * modelBaseRot;
        transform.position = basePt + rot * (new Vector3(0f, -potBottom, 0f) + visualOffset);

        // hammer follows the tip
        Vector3 pivot = hammerPivot.position;
        Vector3 h = tipT.position; h.z = pivot.z;
        Vector2 toPivot = (Vector2)(pivot - h);
        if (toPivot.sqrMagnitude > 1e-8f)
        {
            hammer.rotation = Quaternion.AngleAxis(Vector2.SignedAngle(baseDir, toPivot), Vector3.forward) * baseRot;
            hammer.position += (h + FrontDir * hammerDepth * handleLength) - hammerHead.position;
        }

        UpdateArms();
        UpdateCamera();
    }

    float SlopeUnderPot()
    {
        Vector2 o = bodyRB.position + new Vector2(0f, potBottom + 0.3f * handleLength);
        var filter = new ContactFilter2D { useLayerMask = true, layerMask = groundMask, useTriggers = false };
        int n = Physics2D.Raycast(o, Vector2.down, filter, rayHits, 0.6f * handleLength);
        for (int i = 0; i < n; i++)
        {
            var c = rayHits[i].collider;
            if (c == bodyCol || c == tipCol) continue;
            return Mathf.Clamp(Vector2.SignedAngle(Vector2.up, rayHits[i].normal), -slopeLeanMax, slopeLeanMax);
        }
        return lean;
    }

    // ---------------- camera

    void SetUpCamera()
    {
        if (!cam) return;
        bool onPlusZ = cam.transform.forward.z < 0f;
        cam.transform.rotation = Quaternion.Euler(0f, onPlusZ ? 180f : 0f, 0f);
        camZ = transform.position.z + (onPlusZ ? camDistance : -camDistance);
        cam.orthographic = orthographic;
        if (orthographic) cam.orthographicSize = viewHeight * 0.5f;
        else cam.fieldOfView = perspectiveFov;
        cam.nearClipPlane = 0.1f;
        cam.farClipPlane = camDistance + 200f;
        cam.transform.position = CamTarget();
    }

    Vector3 CamTarget() => new Vector3(transform.position.x + camOffset.x, transform.position.y + camOffset.y, camZ);

    void UpdateCamera()
    {
        if (!cam) return;
        if (orthographic) cam.orthographicSize = viewHeight * 0.5f;
        cam.transform.position = Vector3.SmoothDamp(cam.transform.position, CamTarget(), ref camVel, camSmoothTime);
    }

    // ---------------- arms (both fists on the handle)

    class Arm
    {
        public Transform shoulder, upper, lower, hand, gripPoint, gripAxis;
        public Quaternion shoulderRest, upperRest, lowerRest, handRest;
        public Vector3 gripLocal;
        public Quaternion handBasisInv;
    }

    Arm armL, armR;
    Transform chest; Quaternion chestRest;
    readonly List<Transform> avoid = new List<Transform>();
    bool armsReady;

    void SetUpArms()
    {
        chest = Find("Chest", false);
        if (chest) chestRest = chest.localRotation;
        armL = MakeArm("L"); armR = MakeArm("R");
        foreach (var t in GetComponentsInChildren<Transform>(true))
            if (t.name.StartsWith("Avoid_")) avoid.Add(t);
        armsReady = armL != null && armR != null;
        if (!armsReady) Debug.LogWarning("GOIController: arm bones or GripPoint/GripAxis missing");
    }

    Arm MakeArm(string s)
    {
        var a = new Arm
        {
            shoulder = Find("Shoulder." + s), upper = Find("UpperArm." + s), lower = Find("LowerArm." + s),
            hand = Find("Hand." + s), gripPoint = Find("GripPoint." + s), gripAxis = Find("GripAxis." + s)
        };
        if (!a.shoulder || !a.upper || !a.lower || !a.hand || !a.gripPoint || !a.gripAxis) return null;
        a.shoulderRest = a.shoulder.localRotation; a.upperRest = a.upper.localRotation;
        a.lowerRest = a.lower.localRotation; a.handRest = a.hand.localRotation;
        a.gripLocal = a.hand.InverseTransformPoint(a.gripPoint.position);
        Vector3 u2 = a.hand.InverseTransformDirection(a.gripAxis.position - a.gripPoint.position).normalized;
        Vector3 off = a.hand.InverseTransformDirection(a.gripPoint.position - a.hand.position);
        Vector3 u1 = Vector3.ProjectOnPlane(off, u2).normalized;
        a.handBasisInv = Quaternion.Inverse(Quaternion.LookRotation(u1, u2));
        return a;
    }

    void UpdateArms()
    {
        if (!armsReady) return;
        float L = handleLength;
        Vector3 pivot = Pivot, front = FrontDir, head = hammerHead.position;
        Vector3 along = hammerHandleEnd.position - head;
        Vector3 hd = along.normalized;

        // start from the rest pose every frame
        foreach (var a in new[] { armL, armR })
        {
            a.shoulder.localRotation = a.shoulderRest; a.upper.localRotation = a.upperRest;
            a.lower.localRotation = a.lowerRest; a.hand.localRotation = a.handRest;
        }
        if (chest)
        {
            chest.localRotation = chestRest;
            Vector2 toHead = (Vector2)(head - pivot);
            float side = toHead.x / Mathf.Max(toHead.magnitude, 1e-5f);
            chest.rotation = Quaternion.AngleAxis(-side * 60f * chestLean, Vector3.forward) * chest.rotation;
        }

        // bottom fist near the end of the handle, but not below the pot rim
        float tBottom = gripAt;
        Vector3 bottom = head + along * gripAt;
        float minY = pivot.y - handsBelowPivot * L;
        if (bottom.y < minY && along.y < -1e-5f)
            tBottom = Mathf.Clamp((minY - head.y) / along.y, 0.3f, gripAt);

        DoArm(armR, tBottom, head, along, hd, pivot, front, L);
        DoArm(armL, tBottom - handSpacing, head, along, hd, pivot, front, L);
    }

    void DoArm(Arm a, float tWant, Vector3 head, Vector3 along, Vector3 hd, Vector3 pivot, Vector3 front, float L)
    {
        // shoulder comes forward more when reaching across
        float sx = Mathf.Sign(a.upper.position.x - pivot.x);
        Vector3 wantGrip = head + along * tWant;
        float cross = Mathf.Clamp01((-(wantGrip.x - pivot.x) * sx + 0.06f * L) / (0.29f * L));
        float ang = shoulderReachForward * Mathf.Deg2Rad * (0.25f + 0.75f * cross);
        Vector3 tip = a.upper.position - a.shoulder.position;
        Vector3 newDir = (tip.normalized * Mathf.Cos(ang) + front * Mathf.Sin(ang)).normalized;
        a.shoulder.rotation = Quaternion.FromToRotation(tip, newDir) * a.shoulder.rotation;

        // find a spot on the handle this arm can reach
        Vector3 A = a.upper.position;
        float fist = (a.hand.TransformPoint(a.gripLocal) - a.hand.position).magnitude;
        float reach = ((a.lower.position - A).magnitude + (a.hand.position - a.lower.position).magnitude + fist) * 0.94f;
        float bestT = -1f, bestScore = float.MaxValue, closestT = 0.99f, closestD = float.MaxValue;
        for (int i = 0; i <= 54; i++)
        {
            float t = 0.45f + i * 0.01f;
            float d = (head + along * t - A).magnitude;
            if (d < closestD) { closestD = d; closestT = t; }
            if (d <= reach && Mathf.Abs(t - tWant) < bestScore) { bestScore = Mathf.Abs(t - tWant); bestT = t; }
        }
        Vector3 grip = head + along * (bestT >= 0f ? bestT : closestT);

        // fist rotation from the handle
        Vector3 w1 = Vector3.ProjectOnPlane(grip - A, hd);
        if (w1.sqrMagnitude < 1e-8f) w1 = Vector3.Cross(hd, Vector3.forward);
        Quaternion handRot = Quaternion.LookRotation(w1.normalized, hd) * a.handBasisInv;

        // solve the arm to the wrist
        a.hand.rotation = handRot;
        Vector3 wristTarget = grip - (a.hand.TransformPoint(a.gripLocal) - a.hand.position);
        Vector3 outward = A - pivot; outward.z = 0f;
        Vector3 pole = A + outward.normalized * elbowsOut * L + front * elbowsForward * L + Vector3.down * elbowsDown * L;
        Solve(a.upper, a.lower, a.hand, wristTarget, pole);

        if (avoidBody && avoid.Count > 0) AvoidBody(a, L);
        a.hand.rotation = handRot;
    }

    // swing the elbow so the arm doesn't go through her body
    void AvoidBody(Arm a, float L)
    {
        Vector3 A = a.upper.position, B = a.lower.position, C = a.hand.position;
        Vector3 axis = C - A; if (axis.sqrMagnitude < 1e-10f) return;
        axis.Normalize();
        float best = Cost(A, B, C, A, L);
        if (best <= 0f) return;
        float bestAng = 0f;
        for (int deg = -168; deg < 180; deg += 12)
        {
            if (deg == 0) continue;
            Quaternion q = Quaternion.AngleAxis(deg, axis);
            float c = Cost(A, A + q * (B - A), A + q * (C - A), A, L) + 0.0047f * L * Mathf.Abs(deg) * Mathf.Deg2Rad;
            if (c < best) { best = c; bestAng = deg; }
        }
        if (bestAng != 0f) a.upper.rotation = Quaternion.AngleAxis(bestAng, axis) * a.upper.rotation;
    }

    float Cost(Vector3 A, Vector3 B, Vector3 C, Vector3 shoulder, float L)
    {
        float cost = 0f, rU = 0.035f * L, rF = 0.03f * L;
        foreach (var s in avoid)
        {
            Vector3 c = s.position; float R = s.lossyScale.x;
            if ((c - shoulder).magnitude <= R + 0.035f * L) continue;
            for (int i = 0; i < 5; i++) { float d = rU + R - ((A + (B - A) * (0.5f + i * 0.125f)) - c).magnitude; if (d > 0f) cost += d; }
            for (int i = 0; i < 6; i++) { float d = rF + R - ((B + (C - B) * (i / 5f)) - c).magnitude; if (d > 0f) cost += d; }
        }
        return cost;
    }

    // two bone ik
    static void Solve(Transform a, Transform b, Transform c, Vector3 target, Vector3 pole)
    {
        Vector3 A = a.position, B = b.position, C = c.position;
        float lab = (B - A).magnitude, lbc = (C - B).magnitude;
        float lat = Mathf.Clamp((target - A).magnitude, 0.01f, lab + lbc - 0.001f);

        Vector3 ac = C - A, ab = B - A;
        Vector3 axis = Vector3.Cross(ac, ab);
        if (axis.sqrMagnitude < 1e-10f) axis = Vector3.Cross(ac, pole - A);
        if (axis.sqrMagnitude < 1e-10f) axis = Vector3.forward;
        axis.Normalize();
        float acab0 = Mathf.Acos(Mathf.Clamp(Vector3.Dot(ac.normalized, ab.normalized), -1f, 1f));
        float babc0 = Mathf.Acos(Mathf.Clamp(Vector3.Dot((A - B).normalized, (C - B).normalized), -1f, 1f));
        float acab1 = Mathf.Acos(Mathf.Clamp((lbc * lbc - lab * lab - lat * lat) / (-2f * lab * lat), -1f, 1f));
        float babc1 = Mathf.Acos(Mathf.Clamp((lat * lat - lab * lab - lbc * lbc) / (-2f * lab * lbc), -1f, 1f));
        a.rotation = Quaternion.AngleAxis((acab1 - acab0) * Mathf.Rad2Deg, axis) * a.rotation;
        b.rotation = Quaternion.AngleAxis((babc1 - babc0) * Mathf.Rad2Deg, axis) * b.rotation;

        Vector3 cNow = c.position - A, tDir = target - A;
        a.rotation = Quaternion.FromToRotation(cNow, tDir) * a.rotation;

        Vector3 n = tDir.normalized;
        Vector3 e = Vector3.ProjectOnPlane(b.position - A, n), p = Vector3.ProjectOnPlane(pole - A, n);
        if (e.sqrMagnitude > 1e-10f && p.sqrMagnitude > 1e-10f)
            a.rotation = Quaternion.AngleAxis(Vector3.SignedAngle(e, p, n), n) * a.rotation;
    }

    // ---------------- helpers

    // put her just in front of the map so she's not inside the rocks
    void PlaceInFrontOfMap()
    {
        bool any = false; Bounds b = default(Bounds);
        foreach (var m in FindObjectsByType<SolidMapCollision>(FindObjectsSortMode.None))
        {
            var root = m.mapModel ? m.mapModel : m.transform.parent;
            if (!root) continue;
            foreach (var r in root.GetComponentsInChildren<Renderer>())
            {
                if (r.transform.IsChildOf(m.transform)) continue;
                if (!any) { b = r.bounds; any = true; } else b.Encapsulate(r.bounds);
            }
        }
        if (!any) return;
        bool camOnPlusZ = !cam || cam.transform.forward.z < 0f;
        var p = transform.position;
        p.z = camOnPlusZ ? b.max.z + frontMargin : b.min.z - frontMargin;
        transform.position = p;
    }

    Transform Find(string partName, bool warn = true)
    {
        foreach (var t in GetComponentsInChildren<Transform>(true)) if (t.name == partName) return t;
        if (warn) Debug.LogWarning($"GOIController: couldn't find '{partName}'");
        return null;
    }

    void OnDestroy()
    {
        foreach (var rb in new Component[] { bodyRB, hjRB, tipRB, fakeCursorRB }) if (rb) Destroy(rb.gameObject);
    }

    void OnDrawGizmosSelected()
    {
        if (!Application.isPlaying || !tipRB) return;
        Gizmos.color = Planted ? Color.red : Color.green;
        Gizmos.DrawWireSphere(tipRB.position, headRadius * handleLength);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(fakeCursorRB.position, 0.05f * handleLength);
    }
}