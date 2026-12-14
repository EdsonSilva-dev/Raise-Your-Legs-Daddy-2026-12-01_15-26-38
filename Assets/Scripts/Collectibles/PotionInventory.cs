
using UnityEngine;

public class PotionInventory : MonoBehaviour
{
    [Header("Potion Audio")]
    [SerializeField] private AudioClip potionPickupSound;
    [SerializeField] private AudioSource audioSource;

    public bool HasPotion { get; private set; }

    public void CollectPotion()
    {
        if (HasPotion)
            return;

        HasPotion = true;

        Debug.Log("Sleeping Potion collected!");

        // Play the pickup sound.
        if (audioSource != null && potionPickupSound != null)
        {
            audioSource.PlayOneShot(potionPickupSound);
        }
    }
}
