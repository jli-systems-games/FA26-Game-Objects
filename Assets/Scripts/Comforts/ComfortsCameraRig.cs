using UnityEngine;

// Leans the camera a little toward the body during play, and at the ending moves and zooms
// so the whole drawing fits above the ending poem.
public class ComfortsCameraRig : MonoBehaviour
{
    [System.NonSerialized] public float zoom = 1f;

    ComfortsChapter c;
    Camera cam;
    float baseSize, z;
    Vector2 look = new Vector2(480f, 270f), endLook = new Vector2(480f, 270f);
    float endZoom = 1f;
    Vector3 basePos;

    public void Init(ComfortsChapter chapter)
    {
        c = chapter;
        cam = c.cam;
        baseSize = cam.orthographicSize;
        basePos = cam.transform.position;
        z = 1f;
    }

    public void FrameTraces(Rect b)
    {
        endZoom = Mathf.Clamp(Mathf.Min(ComfortsSpace.W * 0.84f / b.width, ComfortsSpace.H * 0.62f / b.height), 0.5f, 1.2f);
        endLook = new Vector2(b.center.x, b.center.y + ComfortsSpace.H * 0.09f / endZoom);
    }

    public void Tick(float dt)
    {
        ComfortsPhysics p = c.physics;
        int home = p.side;
        float near = home != 0 ? Mathf.Exp(-Mathf.Pow((p.x - home) / 0.5f, 2f)) : 0f;
        float lean = c.ending ? 0f : 1f;
        Vector2 body = c.player.px;
        look.x = ComfortsSpace.Follow(look.x, 480f + (body.x - 480f) * 0.06f * lean, 3f, dt);
        look.y = ComfortsSpace.Follow(look.y, 270f + (body.y - 270f) * 0.04f * lean, 3f, dt);
        z = ComfortsSpace.Follow(z, 1f + 0.04f * near * lean, 2f, dt);

        float blend = c.CamBlend;
        zoom = Mathf.Lerp(z, endZoom, blend);
        Vector2 at = Vector2.Lerp(look, endLook, blend);
        Vector3 world = ComfortsSpace.ToWorld(at);
        cam.transform.position = new Vector3(world.x, world.y, basePos.z);
        cam.orthographicSize = baseSize / zoom;
    }
}
