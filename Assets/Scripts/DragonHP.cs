using UnityEngine;

public class DragonHP : MonoBehaviour
{
    [Header("Health Settings")]
    public int maxHealth = 500;
    public int currentHealth;

    [Header("Phase Thresholds")]
    public int phase2Threshold = 333;  // 66% HP
    public int phase3Threshold = 166;  // 33% HP

    [Header("Boss HP Bar")]
    public BossHPBar bossHPBar;

    private DragonBoss dragonBoss;
    private bool isInvincible = false;

    void Start()
    {
        currentHealth = maxHealth;
        dragonBoss = GetComponent<DragonBoss>();

        // Initialize boss HP bar
        if (bossHPBar != null)
            bossHPBar.InitializeBossHP(maxHealth);
        else
            Debug.LogWarning("DragonHP: BossHPBar not assigned!");
    }

    public void SetInvincible(bool invincible)
    {
        isInvincible = invincible;
    }

    public void TakeDamage(int damage)
    {
        // Can't damage during phase transition
        if (isInvincible)
        {
            Debug.Log("Dragon is invincible!");
            return;
        }

        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        // Update boss HP bar
        if (bossHPBar != null)
            bossHPBar.UpdateHP(currentHealth, maxHealth);

        Debug.Log("Dragon took " + damage +
            " damage! HP: " + currentHealth);

        // Check phase transitions
        CheckPhaseTransition();

        if (currentHealth <= 0)
            Die();
    }

    void CheckPhaseTransition()
    {
        if (dragonBoss == null) return;

        // Trigger phase transitions
        if (currentHealth <= phase2Threshold &&
            dragonBoss.currentPhase == 1)
        {
            dragonBoss.TransitionToPhase(2);
        }
        else if (currentHealth <= phase3Threshold &&
            dragonBoss.currentPhase == 2)
        {
            dragonBoss.TransitionToPhase(3);
        }
    }

    void Die()
    {
        Debug.Log("Dragon defeated!");

        // Hide boss HP bar
        if (bossHPBar != null)
            bossHPBar.HideBossHP();

        // Trigger death on DragonBoss
        if (dragonBoss != null)
            dragonBoss.OnDragonDeath();
    }
}