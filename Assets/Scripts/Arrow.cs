using UnityEngine;

public class Arrow : MonoBehaviour
{
    public int damage = 20;
    public float speed = 18f;
    public float lifetime = 5f;

    public Rigidbody2D rb;
    private bool hasLeftPlayerHitbox = false;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    public void Launch(Vector2 direction)
    {
        if (rb == null)
        {
            Debug.LogError("Arrow: Rigidbody2D is missing!");
            return;
        }
        rb.linearVelocity = direction.normalized * speed;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // If we hit the player, mark that we've left their hitbox
        // but don't destroy yet
        if (other.CompareTag("Player"))
        {
            if (!hasLeftPlayerHitbox)
            {
                hasLeftPlayerHitbox = true;
                return; // Don't damage the player
            }
        }

        // Now we can damage enemies
        if (other.CompareTag("Enemy"))
        {
            EnemyHP enemyHP = other.GetComponent<EnemyHP>();
            if (enemyHP != null)
            {
                enemyHP.TakeDamage(damage);
                Debug.Log("Arrow hit for " + damage + " damage!");
            }
            Destroy(gameObject);
        }

        if (other.CompareTag("Wall"))
            Destroy(gameObject);
    }
}
