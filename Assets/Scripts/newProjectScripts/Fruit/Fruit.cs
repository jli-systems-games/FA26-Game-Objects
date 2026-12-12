using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Fruit : MonoBehaviour
{
    public int fruitIndex = 0;
    public int PointsWhenAnnihiliated = 1;
    public float FruitMass = 1.0f;

    public GameObject nextFruit;

    private Rigidbody2D _rb;
    private bool hasMerged = false;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();

        if (_rb != null)
        {
            _rb.mass = FruitMass;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {

        Debug.Log("Fruit collision detected!");
        Fruit otherFruit = collision.gameObject.GetComponent<Fruit>();

        if (otherFruit == null)
            return;

        if (fruitIndex != otherFruit.fruitIndex)
            return;

        if (hasMerged || otherFruit.hasMerged)
            return;

        if (nextFruit == null)
            return;

        hasMerged = true;
        otherFruit.hasMerged = true;

        Vector3 spawnPosition =
            (transform.position + otherFruit.transform.position) / 2f;

        Instantiate(nextFruit, spawnPosition, Quaternion.identity);

        Destroy(otherFruit.gameObject);
        Destroy(gameObject);
    }
}
