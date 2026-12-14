using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Diogenes-style arms: both fists hold the end of the hammer handle, the shoulders come forward when
/// reaching across, and the elbows swing out of the way of the body (invisible "Avoid_" spheres in the FBX).
/// Put it on the same object as GOIController. Everything is worked out fresh from the rest pose each frame,
/// so nothing drifts or flickers. World-space maths only, so bone orientations from the export don't matter.
/// </summary>
[DefaultExecutionOrder(100)]
public class GOIArmIK : MonoBehaviour
{
    public GOIController controller;

    [Header("Grip (fractions of the hammer length)")]
    [Range(0.5f, 1f)] public float gripAt = 0.96f;     // bottom hand: 0 = hammer head, 1 = handle end
    public float handSpacing = 0.09f;                    // gap between the two fists
    public float handsBelowPivot = 0.12f;                // fists stay above this (keeps them above the pot rim)

    [Header("Natural reaching")]
    public float shoulderReachForward = 40f;             // degrees the shoulder comes forward when reaching across
    public float elbowsForward = 0.4f, elbowsDown = 0.6f, elbowsOut = 0.2f;
    public bool avoidBody = true;
    [Range(0, 1)] public float chestLean = 0.15f;

    class Arm
    {
        public string side;
        public Transform shoulder, upper, lower, hand, gripPoint, gripAxis;
        public Quaternion shoulderRest, upperRest, lowerRest, handRest;
        public Vector3 gripLocal;          // fist centre in the hand's local space
        public Quaternion handBasisInv;    // inverse of the fist's rest frame in hand-local space
    }

    Arm armL, armR;
    Transform chest; Quaternion chestRest;
    readonly List<Transform> avoid = new List<Transform>();
    bool ready;

    void Awake()
    {
        if (!controller) controller = GetComponent<GOIController>();
        chest = Find("Chest");
        if (chest) chestRest = chest.localRotation;
        armL = MakeArm("L"); armR = MakeArm("R");
        foreach (var t in GetComponentsInChildren<Transform>(true))
            if (t.name.StartsWith("Avoid_")) avoid.Add(t);
        ready = armL != null && armR != null;
        if (!ready) Debug.LogWarning("GOIArmIK: missing arm bones or GripPoint/GripAxis markers - is this the latest GOI_Girl.fbx?");
    }

    Arm MakeArm(string s)
    {
        var a = new Arm
        {
            side = s,
            shoulder = Find("Shoulder." + s), upper = Find("UpperArm." + s), lower = Find("LowerArm." + s),
            hand = Find("Hand." + s), gripPoint = Find("GripPoint." + s), gripAxis = Find("GripAxis." + s)
        };
        if (!a.shoulder || !a.upper || !a.lower || !a.hand || !a.gripPoint || !a.gripAxis) return null;
        a.shoulderRest = a.shoulder.localRotation; a.upperRest = a.upper.localRotation;
        a.lowerRest = a.lower.localRotation; a.handRest = a.hand.localRotation;
        // the fist's frame at rest, in the hand's local space: u1 = from wrist toward the fist, u2 = along the fist hole
        a.gripLocal = a.hand.InverseTransformPoint(a.gripPoint.position);
        Vector3 u2 = a.hand.InverseTransformDirection(a.gripAxis.position - a.gripPoint.position).normalized;
        Vector3 off = a.hand.InverseTransformDirection(a.gripPoint.position - a.hand.position);
        Vector3 u1 = Vector3.ProjectOnPlane(off, u2).normalized;
        a.handBasisInv = Quaternion.Inverse(Quaternion.LookRotation(u1, u2));
        return a;
    }

    void LateUpdate()
    {
        if (!ready || !controller || !controller.hammerHead || !controller.hammerHandleEnd) return;
        float L = controller.HandleLength;
        Vector3 pivot = controller.Pivot;
        Vector3 front = controller.FrontDir;
        Vector3 head = controller.hammerHead.position;
        Vector3 along = controller.hammerHandleEnd.position - head;
        Vector3 hd = along.normalized;

        // start every frame from the rest pose -> no drift, no flicker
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

        // where the bottom fist wants to be (end of the handle, but never below the pot rim)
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
        // 1) shoulder comes forward, more when the fist is on the other side of the body
        float sx = Mathf.Sign(a.upper.position.x - pivot.x);
        Vector3 wantGrip = head + along * tWant;
        float cross = Mathf.Clamp01((-(wantGrip.x - pivot.x) * sx + 0.06f * L) / (0.29f * L));
        float ang = shoulderReachForward * Mathf.Deg2Rad * (0.25f + 0.75f * cross);
        Vector3 tip = a.upper.position - a.shoulder.position;
        Vector3 newDir = (tip.normalized * Mathf.Cos(ang) + front * Mathf.Sin(ang)).normalized;
        a.shoulder.rotation = Quaternion.FromToRotation(tip, newDir) * a.shoulder.rotation;

        // 2) pick a spot on the handle this arm can actually reach (slide toward the shoulder if needed)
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

        // 3) fist orientation straight from the handle: hole along the handle, hand pointing from shoulder to grip
        Vector3 w1 = Vector3.ProjectOnPlane(grip - A, hd);
        if (w1.sqrMagnitude < 1e-8f) w1 = Vector3.Cross(hd, Vector3.forward);
        Quaternion handRot = Quaternion.LookRotation(w1.normalized, hd) * a.handBasisInv;

        // 4) wrist target = grip minus the fist offset in that orientation; solve the arm
        a.hand.rotation = handRot;
        Vector3 wristTarget = grip - (a.hand.TransformPoint(a.gripLocal) - a.hand.position);
        Vector3 outward = A - pivot; outward.z = 0f;
        Vector3 pole = A + outward.normalized * elbowsOut * L + front * elbowsForward * L + Vector3.down * elbowsDown * L;
        Solve(a.upper, a.lower, a.hand, wristTarget, pole);

        // 5) swing the elbow around the shoulder->wrist line to keep the arm out of the body
        if (avoidBody && avoid.Count > 0) AvoidBody(a, L);

        // 6) final fist orientation
        a.hand.rotation = handRot;
    }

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
            if ((c - shoulder).magnitude <= R + 0.035f * L) continue;    // ignore the spheres the shoulder sits in
            for (int i = 0; i < 5; i++) { float d = rU + R - ((A + (B - A) * (0.5f + i * 0.125f)) - c).magnitude; if (d > 0f) cost += d; }
            for (int i = 0; i < 6; i++) { float d = rF + R - ((B + (C - B) * (i / 5f)) - c).magnitude; if (d > 0f) cost += d; }
        }
        return cost;
    }

    /// Analytic two-bone IK in world space.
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

    Transform Find(string boneName)
    {
        foreach (var t in GetComponentsInChildren<Transform>(true)) if (t.name == boneName) return t;
        Debug.LogWarning($"GOIArmIK: couldn't find '{boneName}'");
        return null;
    }
}
