using UnityEngine;

public class Shield : Item
{
    void Awake()
    {
        itemName = "Щит";
    }

    protected override void ApplyEffect(GameObject player)
    {
        Health health = player.GetComponent<Health>();
        if (health != null)
            health.hasShield = true;

        PlayerEffects effects = player.GetComponent<PlayerEffects>();
        if (effects != null)
            effects.AddEffect("Щит", -1f); // без таймера, до удару
    }
}