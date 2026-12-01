using UnityEngine;
 
public class SignScript : MonoBehaviour
{
   public GameObject instructionsUI;
   public bool instructionsOn = false;
   // Start is called once before the first execution of Update after the MonoBehaviour is created
   void Start()
   {
      
   }


   // Update is called once per frame
   void Update()
   {
      
   }
   
   public void OnTriggerEnter(Collider other)
   {
       // If a gameobject tagged "Player" enters the book Trigger, it will toggle on the toggleUI boolean.
       Debug.Log("You have enetered the Sign trigger");


       if (other.gameObject.tag == "Sign")
       {
           Debug.Log("Player has entered Sign trigger");
           if (Input.GetKeyUp(KeyCode.E))
       {
                if (instructionsOn = false)
            {
                    Debug.Log("Turn off the UI");
                    instructionsUI.SetActive(true);
                    instructionsOn = true;			
            }
                else if (instructionsOn == false)
                    {
                        Debug.Log("Turn on the UI");
                        instructionsUI.SetActive(false);
                        instructionsOn = false;
                    }
        }
       }
   }
}
   





