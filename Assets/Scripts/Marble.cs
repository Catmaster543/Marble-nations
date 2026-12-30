using System;
using Unity.Mathematics;
using UnityEngine;
using Random = UnityEngine.Random;

public class Marble : MonoBehaviour
{
    Rigidbody2D rb;
    SpriteRenderer spriteRenderer;

    [Header("Marble settings")]
    [SerializeField] float health;
    [SerializeField] float maxHealth;
    [SerializeField] float regenRate;
    public float damage;

    [Header("Live references")]
    public Army army;

    [Header("Settings")]
    public Color color;
    [SerializeField] float speedAcceleration;
    [SerializeField] float angleAcceleration;

    float clocker;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = new Vector2(Random.Range(-3f, 3f), Random.Range(-3f, 3f));
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.color = color;
    }

    void Update()
    {
        rb.linearVelocity += rb.linearVelocity.normalized * speedAcceleration * Time.deltaTime;
        rb.angularVelocity += math.sign(rb.angularVelocity) * angleAcceleration * Time.deltaTime;

        if (health <= 0)
        {
            Die();
        }

        clocker += Time.deltaTime;
        if (clocker >= 1)
        {
            if (health < maxHealth)
            {
                health += regenRate;
                clocker = 0;
            }
        }

        spriteRenderer.color = Color.Lerp(Color.black, color, 0.25f + 0.75f * health / maxHealth);
    }

    public void TakeDamage(float damage)
    {
        Debug.Log($"Taking damage! {gameObject.name}");
        health -= damage;
    }

    void Die()
    {
        army.marbles.Remove(this);
        Destroy(gameObject);
    }
}
