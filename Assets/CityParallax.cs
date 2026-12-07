using System;
using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(100)]
public class CityParallax : MonoBehaviour
{
    [Header("Scene references")]
    [SerializeField] private Camera targetCamera;
    [SerializeField] private GameObject[] environmentRoots = new GameObject[3];

    [Header("Camera follow: 0 = fixed in world, 1 = follows camera")]
    [SerializeField, Range(0f, 1f)] private float layer1Follow = 0.95f;
    [SerializeField, Range(0f, 1f)] private float layer2Follow = 0.8f;
    [SerializeField, Range(0f, 1f)] private float layer3Follow = 0.55f;
    [SerializeField, Range(0f, 1f)] private float layer4Follow = 0.25f;
    [SerializeField, Range(0f, 1f)] private float layer5Follow = 0f;
    [SerializeField, Range(0f, 1f)] private float layer6Follow = 0f;

    [Header("Check during Play mode")]
    [SerializeField] private int controlledSprites;

    private sealed class LayerSprite
    {
        public Transform target;
        public float initialX;
        public int layer;
    }

    private readonly List<LayerSprite> layers = new List<LayerSprite>();
    private float initialCameraX;

    private void Start()
    {
        if (targetCamera == null)
            targetCamera = Camera.main;

        if (targetCamera == null)
        {
            Debug.LogError("Assign Main Camera to CityParallax.", this);
            enabled = false;
            return;
        }

        initialCameraX = targetCamera.transform.position.x;
        var added = new HashSet<Transform>();

        if (environmentRoots != null)
        {
            foreach (GameObject root in environmentRoots)
            {
                if (root == null)
                    continue;

                foreach (SpriteRenderer renderer in root.GetComponentsInChildren<SpriteRenderer>(true))
                {
                    if (renderer.sprite == null)
                        continue;

                    int layer = ReadLayerNumber(renderer.sprite.name);
                    if (layer < 1 || layer > 6 || !added.Add(renderer.transform))
                        continue;

                    layers.Add(new LayerSprite
                    {
                        target = renderer.transform,
                        initialX = renderer.transform.position.x,
                        layer = layer
                    });
                }
            }
        }

        controlledSprites = layers.Count;
        if (controlledSprites == 0)
            Debug.LogWarning("No Pixel City layer sprites found. Assign the complete Day, Sunset and Night parents and retain the original layer sprite names.", this);
    }

    private void LateUpdate()
    {
        if (targetCamera == null)
            return;

        float cameraMovement = targetCamera.transform.position.x - initialCameraX;
        foreach (LayerSprite layer in layers)
        {
            if (layer.target == null)
                continue;

            Vector3 position = layer.target.position;
            position.x = layer.initialX + cameraMovement * GetFollow(layer.layer);
            layer.target.position = position;
        }
    }

    private float GetFollow(int layer)
    {
        switch (layer)
        {
            case 1: return layer1Follow;
            case 2: return layer2Follow;
            case 3: return layer3Follow;
            case 4: return layer4Follow;
            case 5: return layer5Follow;
            case 6: return layer6Follow;
            default: return 0f;
        }
    }

    private static int ReadLayerNumber(string spriteName)
    {
        int index = spriteName.LastIndexOf("layer", StringComparison.OrdinalIgnoreCase);
        if (index < 0)
            return 0;

        index += 5;
        while (index < spriteName.Length && (spriteName[index] == '_' || spriteName[index] == '-' || spriteName[index] == ' '))
            index++;

        int number = 0;
        while (index < spriteName.Length && spriteName[index] >= '0' && spriteName[index] <= '9')
        {
            number = number * 10 + spriteName[index] - '0';
            index++;
            if (number > 6)
                return 0;
        }

        return number;
    }
}
