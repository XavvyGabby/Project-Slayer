using UnityEngine;

public class DragonHP : EnemyHP
{
    [Header("Phase Thresholds")]
    public int phase2Threshold = 333;
    public int phase3Threshold = 166;

    [Header("Boss HP Bar")]
    public BossHPBar bossHPBar;

    private DragonBoss dragonBoss;
    private bool isInvincible = false;

    // Override Start to set Dragon specific values
    protected override void Start()
    {
        maxHealth = 500;        // Override default EnemyHP value
        base.Start();           // Call EnemyHP Start()
        dragonBoss = GetComponent<DragonBoss>();

        if (bossHPBar != null)
            bossHPBar.InitializeBossHP(maxHealth);
    }

    public void SetInvincible(bool invincible)
    {
        isInvincible = invincible;
    }

    // Override TakeDamage to add phase checks
    public override void TakeDamage(int damage)
    {
        // Prevent processing if already dead
        if (currentHealth <= 0)
            return;

        if (isInvincible)
        {
            Debug.Log("Dragon is invincible!");
            return;
        }

        // Call EnemyHP's TakeDamage
        base.TakeDamage(damage);

        // Only process phase checks if still alive
        if (currentHealth > 0)
        {
            // Update boss HP bar
            if (bossHPBar != null)
                bossHPBar.UpdateHP(currentHealth, maxHealth);

            // Check phase transitions
            CheckPhaseTransition();
        }
    }

    void CheckPhaseTransition()
    {
        if (dragonBoss == null)
        {
            Debug.LogWarning("DragonHP: DragonBoss component not found!");
            return;
        }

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

    // Override Die for boss specific death
    public override void Die()
    {
        // Hide boss HP bar if available
        if (bossHPBar != null && !bossHPBar.Equals(null))
        {
            try
            {
                bossHPBar.HideBossHP();
            }
            catch (System.Exception e)
            {
                Debug.LogError("Error hiding boss HP bar: " + e.Message);
            }
        }

        // Call dragon boss death handler if available
        if (dragonBoss != null && !dragonBoss.Equals(null))
        {
            try
            {
                dragonBoss.OnDragonDeath();
                // DragonBoss.OnDragonDeath() will handle destruction after death animation
                return; // Don't call base.Die() - DragonBoss handles destruction
            }
            catch (System.Exception e)
            {
                Debug.LogError("Error in OnDragonDeath: " + e.Message);
                // Fall back to base death if DragonBoss death fails
                base.Die();
            }
        }
        else
        {
            Debug.LogWarning("DragonHP: DragonBoss component not found, calling base Die()");
            base.Die();
        }
    }
}