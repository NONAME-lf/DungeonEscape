using UnityEngine;
using TMPro;
using System.Text;

public class EffectsUI : MonoBehaviour
{
    [SerializeField] private PlayerEffects playerEffects;
    [SerializeField] private TextMeshProUGUI effectsText;

    void Start()
    {
        if (playerEffects != null)
        {
            playerEffects.OnEffectsChanged += UpdateUI;
            UpdateUI();
        }
    }

    void OnDestroy()
    {
        if (playerEffects != null)
            playerEffects.OnEffectsChanged -= UpdateUI;
    }

    void Update()
    {
        // Оновлюємо щосекунди щоб таймер плив
        UpdateUI();
    }

    void UpdateUI()
    {
        if (effectsText == null || playerEffects == null) return;

        var effects = playerEffects.GetActiveEffects();
        if (effects.Count == 0)
        {
            effectsText.text = "";
            return;
        }

        StringBuilder sb = new StringBuilder();
        foreach (var pair in effects)
        {
            if (pair.Value < 0)
                sb.AppendLine(pair.Key + ": активний");
            else
            {
                float remaining = pair.Value - Time.time;
                if (remaining > 0)
                    sb.AppendLine(pair.Key + ": " + remaining.ToString("F1") + " сек");
            }
        }
        effectsText.text = sb.ToString();
    }
}