using UnityEngine;
using System;
using System.Collections.Generic;

public class PlayerEffects : MonoBehaviour
{
    // Активні ефекти: ключ — назва, значення — час закінчення (-1 = безстроково)
    private Dictionary<string, float> activeEffects = new Dictionary<string, float>();

    public event Action OnEffectsChanged;

    public void AddEffect(string effectName, float duration)
    {
        // duration = -1 → ефект без таймера (наприклад щит до удару)
        if (duration < 0)
            activeEffects[effectName] = -1f;
        else
            activeEffects[effectName] = Time.time + duration;

        OnEffectsChanged?.Invoke();
    }

    public void RemoveEffect(string effectName)
    {
        if (activeEffects.ContainsKey(effectName))
        {
            activeEffects.Remove(effectName);
            OnEffectsChanged?.Invoke();
        }
    }

    void Update()
    {
        // Прибираємо ефекти у яких закінчився час
        List<string> expired = new List<string>();
        foreach (var pair in activeEffects)
        {
            if (pair.Value > 0 && Time.time >= pair.Value)
                expired.Add(pair.Key);
        }

        foreach (var name in expired)
            RemoveEffect(name);
    }

    // Повертає словник для UI
    public Dictionary<string, float> GetActiveEffects()
    {
        return activeEffects;
    }
}