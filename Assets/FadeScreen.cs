using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class FadeScreen : MonoBehaviour
{
    //THIS SCRIPT IS FOR ANYONE WHO WANTS TO CREATE A FADE IN/OUT SCREEN EFFECT. 
    //LINES ARE COMMENTED FOR YOU TO LEARN HOW TO DO THIS ON YOUR OWN!
  
    public enum FadeStates //I created an Enum to easily switch whether I want my screen to fade in or out.
    { 
        FadeIn,
        FadeOut
    }
    public FadeStates screenFade;

    private Image panelImgComponent; //References the 'Image' component of my UI Gameobject.

    public float colorAlpha;//Controls the transparency of my image. 0 = Transparent 1= Opaque.
    public float hideSpeed;// Controls how fast the screen will fade in/out.

    void Start()
    {
        panelImgComponent = GetComponent<Image>();//Automatically grabs a reference to the 'Image' component.
    }

    // Update is called once per frame
    void Update()
    {
        switch (screenFade)
        {
            case FadeStates.FadeIn:
                ShowScreen();
                break;
            case FadeStates.FadeOut:
                HideScreen();
                break;

        }
    }

    public void HideScreen() 
    {
        //We cannot directly change the transparency of our color through the 'Image' component. 
        //Instead we need to create a local 'Color' variable and reference the color property of our 'Image' component.
        Color panelColor = panelImgComponent.color;

        //Now we can change the alpha through the Lerp function within 'Mathf' (Math Functions).
        panelColor.a = Mathf.Lerp(panelColor.a, colorAlpha, hideSpeed * Time.deltaTime);
        panelImgComponent.color = panelColor;//Then reapply those changes back into our Image color property.
    }

    public void ShowScreen() 
    {
        Color panelColor = panelImgComponent.color;
        panelColor.a = Mathf.Lerp(panelColor.a, colorAlpha, hideSpeed * Time.deltaTime);
        panelImgComponent.color = panelColor;
    }

}
