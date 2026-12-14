
using UnityEngine;

public class DragonflyEnemy : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private Camera gameCamera;

    [Header("Attack")]
    [SerializeField] private float attackSpeed = 8f;
    [SerializeField] private float exitMargin = 0.15f;

    private Vector2 attackDirection;
    private bool isAttacking;
    private bool hasEnteredView;

    private void Start()
    {
        if (gameCamera == null)
            gameCamera = Camera.main;
    }

    private void Update()
    {
        if (gameCamera == null)
            return;

        Vector3 screenPosition =
            gameCamera.WorldToViewportPoint(transform.position);

        if (!isAttacking)
        {
            // Wait until the enemy enters the right side.
            if (screenPosition.z > 0f &&
                screenPosition.x <= 0.95f &&
                screenPosition.x >= 0.5f &&
                screenPosition.y >= 0f &&
                screenPosition.y <= 1f)
            {
                StartAttack();
            }
        }
        else
        {
            transform.position +=
                (Vector3)(attackDirection * attackSpeed * Time.deltaTime);

            // Remove after passing beyond the left edge.
            if (hasEnteredView && screenPosition.x < -exitMargin)
            {
                Destroy(gameObject);
            }
        }
    }

    private void StartAttack()
    {
        if (player == null)
            return;

        Vector2 direction =
            (Vector2)player.position - (Vector2)transform.position;

        // Always travel towards the left side.
        if (direction.x >= -0.01f)
            direction = Vector2.left;

        attackDirection = direction.normalized;

        isAttacking = true;
        hasEnteredView = true;

        Debug.Log("Dragonfly attacking!");
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerDeath playerDeath =
            other.GetComponentInParent<PlayerDeath>();

        if (playerDeath != null && isAttacking)
        {
            playerDeath.Die();
        }
    }
}
