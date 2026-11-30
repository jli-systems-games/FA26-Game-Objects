using UnityEngine;

public class ButtonPanel : MonoBehaviour
{
    public GameManager gameManageScript;//References the Game manager script where all of our game functions will happen.
    public bool gameStarting = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Start()
    {
        gameManageScript = GameObject.Find("Game Manager").GetComponent<GameManager>();//Automatically finds the "Game Manager" object and referenfes the gamemanger script.
    }
    void Update()
    {
       
    }
    public void closePanel()
    {
        // if (UIopen == true)
        // {
        //     //closes the panel.
        
        // }

    }

    // Update is called once per frame
   public void openPanel()
    {
        // if(UIopen == false)
        // {
        //     //Opens the panel.
        // }
            
    }

    public void StartGame()//this function will communicatre to the manager that it's time to start the game. 
    {
        gameManageScript.startGame();
       // gameStarting = true;

    }
    public void StartCredits()
    {
        
    }
    public void ShowControls()
    {
        
    }
}
