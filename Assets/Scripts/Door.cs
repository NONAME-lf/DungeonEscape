using UnityEngine;
using UnityEngine.SceneManagement;

public class Door : MonoBehaviour
{
    [SerializeField] private string nextSceneName;
    [SerializeField] private EnemySpawner spawner;
    [SerializeField] private SpriteRenderer doorVisual;

    private bool isOpen = false;

    void Start()
    {
        SetClosed();
        if (spawner != null)
            spawner.OnWaveCompleted += OpenDoor;
    }

    void OnDestroy()
    {
        if (spawner != null)
            spawner.OnWaveCompleted -= OpenDoor;
    }

    void SetClosed()
    {
        isOpen = false;
        if (doorVisual != null)
            doorVisual.color = Color.gray;
    }

    void OpenDoor()
    {
        isOpen = true;
        if (doorVisual != null)
            doorVisual.color = Color.green;
        Debug.Log("Двері відчинились!");
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!isOpen) return;
        if (other.GetComponent<PlayerMovement>() == null) return;

        // Зберігаємо стан гравця перед переходом
        Health health = other.GetComponent<Health>();
        if (health != null)
            health.SaveToGameState();

        Debug.Log("Переходимо в: " + nextSceneName);
        SceneManager.LoadScene(nextSceneName);
    }
}