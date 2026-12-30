using UnityEngine;

public class MeleeWeapon : MonoBehaviour
{
    public float damage;
    Marble marble;

    void Start()
    {
        marble = transform.parent.GetComponent<Marble>();
        UpdateDamage();
    }

    void Update()
    {
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.tag == "Marble" && collision.collider != marble.gameObject)
        {
            if (collision.collider.GetComponent<Marble>().army != marble.army)
            {
                UpdateDamage();
                Marble marble = collision.collider.GetComponent<Marble>();
                marble.TakeDamage(damage, this.marble);
            }
        }
    }

    void UpdateDamage()
    {
        damage = marble.damage;
    }
}
