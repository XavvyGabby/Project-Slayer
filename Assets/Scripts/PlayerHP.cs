using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerHP : MonoBehaviour
{
    [Header("Health Settings")]
    public int maxHealth = 100;
    public int currentHealth;

    [Header("UI References")]
    public Slider healthBar;           // Drag PlayerHealthBar here
    public TextMeshProUGUI healthText; // Drag HealthText here (optional)

    void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthUI();
    }

    public void TakeDamage(int damage)
    {
        
        
        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        UpdateHealthUI();

        // Play damage sound
        if (AudioManager.instance != null)
            AudioManager.instance.PlayerDamage();

        Debug.Log("Player took " + damage + " damage! HP: " + currentHealth);

        if (currentHealth <= 0)
            Die();
    }

    

    public void Heal(int amount)
    {
        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        UpdateHealthUI();
    }

    public void UpdateHealthUI()
    {
        // Update the slider fill
        if (healthBar != null)
            healthBar.value = currentHealth;

        // Update the text if assigned
        if (healthText != null)
            healthText.text = currentHealth + " / " + maxHealth;
    }

    public virtual void Die()
    {
        Debug.Log("Die() called on " + gameObject.name);
        Debug.Log("GameManager.Instance is: " + 
            (GameManager.Instance == null ? "NULL!" : "Found!"));
            
        //Observer pattern: Notify GameManager of player death
        if (GameManager.Instance != null)
            GameManager.Instance.PlayerDied();
        else
            Debug.LogWarning("GameManager instance not found!");

        gameObject.SetActive(false);
    }

    
}