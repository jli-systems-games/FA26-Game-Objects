using UnityEngine;

public class ItchSpot : MonoBehaviour
{
    [Header("Interaction")]

    public float scratchNeeded = 2f;

    [HideInInspector]
    public float scratchProgress = 0f;


    [Header("Growth Appearance")]

    public SpriteRenderer spriteRenderer;

    public Sprite[] growthSprites;

    public float minScaleMultiplier = 0.85f;
    public float maxScaleMultiplier = 1.15f;

    public float randomRotation = 15f;


    [Header("Pulse Animation")]

    public float pulseSpeed = 8f;
    public float pulseAmount = 0.15f;


    private Vector3 baseScale;
    private float pulsePhase;

    void Start()
    {

        if (spriteRenderer == null)
        {
            spriteRenderer =
                GetComponentInChildren<SpriteRenderer>();
        }

        float sizeMultiplier = 1f;

        if (spriteRenderer != null &&
            growthSprites != null &&
            growthSprites.Length > 0)
        {
            Sprite originalSprite = spriteRenderer.sprite;

            Sprite selectedSprite =
                growthSprites[
                    Random.Range(0, growthSprites.Length)
                ];

            if (selectedSprite != null)
            {
                if (originalSprite != null)
                {
                    float originalSize = Mathf.Max(
                        originalSprite.bounds.size.x,
                        originalSprite.bounds.size.y
                    );

                    float selectedSize = Mathf.Max(
                        selectedSprite.bounds.size.x,
                        selectedSprite.bounds.size.y
                    );

                    if (selectedSize > 0f)
                    {
                        sizeMultiplier =
                            originalSize / selectedSize;
                    }
                }

                spriteRenderer.sprite = selectedSprite;
            }
        }


        float randomScale = Random.Range(
            minScaleMultiplier,
            maxScaleMultiplier
        );

        baseScale =
            transform.localScale *
            sizeMultiplier *
            randomScale;

        transform.localScale = baseScale;


        transform.Rotate(
            0f,
            0f,
            Random.Range(-randomRotation, randomRotation)
        );


        pulsePhase = Random.Range(
            0f,
            Mathf.PI * 2f
        );
    }


    void Update()
    {
        float pulse =
            1f +
            Mathf.Sin(
                Time.time * pulseSpeed + pulsePhase
            ) * pulseAmount;

        transform.localScale = baseScale * pulse;
    }
}