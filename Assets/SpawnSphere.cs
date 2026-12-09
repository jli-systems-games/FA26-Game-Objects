using UnityEngine;
using System.Collections.Generic;


public class SpawnSphere : MonoBehaviour
{
    public List<GameObject> spherePrefabs;

    public float spawnNumber; //Determine how many objects (spheres) will be spawned
    public List<GameObject> sphereSpawnlist; //List of the different locations objects (spheres) will spawn at.

      void Start()
    {
        for ( int i = 0; i < spawnNumber; i++) //So long i is at least less than the spawnNumber, it will keep spawning objects (spheres)
        {
            sphereSpawnlist.Add(spherePrefabs[Random.Range(0, spherePrefabs.Count)]);

        }
    }

  
    void Update()
    {
        if(Input.GetKeyUp(KeyCode.Space))
        {
            SpawnSpheres();
        }
    }

    public void SpawnSpheres()
    {
        foreach(GameObject spherePrefab in sphereSpawnlist)
        {
            GameObject currentSphere = spherePrefab;
        
            float xPos = 10;
            float yPos = 10;
            float zPos = 10;

            Instantiate(currentSphere, new Vector3(Random.Range(-xPos, xPos), Random.Range(-yPos, yPos), Random.Range(-zPos, zPos)), Quaternion.identity);

        }
    }
    }
