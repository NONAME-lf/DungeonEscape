using UnityEngine;

public class Health : MonoBehaviour
{
    public float maxHP = 100f;
    public float currentHP;
    public float damageCooldown = 1f;

    [SerializeField] private Color shieldColor = Color.yellow;

    private bool _hasShield = false;
    public bool hasShield
    {
        get { return _hasShield; }
        set
        {
            _hasShield = value;
            UpdateVisual();
        }
    }

    private float lastDamageTime;
    private SpriteRenderer spriteRenderer;
    private Color originalColor;

    void Start()
    {
        // Якщо це гравець — беремо HP з GameState
        if (GetComponent<PlayerMovement>() != null)
        {
            currentHP = GameState.isFirstRoom ? maxHP : GameState.playerHP;
            GameState.isFirstRoom = false;
        }
        else
        {
            currentHP = maxHP;
        }

        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
            originalColor = spriteRenderer.color;
    }

    public void SaveToGameState()
    {
        GameState.playerHP = currentHP;
        GameState.hasShield = hasShield;
    }

    void UpdateVisual()
    {
        if (spriteRenderer == null) return;
        spriteRenderer.color = _hasShield ? shieldColor : originalColor;
    }

    public void TakeDamage(float damage)
    {
        if (Time.time - lastDamageTime < damageCooldown) return;

        if (hasShield)
        {
            hasShield = false;
            lastDamageTime = Time.time;
            Debug.Log(gameObject.name + " щит поглинув удар!");

            PlayerEffects effects = GetComponent<PlayerEffects>();
            if (effects != null)
                effects.RemoveEffect("Щит");

            return;
        }

        currentHP -= damage;
        lastDamageTime = Time.time;
        Debug.Log(gameObject.name + " HP: " + currentHP);

        if (currentHP <= 0)
            Die();
    }

    void Die()
    {
        Debug.Log(gameObject.name + " помер!");
        Destroy(gameObject);
    }
}