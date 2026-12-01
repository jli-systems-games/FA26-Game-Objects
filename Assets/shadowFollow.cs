
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using TMPro;

public class ShadowFollow : MonoBehaviour
{
    public Transform player;
    public float speed = 2f;

    public float speedIncrease = 0.2f;
    public float maxSpeed = 8f;

    public Volume volume;
    public float shadowRange = 30f;
    public float maxDarkness = 0.5f;

    public TMP_Text timerText;

    NavMeshAgent agent;
    Vignette vignette;

    float timer = 0f;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.speed = speed;

        volume.profile.TryGet(out vignette);
    }

    void Update()
    {
        // TIMER
        timer += Time.deltaTime;

        int minutes = Mathf.FloorToInt(timer / 60);
        int seconds = Mathf.FloorToInt(timer % 60);

        timerText.text = "Time: " +
            minutes.ToString("00") + ":" +
            seconds.ToString("00");

        // SHADOW GETS FASTER
        float currentSpeed = speed + timer * speedIncrease;
        currentSpeed = Mathf.Min(currentSpeed, maxSpeed);

        agent.speed = currentSpeed;

        // FOLLOW PLAYER
        if (player != null && agent.isOnNavMesh)
        {
            agent.SetDestination(player.position);
        }

        // VIGNETTE DARKNESS
        if (player != null && vignette != null)
        {
            float distance = Vector3.Distance(
                player.position,
                transform.position
            );

            float closeness = 1f - Mathf.Clamp01(
                distance / shadowRange
            );

            vignette.intensity.value =
                closeness * maxDarkness;
        }
    }

    public void ResetGame()
    {
        timer = 0f;

        agent.speed = speed;

        if (vignette != null)
        {
            vignette.intensity.value = 0f;
        }

        if (agent.isOnNavMesh)
        {
            agent.ResetPath();
        }
    }
}
