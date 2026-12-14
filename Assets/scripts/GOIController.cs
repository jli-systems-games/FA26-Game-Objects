using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Getting Over It movement, done the way the real game does it: the hammer head is a real physics object.
/// A stiff spring pulls the head toward where the mouse wants it, and the SAME force pushes back on the body.
/// - head in the air: it swings freely (and nudges the body a little, like in the game)
/// - head against a rock: the spring can't move it, so the push moves the BODY -> climb, hop, pole-vault
/// - let go while moving fast: the body keeps its momentum -> flings
/// - steep / smooth surfaces: the head slides (friction), so you have to find good spots
///
/// Put this on the top object of the character (GOI_Girl). The game plays on the world X/Y plane (Z = depth).
/// Every length is a multiple of the hammer length, so scaling the character just works
/// (scale gravity with it: Physics gravity Y = -9.81 x character scale).
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class GOIController : MonoBehaviour
{
    [Header("Parts (found by name automatically)")]
    public Transform hammerPivot;      // "HammerPivot"
    public Transform hammer;           // "Hammer"
    public Transform hammerHead;       // "HammerHead"
    public Transform hammerHandleEnd;  // "HammerHandleEnd"
    public Camera cam;

    [Header("Control")]
    public float mouseSensitivity = 0.0035f;  // hammer lengths per pixel of mouse movement
    public float minReach = 0.6f;             // closest the head comes to the chest
    public float maxReach = 1.3f;             // furthest (arms stretched)
    public float maxReachDown = 1.05f;        // furthest pointing straight down (the pot is in the way)

    [Header("Hammer physics (this is the 'feel')")]
    public float hammerWeight = 0.35f;        // head mass relative to the body
    public float springFrequency = 22f;       // how tightly the head follows the mouse (higher = snappier)
    [Range(0.3f, 2f)] public float springDamping = 1f;
    public float maxPush = 7f;                // strongest push, in body-weights (higher = bigger launches)
    [Range(0f, 1f)] public float bodyDampShare = 0.3f;   // 0 = bouncy pogo, 1 = no flings; 0.3 feels like the game
    public float headRadius = 0.09f;          // size of the head's collision ball (hammer lengths)
    [Range(0f, 1.5f)] public float headFriction = 0.7f;   // lower = the hammer slips more on rocks

    [Header("Body")]
    [Range(0f, 1.5f)] public float potFriction = 0.6f;
    public float airDrag = 0.05f;
    public float maxSpeed = 25f;              // safety cap, hammer lengths per second

    [Header("Look")]
    public float hammerDepth = 0.36f;         // hammer drawn this far in front of her (invisible from the camera)
    public LayerMask groundMask = ~0;

    // ---- used by GOIArmIK / GOICamera
    public Vector3 Head => headRb ? headRb.position : Vector3.zero;
    public Vector3 Pivot => hammerPivot.position;
    public float HandleLength => handleLength;
    public bool Planted { get; private set; }
    public Vector3 FrontDir => new Vector3(0f, 0f, (cam && cam.transform.forward.z < 0f) ? 1f : -1f);

    Rigidbody rb, headRb;
    Transform headT;
    Vector2 offset, lastOffset;
    float handleLength;
    Vector2 baseDir;
    Quaternion baseRot;
    Vector3 pivotLocal;           // pivot in this object's local space
    Collider[] own;
    readonly Collider[] overlaps = new Collider[16];

    void Awake()
    {
        if (!hammerPivot) hammerPivot = Find("HammerPivot");
        if (!hammer) hammer = Find("Hammer");
        if (!hammerHead) hammerHead = Find("HammerHead");
        if (!hammerHandleEnd) hammerHandleEnd = Find("HammerHandleEnd");
        if (!cam) cam = Camera.main;

        handleLength = Vector3.Distance(hammerHead.position, hammerHandleEnd.position);
        baseDir = ((Vector2)(hammerHandleEnd.position - hammerHead.position)).normalized;
        baseRot = hammer.rotation;
        pivotLocal = transform.InverseTransformPoint(hammerPivot.position);

        // ---- body
        rb = GetComponent<Rigidbody>();
        rb.mass = 1f;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        rb.constraints = RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezeRotation;
        rb.linearDamping = airDrag;
        rb.maxLinearVelocity = maxSpeed * handleLength;

        if (GetComponentsInChildren<Collider>().Length == 0)
        {
            var potT = Find("Pot");
            var potR = potT ? potT.GetComponent<Renderer>() : null;
            var b = potR ? potR.bounds : new Bounds(transform.position, Vector3.one);
            var capsule = gameObject.AddComponent<CapsuleCollider>();
            float s = Mathf.Max(transform.lossyScale.x, transform.lossyScale.y);
            capsule.direction = 1;
            capsule.center = transform.InverseTransformPoint(b.center);
            capsule.radius = b.extents.x * 0.95f / s;
            capsule.height = Mathf.Max(b.size.y / s, capsule.radius * 2f);
        }
        own = GetComponentsInChildren<Collider>();
        var potMat = new PhysicsMaterial("Pot") { dynamicFriction = potFriction, staticFriction = potFriction, bounciness = 0f,
                                                  frictionCombine = PhysicsMaterialCombine.Average };
        foreach (var c in own) c.sharedMaterial = potMat;

        // ---- hammer head: its own physics object (at the scene root, not inside the character)
        offset = new Vector2(0.6f, -0.5f).normalized * handleLength;
        lastOffset = offset;
        var go = new GameObject(name + "_HammerHeadPhysics");
        headT = go.transform;
        headT.position = PivotPhysics() + (Vector3)offset;
        headRb = go.AddComponent<Rigidbody>();
        headRb.mass = hammerWeight;
        headRb.interpolation = RigidbodyInterpolation.Interpolate;
        headRb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        headRb.constraints = RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezeRotation;
        headRb.linearDamping = airDrag;
        var ball = go.AddComponent<SphereCollider>();
        ball.radius = headRadius * handleLength;
        ball.sharedMaterial = new PhysicsMaterial("HammerHead") { dynamicFriction = headFriction, staticFriction = headFriction * 1.15f,
                                                                  bounciness = 0f, frictionCombine = PhysicsMaterialCombine.Average };
        foreach (var c in own) Physics.IgnoreCollision(ball, c);

        // hard limit: the head can never get further than full reach from the chest (this is what lets her hang)
        var joint = go.AddComponent<ConfigurableJoint>();
        joint.connectedBody = rb;
        joint.autoConfigureConnectedAnchor = false;
        joint.anchor = Vector3.zero;
        joint.connectedAnchor = pivotLocal;
        joint.xMotion = joint.yMotion = joint.zMotion = ConfigurableJointMotion.Limited;
        joint.angularXMotion = joint.angularYMotion = joint.angularZMotion = ConfigurableJointMotion.Free;
        joint.linearLimit = new SoftJointLimit { limit = maxReach * handleLength * 1.05f };
        joint.enableCollision = false;
    }

    void Update()
    {
        var mouse = Mouse.current;
        if (mouse == null) return;
        if (mouse.leftButton.wasPressedThisFrame) Cursor.lockState = CursorLockMode.Locked;
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) Cursor.lockState = CursorLockMode.None;

        Vector2 d = mouse.delta.ReadValue() * mouseSensitivity * handleLength;
        Vector3 w = cam ? cam.transform.right * d.x + cam.transform.up * d.y : new Vector3(d.x, d.y, 0f);
        offset += new Vector2(w.x, w.y);

        float m = offset.magnitude;
        float down = m > 1e-6f ? Mathf.Clamp01(-offset.y / m) : 0f;
        float minR = minReach * handleLength, maxR = Mathf.Lerp(maxReach, maxReachDown, down) * handleLength;
        if (m > maxR) offset *= maxR / m;
        else if (m < minR) offset = (m > 1e-6f ? offset / m : Vector2.down) * minR;   // passing the middle flips the hammer
    }

    void FixedUpdate()
    {
        // spring from the head toward the mouse target; the body gets the opposite push
        Vector3 target = PivotPhysics() + new Vector3(offset.x, offset.y, 0f);
        Vector2 offVel = (offset - lastOffset) / Time.fixedDeltaTime;     // how fast the mouse is moving the target
        lastOffset = offset;
        Vector3 targetVel = rb.linearVelocity + new Vector3(offVel.x, offVel.y, 0f);
        Vector3 err = target - headRb.position; err.z = 0f;
        float w = springFrequency;
        float cap = maxPush * rb.mass * Physics.gravity.magnitude;
        Vector3 spring = Vector3.ClampMagnitude(headRb.mass * w * w * err, cap);                 // the push: head AND body
        Vector3 relVel = headRb.linearVelocity - targetVel; relVel.z = 0f;
        Vector3 damp = Vector3.ClampMagnitude(-2f * springDamping * w * headRb.mass * relVel, cap);   // steadies the head
        headRb.AddForce(spring + damp);
        rb.AddForce(-spring - damp * bodyDampShare);   // only part of the damping reaches the body, so flings keep their momentum

        Planted = Touching(headRb.position, headRadius * handleLength * 1.15f);
    }

    void LateUpdate()
    {
        // hammer mesh follows the (interpolated) physics head and points back at the chest
        Vector3 pivot = hammerPivot.position;
        Vector3 h = headT.position; h.z = pivot.z;
        Vector2 toPivot = (Vector2)(pivot - h);
        if (toPivot.sqrMagnitude < 1e-8f) return;
        hammer.rotation = Quaternion.AngleAxis(Vector2.SignedAngle(baseDir, toPivot), Vector3.forward) * baseRot;
        hammer.position += (h + FrontDir * hammerDepth * handleLength) - hammerHead.position;
    }

    Vector3 PivotPhysics() => rb ? rb.position + rb.rotation * Vector3.Scale(pivotLocal, transform.lossyScale) : hammerPivot.position;

    bool Touching(Vector3 at, float radius)
    {
        int n = Physics.OverlapSphereNonAlloc(at, radius, overlaps, groundMask, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < n; i++)
        {
            var c = overlaps[i];
            if (c.attachedRigidbody == headRb) continue;
            bool mine = false; foreach (var o in own) if (o == c) { mine = true; break; }
            if (!mine) return true;
        }
        return false;
    }

    Transform Find(string partName)
    {
        foreach (var t in GetComponentsInChildren<Transform>(true)) if (t.name == partName) return t;
        Debug.LogWarning($"GOIController: couldn't find '{partName}' under {gameObject.name}");
        return null;
    }

    void OnDestroy() { if (headT) Destroy(headT.gameObject); }

    void OnDrawGizmosSelected()
    {
        if (!Application.isPlaying || !headRb) return;
        Gizmos.color = Planted ? Color.red : Color.green;
        Gizmos.DrawWireSphere(headRb.position, headRadius * handleLength);
    }
}
