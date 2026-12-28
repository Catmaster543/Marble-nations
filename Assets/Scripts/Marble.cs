using System;
using Unity.Mathematics;
using UnityEngine;
using Random = UnityEngine.Random;

public class Marble : MonoBehaviour
{
    Rigidbody2D rb;

    [Header("Settings")]
    [SerializeField] float speedAcceleration;
    [SerializeField] float angleAcceleration;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = new Vector2(Random.Range(-3f, 3f), Random.Range(-3f, 3f));
    }

    void Update()
    {
        rb.linearVelocity += rb.linearVelocity.normalized * speedAcceleration * Time.deltaTime;
        rb.angularVelocity += math.sign(rb.angularVelocity) * angleAcceleration * Time.deltaTime;
    }

}
