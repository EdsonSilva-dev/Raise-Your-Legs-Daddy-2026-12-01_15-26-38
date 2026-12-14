
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class BeltCollectible : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        BeltInventory inventory =
            other.GetComponentInParent<BeltInventory>();

        if (inventory == null)
            return;

        if (inventory.HasBelt)
            return;

        inventory.CollectBelt();

        Destroy(gameObject);
    }
}
