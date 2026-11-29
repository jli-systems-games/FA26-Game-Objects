using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject Settings; //make a canvas for settings call here
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject MainMenuCanvas;
    public bool MainMenuOn;
    public GameObject MainCanvas;


    void Start()
    {
        Settings = GameObject.Find("Settings");
        MainMenuOn = false;
    }

    // Update is called once per frame
    void Update()
    {
      

    }
    public void openMainMemu() //use on the main menu button you've added
    {
        if (MainMenuOn == false)
        {
            Debug.Log("canvasOn");
            MainMenuCanvas.SetActive(true);
            MainMenuOn = true;
            MainCanvas.SetActive(false);
        }
        else
        {
            Debug.Log("canvasOff");
            MainCanvas.SetActive(true);
            MainMenuCanvas.SetActive(false);
            MainMenuOn = false;
        }
    }
    public void QuitButton() //use on the quit button you've added
    {
        Application.Quit();
#if UNITY_EDITOR
        // This stops play mode if you are running inside the Unity Editor
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    public void RestartButton() //Use on restart button
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

    }

    public void SettingsButton() //use on setting button to open settings canvas
    {
        Settings.SetActive(true);

    }
    //scriptimfindingvar = GameObject.Find("Object its in").GetComponent<nameofscript>();

}
