
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Collider2D))]
public class EndLevelPortal : MonoBehaviour
{
    [Header("Next Scene")]
    [SerializeField] private string nextSceneName = "WinScreen";

    [Header("Requirements")]
    [SerializeField] private bool requiresPotion = true;

    private bool isLoading = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isLoading)
            return;

        PlayerMovement player =
            other.GetComponentInParent<PlayerMovement>();

        if (player == null)
            return;

        PotionInventory inventory =
            player.GetComponent<PotionInventory>();

        if (requiresPotion &&
            (inventory == null || !inventory.HasPotion))
        {
            Debug.Log("Portal locked: collect the potion first!");
            return;
        }

        isLoading = true;

        Debug.Log("Potion requirement met. Loading WinScreen!");

        SceneManager.LoadScene(nextSceneName);
    }
}
