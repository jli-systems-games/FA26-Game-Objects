using UnityEngine;
using System.Collections;
using System.Collections.Generic;



public class FruitInfo : MonoBehaviour
{
    public int fruitIndex = 0;
    public int PointsWhenAnnihiliated = 1;
    public float FruitMass = 1.0f;

    private Rigidbody2D _rb;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();

        _rb.mass = FruitMass;
    }
    
}
