
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Collider2D))]
public class LevelExitPortal : MonoBehaviour
{
    [Header("Next Level Scenes")]
    [SerializeField]
    private string goodDreamScene =
        "Level2_GoodDream";

    [SerializeField]
    private string nightmareScene =
        "Level2_Nightmare";

    private bool isLoading = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isLoading)
            return;

        PotionInventory inventory =
            other.GetComponentInParent<PotionInventory>();

        if (inventory == null)
            return;

        isLoading = true;

        string nextScene = inventory.HasPotion
            ? goodDreamScene
            : nightmareScene;

        Debug.Log("Loading: " + nextScene);

        SceneManager.LoadScene(nextScene);
    }
}
