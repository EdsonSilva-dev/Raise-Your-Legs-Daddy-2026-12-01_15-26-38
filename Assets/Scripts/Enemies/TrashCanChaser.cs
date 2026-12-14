
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class TrashCanChaser : MonoBehaviour
{
    [Header("Chase Settings")]
    [SerializeField] private Transform player;
    [SerializeField] private float moveSpeed = 1.5f;
    [SerializeField] private float detectionRange = 7f;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void FixedUpdate()
    {
        if (player == null)
            return;

        float distance = Vector2.Distance(
            transform.position,
            player.position
        );

        if (distance > detectionRange)
        {
            rb.linearVelocity = new Vector2(
                0f,
                rb.linearVelocity.y
            );
            return;
        }

        float direction = Mathf.Sign(
            player.position.x - transform.position.x
        );

        rb.linearVelocity = new Vector2(
            direction * moveSpeed,
            rb.linearVelocity.y
        );

        if (spriteRenderer != null)
        {
            spriteRenderer.flipX = direction < 0f;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        PlayerDeath playerDeath =
            collision.collider.GetComponentInParent<PlayerDeath>();

        if (playerDeath != null)
        {
            playerDeath.Die();
        }
    }
}
