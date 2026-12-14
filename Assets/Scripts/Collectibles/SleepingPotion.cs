
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class SleepingPotion : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        PotionInventory inventory =
            other.GetComponentInParent<PotionInventory>();

        if (inventory == null)
            return;

        inventory.CollectPotion();

        // Remove the potion after collection.
        Destroy(gameObject);
    }
}
