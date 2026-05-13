using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class DragonBoss : MonoBehaviour
{
    [Header("References")]
    public GameObject meleeTankPrefab;
    public GameObject archerPrefab;
    public GameObject fireballPrefab;

    [Header("Phase Settings")]
    public int currentPhase = 1;
    private bool isTransitioning = false;

    [Header("Phase 1 - Melee")]
    public float phase1Speed = 1.5f;
    public int meleeDamage = 25;
    public float meleeCooldown = 1f;
    private float meleeTimer = 0f;
    private bool playerInContact = false;

    [Header("Phase 2 - Flying Strike")]
    public float phase2Speed = 8f;
    public int strikeDamage = 30;
    public float strikeCooldown = 3f;
    private float strikeTimer = 0f;
    private bool isStriking = false;
    private Vector2 strikeTargetPos;

    [Header("Phase 3 - Enraged")]
    public float phase3Speed = 4.5f;
    public float fireRate = 2f;
    public float summonCooldown = 8f;
    private float fireTimer = 0f;
    private float summonTimer = 0f;

    [Header("Fireball Settings")]
    public float fireballSpeed = 8f;
    public int fireballDamage = 15;
    public float coneAngle = 30f;

    private Rigidbody2D rb;
    private Transform player;
    private PlayerHP playerHP;
    private Animator characterAnimator;
    private DragonHP dragonHP;
    private float currentSpeed;
    private List<GameObject> summonedMinions = new List<GameObject>();

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        characterAnimator = GetComponentInChildren<Animator>();
        dragonHP = GetComponent<DragonHP>();
        currentSpeed = phase1Speed;

        if (characterAnimator == null)
            Debug.LogWarning("DragonBoss: No Animator found!");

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
            Debug.LogWarning("DragonBoss: Player not found!");
    }

    void Update()
    {
        if (player == null) { FindPlayer(); return; }
        if (isTransitioning) return;

        switch (currentPhase)
        {
            case 1: UpdatePhase1(); break;
            case 2: UpdatePhase2(); break;
            case 3: UpdatePhase3(); break;
        }
    }

    // =====================
    // PHASE 1 - Melee Mode
    // =====================
    void UpdatePhase1()
    {
        // Chase player
        MoveTowardsPlayer(phase1Speed);
        SetMoving(true);

        // Handle contact damage
        if (playerInContact)
        {
            meleeTimer += Time.deltaTime;
            if (meleeTimer >= meleeCooldown)
            {
                DealMeleeDamage();
                meleeTimer = 0f;
            }
        }
    }

    void DealMeleeDamage()
    {
        if (playerHP != null)
        {
            playerHP.TakeDamage(meleeDamage);

            // Trigger attack animation
            if (characterAnimator != null)
                characterAnimator.SetTrigger("Attack");

            Debug.Log("Dragon melee hit for " + meleeDamage);
        }
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            playerInContact = true;
            meleeTimer = meleeCooldown;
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
            meleeTimer = 0f;
        }
    }

    // =======================
    // PHASE 2 - Flying Strike
    // =======================
    void UpdatePhase2()
    {
        strikeTimer += Time.deltaTime;

        if (isStriking)
        {
            // Dash toward saved target position
            Vector2 direction = (strikeTargetPos -
                (Vector2)transform.position).normalized;
            rb.linearVelocity = direction * phase2Speed;

            // Check if reached target
            float distToTarget = Vector2.Distance(
                transform.position, strikeTargetPos);
            if (distToTarget < 0.5f)
            {
                isStriking = false;
                rb.linearVelocity = Vector2.zero;
                SetMoving(false);
            }
        }
        else
        {
            // Circle around player between strikes
            MoveTowardsPlayer(phase1Speed);
            SetMoving(true);

            if (strikeTimer >= strikeCooldown)
            {
                StartCoroutine(FlyingStrike());
                strikeTimer = 0f;
            }
        }
    }

    IEnumerator FlyingStrike()
    {
        isStriking = true;

        // Save player position as target
        strikeTargetPos = player.position;

        // Trigger strike animation
        if (characterAnimator != null)
            characterAnimator.SetTrigger("Strike");

        // Brief pause before striking
        yield return new WaitForSeconds(0.5f);

        Debug.Log("Dragon flying strike!");
    }

    // ====================
    // PHASE 3 - Enraged
    // ====================
    void UpdatePhase3()
    {
        // Always chase player in phase 3
        MoveTowardsPlayer(phase3Speed);
        SetMoving(true);

        // Fireball attack
        fireTimer += Time.deltaTime;
        if (fireTimer >= fireRate)
        {
            StartCoroutine(FireballCone());
            fireTimer = 0f;
        }

        // Summon minions
        summonTimer += Time.deltaTime;
        if (summonTimer >= summonCooldown)
        {
            StartCoroutine(SummonMinions());
            summonTimer = 0f;
        }
    }

    IEnumerator FireballCone()
    {
        // Trigger attack animation for fireball
        if (characterAnimator != null)
            characterAnimator.SetTrigger("Attack");

        yield return new WaitForSeconds(0.3f);

        if (fireballPrefab == null) yield break;

        Vector2 baseDirection = (player.position -
            transform.position).normalized;
        float baseAngle = Mathf.Atan2(
            baseDirection.y, baseDirection.x) * Mathf.Rad2Deg;

        // Fire 3 fireballs in cone
        float[] angles = { -coneAngle, 0f, coneAngle };
        foreach (float angleOffset in angles)
        {
            float rad = (baseAngle + angleOffset) * Mathf.Deg2Rad;
            Vector2 direction = new Vector2(
                Mathf.Cos(rad), Mathf.Sin(rad));

            GameObject fireball = Instantiate(
                fireballPrefab,
                transform.position,
                Quaternion.identity
            );

            Bullet fireballScript =
                fireball.GetComponent<Bullet>();
            if (fireballScript != null)
            {
                fireballScript.speed = fireballSpeed;
                fireballScript.damage = fireballDamage;
                fireballScript.shooterTag = "Enemy";
                fireballScript.Launch(direction);
            }
        }

        Debug.Log("Dragon fired fireball cone!");
    }

    IEnumerator SummonMinions()
    {
        // Trigger summon animation
        if (characterAnimator != null)
            characterAnimator.SetTrigger("Summon");

        rb.linearVelocity = Vector2.zero;

        yield return new WaitForSeconds(1f);

        // Spawn 2 Archers
        for (int i = 0; i < 2; i++)
        {
            if (archerPrefab != null)
            {
                Vector2 spawnPos = (Vector2)transform.position +
                    Random.insideUnitCircle * 3f;
                GameObject archer = Instantiate(archerPrefab, spawnPos,
                    Quaternion.identity);
                if (archer != null)
                    summonedMinions.Add(archer);
            }
            yield return new WaitForSeconds(0.3f);
        }

        // Spawn 2 Melee Tanks
        for (int i = 0; i < 2; i++)
        {
            if (meleeTankPrefab != null)
            {
                Vector2 spawnPos = (Vector2)transform.position +
                    Random.insideUnitCircle * 3f;
                GameObject tank = Instantiate(meleeTankPrefab, spawnPos,
                    Quaternion.identity);
                if (tank != null)
                    summonedMinions.Add(tank);
            }
            yield return new WaitForSeconds(0.3f);
        }

        Debug.Log("Dragon summoned minions!");
    }

    // =======================
    // PHASE TRANSITIONS
    // =======================
    public void TransitionToPhase(int phase)
    {
        if (isTransitioning) return;
        StartCoroutine(PhaseTransition(phase));
    }

    IEnumerator PhaseTransition(int phase)
    {
        isTransitioning = true;

        // Stop moving
        rb.linearVelocity = Vector2.zero;

        // Trigger stunned animation — invincible!
        if (characterAnimator != null)
            characterAnimator.SetTrigger("Stunned");

        dragonHP.SetInvincible(true);

        Debug.Log("Dragon transitioning to Phase " + phase);

        // Wait for stun animation to finish
        yield return new WaitForSeconds(2f);

        // Enter new phase
        currentPhase = phase;
        dragonHP.SetInvincible(false);
        isTransitioning = false;

        if (phase == 2)
        {
            currentSpeed = phase2Speed;
            Debug.Log("Dragon entered Phase 2 - Flying Strike!");
        }
        else if (phase == 3)
        {
            currentSpeed = phase3Speed;
            Debug.Log("Dragon entered Phase 3 - Enraged!");
        }
    }

    // =======================
    // DEATH
    // =======================
    public void OnDragonDeath()
    {
        StopAllCoroutines();
        rb.linearVelocity = Vector2.zero;

        // Destroy any active minions when the dragon dies
        for (int i = summonedMinions.Count - 1; i >= 0; i--)
        {
            GameObject minion = summonedMinions[i];
            if (minion != null && !minion.Equals(null))
                Destroy(minion);
        }
        summonedMinions.Clear();

        // Trigger death animation
        if (characterAnimator != null)
            characterAnimator.SetTrigger("Death");

        
        StartCoroutine(DeathSequence());
    }

    IEnumerator DeathSequence()
    {
        // Disable collider
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;
        
        // Wait for death animation
        yield return new WaitForSeconds(2f);


        // This line must be here!
        if (GameManager.Instance != null)
        {
            Debug.Log("Dragon defeated → Triggering Win!");
            GameManager.Instance.PlayerWon();
        }
        else
            Debug.LogError("GameManager Instance not found!");

            // Destroy the dragon completely
            Destroy(gameObject);
    }

        // =======================
        // HELPERS
        // =======================
        void MoveTowardsPlayer(float speed)
        {
            if (player == null) return;
            Vector2 direction = (player.position -
                transform.position).normalized;
            rb.linearVelocity = direction * speed;
        }

        void SetMoving(bool moving)
        {
            if (characterAnimator != null)
                characterAnimator.SetBool("IsMoving", moving);
        }
}
