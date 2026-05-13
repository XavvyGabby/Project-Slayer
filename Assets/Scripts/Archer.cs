using UnityEngine;

public class Archer : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 3f;
    public float stopDistance = 1.5f;

    [Header("Shooting")]
    public GameObject bulletPrefab;
    public float fireRate = 2f;
    public float shootingRange = 8f;

    [Header("Detection")]
    public float detectionRange = 10f;

    private float fireTimer;
    private Rigidbody2D rb;
    private Transform player;
    private Animator characterAnimator;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        characterAnimator = GetComponentInChildren<Animator>();

        if (characterAnimator == null)
            Debug.LogWarning("Archer: No Animator found!");

        FindPlayer();
    }

    void FindPlayer()
    {
        GameObject playerObj = GameObject.FindWithTag("Player");
        if (playerObj != null)
            player = playerObj.transform;
        else
            Debug.LogWarning("Archer: No Player found!");
    }

    void Update()
    {
        if (player == null) { FindPlayer(); return; }

        float distanceToPlayer = Vector2.Distance(
            transform.position, player.position);

        if (distanceToPlayer <= detectionRange)
        {
            if (distanceToPlayer > stopDistance)
            {
                MoveTowardsPlayer();
                SetMoving(true);
            }
            else
            {
                rb.linearVelocity = Vector2.zero;
                SetMoving(false);
            }

            if (distanceToPlayer <= shootingRange)
            {
                fireTimer += Time.deltaTime;
                if (fireTimer >= fireRate)
                {
                    Shoot();
                    fireTimer = 0f;
                }
            }
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
            SetMoving(false);
        }
    }

    void MoveTowardsPlayer()
    {
        Vector2 direction = (player.position -
            transform.position).normalized;
        rb.linearVelocity = direction * moveSpeed;
    }

    void Shoot()
    {
        if (bulletPrefab == null) return;

        // Trigger attack animation
        if (characterAnimator != null)
            characterAnimator.SetTrigger("Attack");

        Vector2 direction = (player.position -
            transform.position).normalized;
        GameObject newBullet = Instantiate(
            bulletPrefab, transform.position, Quaternion.identity);
        Bullet bulletScript = newBullet.GetComponent<Bullet>();

        if (bulletScript != null)
        {
            bulletScript.shooterTag = gameObject.tag;
            bulletScript.Launch(direction);
        }
    }

    void SetMoving(bool moving)
    {
        if (characterAnimator != null)
            characterAnimator.SetBool("IsMoving", moving);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, shootingRange);
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, stopDistance);
    }
}