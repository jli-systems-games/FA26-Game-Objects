using UnityEngine;
public class SphereBehavior : MonoBehaviour
{
    public float minDeleteTime, maxDeleteTime;
    //Start is called once before the first execution of Update after the MonoBehavior is created
    void Start()
    {
        
    }
//Update is called once per frame
    void Update()
    {
       Destroy(gameObject, Random.Range(minDeleteTime, maxDeleteTime +1)); 
    }
}
