using System;
using System.Xml.XPath;
using TMPro;
using Unity.Mathematics;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;
using Random = UnityEngine.Random;

public class Marble : MonoBehaviour
{
    public Rigidbody2D rb;
    SpriteRenderer spriteRenderer;

    [Header("References")]
    [SerializeField] TextMeshProUGUI levelText;

    [Header("Marble")]
    [SerializeField] float health;
    [SerializeField] float maxHealth;
    [SerializeField] float regenRate;
    public float damage;
    public float xp;
    public float xpNeeded;
    public int level;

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
        levelText.gameObject.SetActive(false);
    }

    void Update()
    {
        rb.linearVelocity += rb.linearVelocity.normalized * speedAcceleration * Time.deltaTime;
        rb.angularVelocity += math.sign(rb.angularVelocity) * angleAcceleration * Time.deltaTime;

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

        if (xp >= xpNeeded)
        {
            LevelUp();
            if (level == 1)
            {
                levelText.gameObject.SetActive(true);
            }
        }
    }

    public void TakeDamage(float damage, Marble marble)
    {
        health -= damage;
        if (health <= 0)
        {
            marble.xp += 10 + (10 * 1.2f * level);
            Die();
        }
    }

    public void Spawn()
    {
        gameObject.SetActive(true);
        rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = new Vector2(Random.Range(-3f, 3f), Random.Range(-3f, 3f));
    }
    
    void LevelUp()
    {
        if (level % 3 == 0)
        {
            regenRate *= 1.35f;
        }
        xp -= xpNeeded;
        xpNeeded *= 1.5f;
        level++;
        maxHealth *= 1.2f;
        health = maxHealth;
        damage *= 1.2f;
        speedAcceleration *= 1.1f;
        angleAcceleration *= 1.1f;
        levelText.text = level.ToString();
    }

    void Die()
    {
        army.marbles.Remove(this);
        Destroy(gameObject);
    }
}
