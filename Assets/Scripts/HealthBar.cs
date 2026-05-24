using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private Health playerHealth;
    [SerializeField] private Image fillImage;

    private float maxHP;

    void Start()
    {
        if (playerHealth != null)
            maxHP = playerHealth.maxHP;
    }

    void Update()
    {
        if (playerHealth != null)
            fillImage.fillAmount = playerHealth.currentHP / maxHP;
        else
            fillImage.fillAmount = 0;
    }
}