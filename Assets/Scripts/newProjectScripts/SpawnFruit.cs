using UnityEngine;

public class SpawnFruit : MonoBehaviour
{
    public GameObject spritePrefab;
    public Transform sphereSpawn;



    // Update is called once per frame
    void Update()
    {
       //spawn object
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Instantiate(spritePrefab, sphereSpawn.position, sphereSpawn.rotation);
            Debug.Log("Spawned a fruit at: " + sphereSpawn.position);
        }
    }
}
