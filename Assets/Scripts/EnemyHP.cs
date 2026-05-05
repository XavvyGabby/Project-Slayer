using UnityEngine;
using UnityEngine.UI;

public class EnemyHP : MonoBehaviour
{
    [Header("Health Settings")]
    public int maxHealth = 100;
    public int currentHealth;

    [Header("Health Bar Settings")]
    public GameObject healthBarPrefab;
    public Vector3 healthBarOffset = new Vector3(0, 0.8f, 0);

    private GameObject healthBarInstance;
    private Slider healthSlider;

    void Start()
    {
        currentHealth = maxHealth;

        // Spawn the health bar
        if (healthBarPrefab != null)
        {
            healthBarInstance = Instantiate(
                healthBarPrefab,
                transform.position + healthBarOffset,
                Quaternion.identity
            );

            healthSlider = healthBarInstance.GetComponentInChildren<Slider>();

            if (healthSlider != null)
            {
                healthSlider.maxValue = maxHealth;
                healthSlider.value = currentHealth;
            }

            // Always visible — no hiding logic
            healthBarInstance.SetActive(true);
        }
        else
        {
            Debug.LogWarning("EnemyHP: Health Bar Prefab is not assigned on " + gameObject.name);
        }
    }

    void Update()
    {
        // Health bar always follows the enemy
        if (healthBarInstance != null)
            healthBarInstance.transform.position = transform.position + healthBarOffset;
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        Debug.Log("Enemy took " + damage + " damage! HP: " + currentHealth);

        // Update the health bar fill
        if (healthSlider != null)
            healthSlider.value = currentHealth;

        if (currentHealth <= 0)
            Die();
    }

    void Die()
    {
        Debug.Log("Enemy defeated!");

        if (healthBarInstance != null)
            Destroy(healthBarInstance);

        Destroy(gameObject);
    }
}