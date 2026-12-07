using UnityEngine;

public class RaycastScript : MonoBehaviour
{
   public TMP_Text displayText;
    void Start()
    {
        displayText = GameObject.Find("DisplayText").GetComponent<TMP_Text>();
        
    }

   
    void Update()
    {
        Ray sphereRay = new Ray(transform.position, transform.forward);
        RaycastHit raycastHit;
        if(Physics.Raycast(sphereRay, out raycastHit, Mathf.Infinity))
        {
            print("You have hit the " + raycastHit.collider.name);
            displayText.text = raycastHit.collider.name;
        }

    
        xMove = Input.GetAxis("Horizontal") * moveSpeed * Time.deltaTime;
        yMove = Input.GetAxis("Vertical") * moveSpeed * Time.deltaTime;
    }
}
