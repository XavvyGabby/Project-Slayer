using UnityEngine;
using UnityEngine.InputSystem;

public class SwordSwing : MonoBehaviour
{
    [Header("Sword Settings")]
    public int damage = 35;
    public float attackCooldown = 0.6f;
    public float swingDuration = 0.3f;    // Total time for full swing
    public float swingArcDegrees = 120f;  // Size of the cone in degrees

    [Header("Slash Effect")]
    public Animator slashAnimator;  // Drag SlashEffect here
    public Transform slashEffect;  // Drag SlashEffect here

    [Header("Positioning")]
    public float playerRadius = 0.8f;     // The radius of the invisible circle around player
    public float swordLength = 2f;        // Length of the sword blade
    public float swordDistance = 1.8f;    // Alternative distance for sword positioning (used if Option 2 is active)

    [Header("Swing Direction")]
    public float swingStartAngle = 60f;   // Start at top of cone
    public float swingEndAngle = -60f;    // End at bottom of cone

    private PolygonCollider2D swordCollider;
    private SpriteRenderer spriteRenderer;
    private float cooldownTimer = 0f;
    private bool isSwinging = false;
    private float swingTimer = 0f;
    private float currentAngle;
    private Camera mainCamera;
    private InputSystem_Actions inputActions;

    void Awake()
    {
        inputActions = new InputSystem_Actions();
        
        // Initialize references before disabling
        swordCollider = GetComponent<PolygonCollider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        mainCamera = Camera.main;

        // Start hidden
        if (swordCollider != null) swordCollider.enabled = false;
        if (spriteRenderer != null) spriteRenderer.enabled = false;
        HideSlashEffect(); // hide idle slash effect before equipped

        if (spriteRenderer == null)
            Debug.LogError(gameObject.name + 
            ": No SpriteRenderer found on this object!");
        
        this.enabled = false; // Start disabled, WeaponManager will enable when equipped
    }

    void OnEnable() { inputActions.Player.Enable(); }
    void OnDisable()
    {
        inputActions.Player.Disable();
        HideSlashEffect(); // fail-safe: hide slash effect when unequipped/disabled
    }

    void Update()
    {
        if (mainCamera == null) { mainCamera = Camera.main; return; }
        if (cooldownTimer > 0f)
            cooldownTimer -= Time.deltaTime;

        if (isSwinging)
        {
            UpdateSwing();
        }
        else
        {
            // Always aim at cursor when not swinging
            AimAtCursor();
        }

        // Right mouse click to swing sword
        if (inputActions.Player.Attack.WasPressedThisFrame()
            && cooldownTimer <= 0f && !isSwinging)
        {
            StartSwing();
        }
    }

    void StartSwing()
    {
        isSwinging = true;
        swingTimer = 0f;
        cooldownTimer = attackCooldown;

        swordCollider.enabled = true;
        spriteRenderer.enabled = true;
        ShowSlashEffect(); // show slash effect during swing

        // Play sword attack sound
        if (AudioManager.instance != null)
            AudioManager.instance.PlaySwordAttack();

        // Get cursor direction
        Vector2 mouseScreenPos = Mouse.current.position.ReadValue();
        Vector2 mouseWorldPos = mainCamera.ScreenToWorldPoint(mouseScreenPos);
        Vector2 direction = (mouseWorldPos -
            (Vector2)transform.parent.parent.position).normalized;
        float baseAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        swingStartAngle = baseAngle + 60f;
        swingEndAngle = baseAngle - 60f;

        // Trigger slash animation
        // FAIL-SAFE: Check if slashAnimator is assigned
        if (slashAnimator != null)
            slashAnimator.SetTrigger("Slash");
        else
            Debug.LogWarning(gameObject.name + ": slashAnimator is not assigned! Assign the SlashEffect Animator in the inspector.");

        Debug.Log("Sword swing started!");
    }

    void UpdateSwing()
    {
        swingTimer += Time.deltaTime;
        // FAIL-SAFE: Check for zero division
        if (swingDuration <= 0f)
        {
            Debug.LogError(gameObject.name + ": swingDuration is 0 or negative! Set it to a positive value.");
            EndSwing();
            return;
        }
        float progress = swingTimer / swingDuration;

        if (progress >= 1f)
        {
            EndSwing();
            return;
        }

        float currentAngle = Mathf.Lerp(swingStartAngle, swingEndAngle, progress);
        float rad = currentAngle * Mathf.Deg2Rad;
        Vector2 direction = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));

        // Move sword along arc
        // Option 1 (Active): Using playerRadius + swordLength calculation
        float offset = playerRadius + (swordLength / 2f);
        transform.localPosition = direction * offset;
        
        // Option 2 (Commented): Using swordDistance variable
        // transform.localPosition = direction * swordDistance;

        // Rotate sword to point toward cursor
        transform.rotation = Quaternion.Euler(0f, 0f, currentAngle - 90f);

        // Counter rotate slash effect so it always faces correctly
        // This keeps the slash sprite upright regardless of sword rotation
        // FAIL-SAFE: Check if slashEffect is assigned
        if (slashEffect != null)
        {
            slashEffect.rotation = Quaternion.Euler(
                0f, 0f, -(currentAngle - 90f)
            );
        }
        else
            Debug.LogWarning(gameObject.name + ": slashEffect is not assigned! Assign the SlashEffect Transform in the inspector.");
    }

    void AimAtCursor()
    {
        if (mainCamera == null) return;

        Vector2 mouseScreenPos = Mouse.current.position.ReadValue();
        Vector2 mouseWorldPos = mainCamera.ScreenToWorldPoint(mouseScreenPos);
        Vector2 direction = (mouseWorldPos -
            (Vector2)transform.parent.parent.position).normalized;

        transform.localPosition = direction * swordDistance;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle - 90f);
    }

    private void ShowSlashEffect()
    {
        if (slashEffect != null)
            slashEffect.gameObject.SetActive(true);

        // Reset any lingering trigger if the animator was already active
        if (slashAnimator != null)
            slashAnimator.ResetTrigger("Slash");
    }

    private void HideSlashEffect()
    {
        if (slashEffect != null)
            slashEffect.gameObject.SetActive(false);

        if (slashAnimator != null)
            slashAnimator.ResetTrigger("Slash");
    }

    void EndSwing()
    {
        isSwinging = false;
        swordCollider.enabled = false;
        spriteRenderer.enabled = false;
        HideSlashEffect(); // hide slash effect immediately when swinging ends
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            EnemyHP enemyHP = other.GetComponent<EnemyHP>();
            if (enemyHP != null)
            {
                enemyHP.TakeDamage(damage);
                Debug.Log("Sword hit for " + damage + " damage!");
            }
        }
    }
}
