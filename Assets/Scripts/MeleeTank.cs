using UnityEngine;

public class MeleeTank : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 1.5f;
    public float detectionRange = 8f;

    [Header("Contact Damage")]
    public int damage = 15;
    public float damageCooldown = 1f;   // Seconds between hits

    private float damageTimer = 0f;
    private bool playerInContact = false;

    private Rigidbody2D rb;
    private Transform player;
    private PlayerHP playerHP;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        FindPlayer();
    }

    void FindPlayer()
    {
        GameObject playerObj = GameObject.FindWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
            playerHP = playerObj.GetComponent<PlayerHP>();
        }
        else
            Debug.LogWarning("MeleeTank: No Player found!");
    }

    void Update()
    {
        if (player == null)
        {
            FindPlayer();
            return;
        }

        float distanceToPlayer = Vector2.Distance(
            transform.position, player.position);

        // Chase player within detection range
        if (distanceToPlayer <= detectionRange)
            MoveTowardsPlayer();
        else
            rb.linearVelocity = Vector2.zero;

        // Handle contact damage cooldown
        if (playerInContact)
        {
            damageTimer += Time.deltaTime;
            if (damageTimer >= damageCooldown)
            {
                DealDamage();
                damageTimer = 0f;
            }
        }
    }

    void MoveTowardsPlayer()
    {
        Vector2 direction = (player.position -
            transform.position).normalized;
        rb.linearVelocity = direction * moveSpeed;
    }

    void DealDamage()
    {
        if (playerHP != null)
        {
            playerHP.TakeDamage(damage);
            Debug.Log("MeleeTank hit player for " +
                damage + " damage!");
        }
    }

    // Player enters contact
    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            playerInContact = true;
            damageTimer = damageCooldown; // Deal damage immediately on first contact
            Debug.Log("MeleeTank: Player contact started!");
        }
    }

    // Player stays in contact
    void OnCollisionStay2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player"))
            playerInContact = true;
    }

    // Player leaves contact
    void OnCollisionExit2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            playerInContact = false;
            damageTimer = 0f;
            Debug.Log("MeleeTank: Player contact ended!");
        }
    }

    void OnDrawGizmosSelected()
    {
        // Detection range in yellow
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
    }
}