using UnityEngine;

public class Player : MonoBehaviour
{

    float health = 50.0f;

    public float Health
    {
        get { return health; }
    }

    void TakeDamage(int value)
    {
        health -= value;
        if (health <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        //EventManager.RunEnemyDieEvent();
        Destroy(this.gameObject);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            TakeDamage(20);
            Destroy(collision.gameObject);
        }
    }
}
