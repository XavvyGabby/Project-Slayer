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

    protected virtual void Start()
    {
        // Validate maxHealth
        if (maxHealth <= 0)
        {
            Debug.LogError(gameObject.name + ": maxHealth must be greater than 0!");
            maxHealth = 100; // Fallback value
        }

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
        if (healthBarInstance != null && !healthBarInstance.Equals(null))
        {
            if (healthBarInstance.activeSelf)
                healthBarInstance.transform.position = transform.position + healthBarOffset;
        }
    }

    public virtual void TakeDamage(int damage)
{
    // Validate damage
    if (damage < 0)
    {
        Debug.LogWarning(gameObject.name + ": Negative damage value received!");
        return;
    }

    // Don't process damage if already dead
    if (currentHealth <= 0)
        return;

    currentHealth -= damage;
    currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

    Debug.Log("Enemy took " + damage +
        " damage! HP: " + currentHealth);

    if (currentHealth <= 0)
        Die();
}

public virtual void Die()
{
    Debug.Log("Enemy defeated!");

    // Clean up health bar safely
    if (healthBarInstance != null && !healthBarInstance.Equals(null))
    {
        try
        {
            Destroy(healthBarInstance);
        }
        catch (System.Exception e)
        {
            Debug.LogError("Error destroying health bar: " + e.Message);
        }
    }

    // Destroy this enemy
    Destroy(gameObject);
}
}