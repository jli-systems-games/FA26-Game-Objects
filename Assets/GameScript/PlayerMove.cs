using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    public float moveSpeed = 100f;

    private RectTransform player;

    void Start()
    {
        player = GetComponent<RectTransform>();
    }

    void Update()
    {
        float horizontalMove = Input.GetAxis("Horizontal");
        float verticalMove = Input.GetAxis("Vertical");

        Vector2 move = new Vector2(horizontalMove, verticalMove);

        player.anchoredPosition += move * moveSpeed * Time.deltaTime;
    }
}