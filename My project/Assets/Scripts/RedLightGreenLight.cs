using System.Collections;
using UnityEngine;

public class RedLightGreenLight : MonoBehaviour
{
    public Transform player;
    public Transform startPoint;
    public CanvasGroup redPanel;          
    // public MonoBehaviour playerMoveScript;

    //random timing fot red light green light
    public Vector2 greenDuration = new Vector2(2f, 5f);
    public Vector2 redDuration = new Vector2(2f, 4f);
    public float graceTime = 0.3f;

    [Header("Look&Detection")]
    [Range(0f, 1f)] public float redAlpha = 0.35f;
    public float moveSpeedThreshold = 0.1f; 

    public bool IsGreen { get; private set; } = true;

    bool running = true;
    Vector3 lastPos;
    float graceTimer;

    void Start()
    {
        lastPos = player.position;
        SetLight(true);
        StartCoroutine(LightLoop());
    }

    IEnumerator LightLoop()
    {
        while (running)
        {
            SetLight(true);
            yield return new WaitForSeconds(Random.Range(greenDuration.x, greenDuration.y));
            SetLight(false);
            yield return new WaitForSeconds(Random.Range(redDuration.x, redDuration.y));
        }
    }

    void SetLight(bool green)
    {
        IsGreen = green;
        graceTimer = green ? 0f : graceTime;
        if (redPanel != null) redPanel.alpha = green ? 0f : redAlpha;
    }

    void Update()
    {
        if (!running) return;

        float speed = (player.position - lastPos).magnitude / Mathf.Max(Time.deltaTime, 0.0001f);
        lastPos = player.position;

        if (IsGreen) return;

        if (graceTimer > 0f)
        {
            graceTimer -= Time.deltaTime;
            return;
        }

        if (speed > moveSpeedThreshold)
            SendToStart();
    }

    void SendToStart()
    {
        var cc = player.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;   

        player.position = startPoint.position;
        player.rotation = startPoint.rotation;

        if (cc != null) cc.enabled = true;

        var rb = player.GetComponent<Rigidbody>();
        if (rb != null)
        {
#if UNITY_6000_0_OR_NEWER
            rb.linearVelocity = Vector3.zero;
#else
            rb.velocity = Vector3.zero;
#endif
            rb.angularVelocity = Vector3.zero;
        }

        lastPos = player.position; // so teleporting is not a movement
    }

    public void StopGame()
    {
        running = false;
        StopAllCoroutines();
        if (redPanel != null) redPanel.alpha = 0f;
        // if (playerMoveScript != null) playerMoveScript.enabled = false;
    }
}