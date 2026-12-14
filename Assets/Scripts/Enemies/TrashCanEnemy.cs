
using UnityEngine;

public class TrashCanEnemy : MonoBehaviour
{
    // Indicates whether the player can defeat this enemy.
    public bool IsVulnerable { get; private set; }

    private bool isDefeated = false;

    private void Awake()
    {
        // The enemy always starts closed.
        IsVulnerable = false;
    }

    // Called by the animation at frame 5.
    public void OpenLid()
    {
        if (isDefeated)
            return;

        IsVulnerable = true;

        Debug.Log("Trash Can is vulnerable!");
    }

    // Called by the animation at frame 1.
    public void CloseLid()
    {
        IsVulnerable = false;

        Debug.Log("Trash Can is closed!");
    }

    // Called when the player successfully stomps.
    public void Defeat()
    {
        if (isDefeated)
            return;

        isDefeated = true;

        Debug.Log("Trash Can defeated!");

        Destroy(gameObject);
    }
}
