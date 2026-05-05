using UnityEngine;

public class Bullet : MonoBehaviour
{
    public int damage = 10;
    public float speed = 10f;
    public float lifetime = 3f;
    public string shooterTag = "Enemy";  // who fired this bullet

    public Rigidbody2D rb;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    public void Launch(Vector2 direction)
    {
        if (rb == null)
        {
            Debug.LogError("Bullet: Rigidbody2D is missing!");
            return;
        }
        rb.linearVelocity = direction.normalized * speed;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Ignore whoever fired this bullet (the enemy)
        if (other.CompareTag(shooterTag)) return;

        if (other.CompareTag("Player"))
        {
            PlayerHP health = other.GetComponent<PlayerHP>();
            if (health != null)
                health.TakeDamage(damage);
            Destroy(gameObject);
        }

        if (other.CompareTag("Wall"))
            Destroy(gameObject);
    }
}