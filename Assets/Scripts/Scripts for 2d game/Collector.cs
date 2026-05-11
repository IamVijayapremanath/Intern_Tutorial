
using UnityEngine;

public class Collector : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Items"))
        {
            InventoryManager.instance.AddItem(other.gameObject.name);
            Destroy(other.gameObject);
        }
    }
}
