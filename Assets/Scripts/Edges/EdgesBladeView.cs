using UnityEngine;

public class EdgesBladeView : MonoBehaviour
{
    public SpriteRenderer blade;
    public float bladePixelLength = 1000f;

    public Vector2 StartTip { get; private set; }

    public void Init()
    {
        StartTip = EdgesSpace.ToPx(blade.transform.position);
        float worldLength = bladePixelLength / blade.sprite.pixelsPerUnit * Mathf.Abs(blade.transform.lossyScale.x);
        EdgesBlade.Length = worldLength / EdgesSpace.Unit;
        EdgesBlade.Half = EdgesBlade.Length * 0.152f;
    }

    public void Draw(Vector2 tip, float ang, Color32 ink)
    {
        Vector3 p = EdgesSpace.ToWorld(tip.x, tip.y);
        p.z = blade.transform.position.z;
        blade.transform.position = p;
        blade.transform.rotation = Quaternion.Euler(0f, 0f, -ang * Mathf.Rad2Deg);
        blade.color = ink;
    }
}