using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;

public class DestroyIntro : MonoBehaviour
{

    public GameObject intro;
    public UnityEngine.UI.Button GoButton;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GoButton.onClick.AddListener(TaskOnClick);
    }

    void TaskOnClick()
    {
     
        //Debug.Log("Button Clicked");
        Destroy(intro);
       
    }
}
