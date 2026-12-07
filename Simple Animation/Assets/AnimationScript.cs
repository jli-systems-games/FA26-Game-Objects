using UnityEngine;

public class AnimationScript : MonoBehaviour
{
    public Animator cubeAnimator;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cubeAnimator = GetComponent<Animator>();//automatically grabs a reference to the gameobjects animator
    }

    // Update is called once per frame
    void Update()
    
    {
        if(Input.GetKeyUp(KeyCode.R))
        {
            if (cubeAnimator.GetInteger("CubeState") == 0)
                {
                    cubeAnimator.SetInteger("CubeState", 1);
                }
                else if (cubeAnimator.GetInteger("CubeState") == 1)
                {
                    cubeAnimator.SetInteger("CubeState", 0);
                }
        }
        
    }
}
