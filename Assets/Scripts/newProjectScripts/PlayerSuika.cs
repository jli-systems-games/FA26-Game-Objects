using UnityEngine;

public class PlayerSuika : MonoBehaviour
{
    public float speed;

    public GameObject spritePrefab;
    public Transform sphereSpawn;

    // Update is called once per frame
    void Update()
    {

        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) 
        {
            transform.position += new Vector3(-speed, 0, 0) * Time.deltaTime;
        }

        else if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) 
        {
            transform.position += new Vector3(speed, 0, 0) * Time.deltaTime;
        }


        //spawn object
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Instantiate(spritePrefab, sphereSpawn.position, sphereSpawn.rotation);
        }
        
    }
}
