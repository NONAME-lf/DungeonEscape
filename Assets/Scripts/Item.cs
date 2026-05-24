using UnityEngine;

public abstract class Item : MonoBehaviour
{
    public string itemName = "Item";

    protected abstract void ApplyEffect(GameObject player);

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlayerMovement>() != null)
        {
            Debug.Log("Гравець підібрав: " + itemName);
            ApplyEffect(other.gameObject);
            Destroy(gameObject);
        }
    }
}