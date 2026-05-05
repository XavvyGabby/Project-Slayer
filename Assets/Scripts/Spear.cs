using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Spear : MonoBehaviour
{
    [Header("Spear Settings")]
    public int damage = 25;
    public float attackCooldown = 0.3f;
    public float dashSpeed = 15f;        // How fast the dash is
    public float dashDistance = 3f;      // How far the dash goes
    public float dashDuration = 0.15f;   // How long the dash lasts

    [Header("Positioning")]
    public float playerRadius = 0.3f;
    public float spearLength = 2f;
    public float swordDistance = 1.8f;

    private PolygonCollider2D spearCollider;
    private PlayerMovement2D playerMovement;
    private SpriteRenderer spriteRenderer;
    private TrailRenderer trailRenderer;
    private float cooldownTimer = 0f;
    private bool isDashing = false;
    private float dashTimer = 0f;
    private Vector2 dashDirection;
    private Camera mainCamera;
    private InputSystem_Actions inputActions;
    private Transform playerTransform;
    private Rigidbody2D playerRb;

    // Track enemies hit during dash to avoid hitting same enemy twice
    private List<GameObject> hitEnemies = new List<GameObject>();

    void Awake()
    {
        inputActions = new InputSystem_Actions();
        this.enabled = false;
    }

    void OnEnable()
    {
        inputActions.Player.Enable();

        // Spear → WeaponHolder → Player
        playerTransform = transform.parent.parent;
        if (playerTransform != null)
        {
            playerRb = playerTransform.GetComponent<Rigidbody2D>();
            playerMovement = playerTransform.GetComponent<PlayerMovement2D>();

            if (playerMovement == null)
                Debug.LogError("Spear: PlayerMovement2D not found on Player!");
        }

        if (spearCollider == null)
            spearCollider = GetComponent<PolygonCollider2D>();

        if (spriteRenderer == null)
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        if (spriteRenderer != null)
            spriteRenderer.enabled = true;

        if (spearCollider != null)
            spearCollider.enabled = false;
    }

    void OnDisable()
    {
        inputActions.Player.Disable();

        if (spearCollider != null)
            spearCollider.enabled = false;
        if (spriteRenderer != null)
            spriteRenderer.enabled = false;
        if (trailRenderer != null)
            trailRenderer.enabled = false;

        // Stop dash if weapon switched mid dash
        if (isDashing)
            EndDash();

        isDashing = false;
    }

    void Start()
    {
        spearCollider = GetComponent<PolygonCollider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        mainCamera = Camera.main;

        if (spearCollider == null)
        {
            Debug.LogError("Spear: No Polygon Collider 2D found!");
        }

        spearCollider.enabled = false;
        spriteRenderer.enabled = false;

        // Add and configure trail effect
        trailRenderer = gameObject.AddComponent<TrailRenderer>();
        trailRenderer.time = 0.15f; // Trail duration
        trailRenderer.startWidth = 0.1f;
        trailRenderer.endWidth = 0.05f;
        trailRenderer.material = new Material(Shader.Find("Sprites/Default"));
        trailRenderer.startColor = Color.white;
        trailRenderer.endColor = new Color(1f, 1f, 1f, 0f); // Fade to transparent
        trailRenderer.enabled = false; // Start disabled

        if (spearCollider != null)
            spearCollider.enabled = false;
        if (spriteRenderer != null)
            spriteRenderer.enabled = false;
    }

    void Update()
    {
        if (mainCamera == null) { mainCamera = Camera.main; return; }
        if (playerTransform == null) return;

        if (cooldownTimer > 0f)
            cooldownTimer -= Time.deltaTime;

        if (isDashing)
        {
            UpdateDash();
        }
        else
        {
            AimAtCursor();
        }

        if (inputActions.Player.Attack.WasPressedThisFrame()
            && cooldownTimer <= 0f && !isDashing)
        {
            StartDash();
        }
    }

    void AimAtCursor()
    {
        if (mainCamera == null) return;

        Vector2 mouseScreenPos = Mouse.current.position.ReadValue();
        Vector2 mouseWorldPos = mainCamera.ScreenToWorldPoint(mouseScreenPos);
        Vector2 direction = (mouseWorldPos - (Vector2)playerTransform.position).normalized;

        float offset = playerRadius + (spearLength / 2f);
        transform.localPosition = direction * offset;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle - 90f);
    }

    void StartDash()
    {
        isDashing = true;
        dashTimer = 0f;
        cooldownTimer = attackCooldown;

        // Clear hit list for new dash
        hitEnemies.Clear();

        // Enable spear hitbox during dash
        if (spearCollider != null)
            spearCollider.enabled = true;
        if (spriteRenderer != null)
            spriteRenderer.enabled = true;

        // Enable and clear trail
        if (trailRenderer != null)
        {
            trailRenderer.enabled = true;
            trailRenderer.Clear();
        }

        // Pause player movement so dash isn't overridden
        if (playerMovement != null)
            playerMovement.isDashing = true;

        // Play spear attack sound
        AudioManager audioManager = AudioManager.GetInstance();
        if (audioManager != null)
            audioManager.PlaySpearAttack();

        Vector2 mouseScreenPos = Mouse.current.position.ReadValue();
        Vector2 mouseWorldPos = mainCamera.ScreenToWorldPoint(mouseScreenPos);
        dashDirection = (mouseWorldPos - (Vector2)playerTransform.position).normalized;

        Debug.Log("Spear dash started!");
    }

    void UpdateDash()
    {
        dashTimer += Time.deltaTime;

        if (dashTimer >= dashDuration)
        {
            EndDash();
            return;
        }

        if (playerRb != null)
            playerRb.linearVelocity = dashDirection * dashSpeed;

        float angle = Mathf.Atan2(dashDirection.y, dashDirection.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle - 90f);

        float offset = playerRadius + (spearLength / 2f);
        transform.localPosition = dashDirection * offset;
    }

    void EndDash()
    {
        isDashing = false;

        if (playerRb != null)
            playerRb.linearVelocity = Vector2.zero;

        if (spearCollider != null)
            spearCollider.enabled = false;
        if (spriteRenderer != null)
            spriteRenderer.enabled = false;

        // Disable trail
        if (trailRenderer != null)
            trailRenderer.enabled = false;

        // Resume normal movement after dash
        if (playerMovement != null)
            playerMovement.isDashing = false;

        Debug.Log("Spear dash ended!");
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!isDashing) return;

        if (other.CompareTag("Enemy"))
        {
            if (hitEnemies.Contains(other.gameObject)) return;
            hitEnemies.Add(other.gameObject);

            EnemyHP enemyHP = other.GetComponent<EnemyHP>();
            if (enemyHP != null)
            {
                enemyHP.TakeDamage(damage);
                Debug.Log("Spear dash hit for " + damage + " damage!");
            }
        }

        if (other.CompareTag("Wall"))
        {
            EndDash();
        }
    }
}
