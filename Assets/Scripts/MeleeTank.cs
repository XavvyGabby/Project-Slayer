using UnityEngine;

public class MeleeTank : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 1.5f;
    public float detectionRange = 8f;

    [Header("Contact Damage")]
    public int damage = 15;
    public float damageCooldown = 1f;

    private float damageTimer = 0f;
    private bool playerInContact = false;

    private Rigidbody2D rb;
    private Transform player;
    private PlayerHP playerHP;
    private Animator characterAnimator;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        characterAnimator = GetComponentInChildren<Animator>();

        if (characterAnimator == null)
            Debug.LogWarning("MeleeTank: No Animator found!");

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
        if (player == null) { FindPlayer(); return; }

        float distanceToPlayer = Vector2.Distance(
            transform.position, player.position);

        if (distanceToPlayer <= detectionRange)
        {
            MoveTowardsPlayer();
            SetMoving(true);
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
            SetMoving(false);
        }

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

            // Trigger attack animation
            if (characterAnimator != null)
                characterAnimator.SetTrigger("Attack");

            Debug.Log("MeleeTank hit player for " +
                damage + " damage!");
        }
    }

    void SetMoving(bool moving)
    {
        if (characterAnimator != null)
            characterAnimator.SetBool("IsMoving", moving);
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            playerInContact = true;
            damageTimer = damageCooldown;
        }
    }

    void OnCollisionStay2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player"))
            playerInContact = true;
    }

    void OnCollisionExit2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            playerInContact = false;
            damageTimer = 0f;
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
    }
}