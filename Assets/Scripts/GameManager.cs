using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameObject spawnPoint;
    public GameObject startMenu;
    public GameObject Player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void startGame()
    {
        startMenu.SetActive(false);
        Player.transform.position = spawnPoint.transform.position;
        PlayerMovement playerMoveScript = Player.GetComponent<PlayerMovement>();
        playerMoveScript.canMove = true;
    }

    public void GameRestart()
    {
         PlayerMovement playerMoveScript = Player.GetComponent<PlayerMovement>();
        playerMoveScript.canMove = false;
        startMenu.SetActive(true);
        Player.transform.position = spawnPoint.transform.position; 
    }
}
