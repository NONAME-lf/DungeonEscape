using UnityEngine;
using System.Collections;

public class SpeedBoost : Item
{
    public float speedMultiplier = 1.5f;
    public float duration = 5f;

    void Awake()
    {
        itemName = "Прискорення";
    }

    protected override void ApplyEffect(GameObject player)
    {
        PlayerMovement movement = player.GetComponent<PlayerMovement>();
        PlayerEffects effects = player.GetComponent<PlayerEffects>();

        if (movement != null)
            movement.StartCoroutine(BoostRoutine(movement, effects));
    }

    IEnumerator BoostRoutine(PlayerMovement movement, PlayerEffects effects)
    {
        float original = movement.moveSpeed;
        movement.moveSpeed *= speedMultiplier;

        if (effects != null)
            effects.AddEffect("Прискорення", duration);

        yield return new WaitForSeconds(duration);
        movement.moveSpeed = original;
    }
}