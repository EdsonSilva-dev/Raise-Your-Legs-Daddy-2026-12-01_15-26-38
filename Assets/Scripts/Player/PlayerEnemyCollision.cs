
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerEnemyCollision : MonoBehaviour
{
    [Header("Stomp Settings")]
    [SerializeField] private float bounceForce = 7f;

    private Rigidbody2D rb;
    private PlayerDeath playerDeath;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerDeath = GetComponent<PlayerDeath>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        TrashCanEnemy enemy =
            collision.collider.GetComponentInParent<TrashCanEnemy>();

        // Ignore collisions with other objects.
        if (enemy == null)
            return;

        bool landedOnTop = false;

        // Check the collision direction.
        for (int i = 0; i < collision.contactCount; i++)
        {
            ContactPoint2D contact = collision.GetContact(i);

            if (contact.normal.y > 0.6f)
            {
                landedOnTop = true;
                break;
            }
        }

        // Defeat only if the lid is open.
        if (landedOnTop && enemy.IsVulnerable)
        {
            enemy.Defeat();

            // Bounce the player upwards.
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                bounceForce
            );
        }
        else
        {
            // Wrong contact or closed lid.
            if (playerDeath != null)
            {
                playerDeath.Die();
            }
        }
    }
}
