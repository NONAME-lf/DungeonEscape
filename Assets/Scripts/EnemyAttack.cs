using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    public float damage = 10f;

    void OnCollisionStay2D(Collision2D collision)
    {
        // Перевіряємо чи в об'єкта є компонент Health
        Health health = collision.gameObject.GetComponent<Health>();
        if (health != null && collision.gameObject.GetComponent<PlayerMovement>() != null)
        {
            health.TakeDamage(damage);
        }
    }
}