using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    public float damage = 15f;
    public float attackRange = 1.5f;
    public float attackCooldown = 0.5f;

    [SerializeField] private LayerMask enemyLayer; // призначається в Inspector

    private float lastAttackTime;

    void Update()
    {
        // Атака на пробіл
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            TryAttack();
        }
    }

    void TryAttack()
    {
        if (Time.time - lastAttackTime < attackCooldown) return;
        lastAttackTime = Time.time;

        // Знаходимо всіх ворогів у радіусі атаки
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, attackRange, enemyLayer);

        foreach (var hit in hits)
        {
            Health enemyHealth = hit.GetComponent<Health>();
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(damage);
                Debug.Log("Влучив у " + hit.name);
            }
        }
    }

    // Візуалізація радіусу атаки в редакторі
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}