using UnityEngine;

public class MeleeWeapon : MonoBehaviour
{
    public float damage;

    void Start()
    {
        
    }

    void Update()
    {
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.tag == "Marble")
        {
            Marble marble = collision.collider.GetComponent<Marble>();
            marble.TakeDamage(damage);
        }
    }
}
