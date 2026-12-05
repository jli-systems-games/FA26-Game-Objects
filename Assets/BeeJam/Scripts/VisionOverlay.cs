using UnityEngine;

public class VisionOverlay : MonoBehaviour
{
    [SerializeField] bool showInVision = true;

    Renderer[] renderers;

    void Awake()
    {
        renderers = GetComponentsInChildren<Renderer>(true);
    }

    void Update()
    {
        bool show = (BeeVision.IsOn == showInVision);
        foreach (Renderer r in renderers) r.enabled = show;
    }
}