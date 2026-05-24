using UnityEngine;

public class HealthPotion : Item
{
    public float healAmount = 30f;

    void Awake()
    {
        itemName = "Зілля HP";
    }

    protected override void ApplyEffect(GameObject player)
    {
        Health health = player.GetComponent<Health>();
        if (health != null)
        {
            health.currentHP += healAmount;
            // Обмежуємо щоб не перевищувало maxHP
            if (health.currentHP > health.maxHP)
                health.currentHP = health.maxHP;
            Debug.Log("Відновлено " + healAmount + " HP. Поточне: " + health.currentHP);
        }
    }
}