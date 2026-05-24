using UnityEngine;

// Singleton що тримає одного гравця на всі сцени
public class PlayerPersistent : MonoBehaviour
{
    public static PlayerPersistent Instance { get; private set; }

    void Awake()
    {
        // Якщо вже є один екземпляр — знищуємо новий
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
}