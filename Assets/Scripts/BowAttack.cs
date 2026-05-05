using UnityEngine;
using UnityEngine.InputSystem;

public class BowAttack : MonoBehaviour
{
    [Header("Bow Settings")]
    public GameObject arrowPrefab;
    public float fireRate = 1f;

    [Header("Charge Tier Settings - Adjust these to balance arrow power")]
    [SerializeField] private float tier1MaxTime = 0.3f;      // Release before 0.3s for Tier 1
    [SerializeField] private float tier2MaxTime = 0.8f;      // Release 0.3-0.8s for Tier 2
    // Tier 3 is any charge time >= 0.8s (no upper limit)
    // EXAMPLE: To adjust timing, modify tier1MaxTime and tier2MaxTime above
    
    [Header("Tier 1 Settings (Quick Release)")]
    [SerializeField] private float tier1Speed = 12f;
    [SerializeField] private float tier1Lifetime = 3f;
    [SerializeField] private int tier1Damage = 10;

    [Header("Tier 2 Settings (Medium Hold)")]
    [SerializeField] private float tier2Speed = 20f;
    [SerializeField] private float tier2Lifetime = 4f;
    [SerializeField] private int tier2Damage = 15;

    [Header("Tier 3 Settings (Full Charge)")]
    [SerializeField] private float tier3Speed = 30f;
    [SerializeField] private float tier3Lifetime = 5f;
    [SerializeField] private int tier3Damage = 25;

    [Header("Aim Indicator Settings")]
    public float bowDistance = 0.6f;
    public int dotCount = 5;
    public float dotSpacing = 0.4f;
    public Color aimColor = Color.yellow;

    private float fireTimer = 0f;
    private Camera mainCamera;
    private InputSystem_Actions inputActions;
    private SpriteRenderer spriteRenderer;
    private Animator bowAnimator;
    private Transform playerTransform;
    private GameObject[] aimDots;

    // Charging system
    private float chargeStartTime = 0f;
    private bool isCharging = false;
    private int currentChargeTier = 0; // 1, 2, or 3 - used for visual feedback

    void Awake()
    {
        inputActions = new InputSystem_Actions();
        mainCamera = Camera.main;
        spriteRenderer = GetComponent<SpriteRenderer>();
        bowAnimator = GetComponent<Animator>();

        if (mainCamera == null)
            Debug.LogError("BowAttack: No Main Camera found!");
        if (bowAnimator == null)
            Debug.LogError("BowAttack: Animator not found!");

        // Start disabled — WeaponManager controls activation
        this.enabled = false;
    }

    void OnEnable()
    {
        inputActions.Player.Enable();

        // Get player transform — Bow → WeaponHolder → Player
        playerTransform = transform.parent.parent;

        // Show bow sprite when equipped
        if (spriteRenderer != null)
            spriteRenderer.enabled = true;

        // Create dots if not already created
        if (aimDots == null)
            CreateAimDots();

        ShowAimIndicator(true);
    }

    void OnDisable()
    {
        inputActions.Player.Disable();

        // Hide bow sprite when unequipped
        if (spriteRenderer != null)
            spriteRenderer.enabled = false;

        ShowAimIndicator(false);

        // Reset charge state
        isCharging = false;
        chargeStartTime = 0f;
        currentChargeTier = 0;

        // Reset animation
        if (bowAnimator != null)
            bowAnimator.SetBool("IsDrawing", false);

        StopAllCoroutines();
    }

    void CreateAimDots()
    {
        aimDots = new GameObject[dotCount];
        for (int i = 0; i < dotCount; i++)
        {
            GameObject dot = new GameObject("AimDot_" + i);

            // Parent to Player not WeaponHolder
            dot.transform.parent = transform.parent.parent;

            SpriteRenderer dotRenderer = dot.AddComponent<SpriteRenderer>();
            dotRenderer.color = aimColor;
            dotRenderer.sortingLayerName = "Weapon";
            dotRenderer.sortingOrder = 3;

            dot.transform.localScale = new Vector3(0.1f, 0.1f, 1f);
            dot.SetActive(false);
            aimDots[i] = dot;
        }
    }

    void Update()
    {
        if (mainCamera == null) { mainCamera = Camera.main; return; }
        if (playerTransform == null) return;

        UpdateAimIndicator();

        // Handle charge on button press
        if (inputActions.Player.Attack.WasPressedThisFrame() && fireTimer <= 0f && !isCharging)
        {
            isCharging = true;
            chargeStartTime = Time.time;
            
            // Play draw animation once at the start of charge
            if (bowAnimator != null)
                bowAnimator.SetBool("IsDrawing", true);

            // Play bow draw sound
            if (AudioManager.instance != null)
                AudioManager.instance.PlayBowDraw();
        }

        // Keep animation in draw state while charging
        if (isCharging && bowAnimator != null)
        {
            bowAnimator.SetBool("IsDrawing", true);
        }

        // Handle auto-shoot when fully charged (Tier 3)
        if (isCharging)
        {
            float chargeTime = Time.time - chargeStartTime;
            if (chargeTime >= tier2MaxTime)
            {
                DetermineTierAndShoot(chargeTime);
                isCharging = false;
                chargeStartTime = 0f;
                currentChargeTier = 0;
                
                // Reset animation on auto-shoot
                if (bowAnimator != null)
                    bowAnimator.SetBool("IsDrawing", false);
            }
        }

        // Handle charge on button release
        if (inputActions.Player.Attack.WasReleasedThisFrame() && isCharging)
        {
            float chargeTime = Time.time - chargeStartTime;
            DetermineTierAndShoot(chargeTime);
            
            isCharging = false;
            chargeStartTime = 0f;
            currentChargeTier = 0;
            
            // Reset animation on manual release
            if (bowAnimator != null)
                bowAnimator.SetBool("IsDrawing", false);
        }

        if (fireTimer > 0f)
            fireTimer -= Time.deltaTime;
    }

    void UpdateAimIndicator()
    {
        Vector2 mouseScreenPos = Mouse.current.position.ReadValue();
        Vector2 mouseWorldPos = mainCamera.ScreenToWorldPoint(mouseScreenPos);

        // Use playerTransform instead of transform.parent
        Vector2 playerPos = playerTransform.position;
        Vector2 direction = (mouseWorldPos - playerPos).normalized;

        // Position and rotate bow toward cursor
        transform.localPosition = direction * bowDistance;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle - 90f);

        // Determine current charge tier for dot scaling
        if (isCharging)
        {
            float chargeTime = Time.time - chargeStartTime;
            if (chargeTime < tier1MaxTime)
                currentChargeTier = 1;
            else if (chargeTime < tier2MaxTime)
                currentChargeTier = 2;
            else
                currentChargeTier = 3;
        }

        // Calculate dot scale based on charge tier
        float dotScale = currentChargeTier switch
        {
            1 => 0.1f,  // Tier 1: Small
            2 => 0.15f, // Tier 2: Medium
            3 => 0.2f,  // Tier 3: Large
            _ => 0.1f   // Default (not charging)
        };

        // Position aim dots starting from bow
        Vector2 bowPos = transform.position;
        for (int i = 0; i < dotCount; i++)
        {
            if (aimDots[i] == null) continue;
            float distance = (i + 1) * dotSpacing;
            Vector2 dotPos = bowPos + direction * distance;
            aimDots[i].transform.position =
                new Vector3(dotPos.x, dotPos.y, 0f);
            aimDots[i].transform.localScale = new Vector3(dotScale, dotScale, 1f);
            aimDots[i].SetActive(true);
        }
    }

    void ShowAimIndicator(bool show)
    {
        if (aimDots == null) return;
        foreach (GameObject dot in aimDots)
            if (dot != null) dot.SetActive(show);
    }

    void ShootArrow()
    {
        if (arrowPrefab == null)
        {
            Debug.LogWarning("BowAttack: Arrow prefab not assigned!");
            return;
        }

        Vector2 mouseScreenPos = Mouse.current.position.ReadValue();
        Vector2 mouseWorldPos = mainCamera.ScreenToWorldPoint(mouseScreenPos);
        Vector2 playerPos = playerTransform.position;
        Vector2 direction = (mouseWorldPos - playerPos).normalized;

        Vector2 spawnPos = playerPos + direction * bowDistance;
        GameObject newArrow = Instantiate(
            arrowPrefab,
            new Vector3(spawnPos.x, spawnPos.y, 0f),
            Quaternion.identity
        );

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        newArrow.transform.rotation =
            Quaternion.Euler(0f, 0f, angle - 90f);

        // Use Arrow script not Bullet
        Arrow arrowScript = newArrow.GetComponent<Arrow>();
        if (arrowScript != null)
        {
            arrowScript.speed = tier1Speed;
            arrowScript.lifetime = tier1Lifetime;
            arrowScript.damage = tier1Damage;
            arrowScript.Launch(direction);
        }

        Debug.Log("Arrow fired!");
    }

    void DetermineTierAndShoot(float chargeTime)
    {
        int tier;
        if (chargeTime < tier1MaxTime)
            tier = 1;
        else if (chargeTime < tier2MaxTime)
            tier = 2;
        else
            tier = 3;

        ShootArrow(tier);
    }

    void ShootArrow(int tier)
    {
        if (arrowPrefab == null)
        {
            Debug.LogWarning("BowAttack: Arrow prefab not assigned!");
            return;
        }

        // Get tier-specific values
        float speed, lifetime;
        int damage;

        switch (tier)
        {
            case 1:
                speed = tier1Speed;
                lifetime = tier1Lifetime;
                damage = tier1Damage;
                break;
            case 2:
                speed = tier2Speed;
                lifetime = tier2Lifetime;
                damage = tier2Damage;
                break;
            case 3:
                speed = tier3Speed;
                lifetime = tier3Lifetime;
                damage = tier3Damage;
                break;
            default:
                speed = tier1Speed;
                lifetime = tier1Lifetime;
                damage = tier1Damage;
                break;
        }

        Vector2 mouseScreenPos = Mouse.current.position.ReadValue();
        Vector2 mouseWorldPos = mainCamera.ScreenToWorldPoint(mouseScreenPos);
        Vector2 playerPos = playerTransform.position;
        Vector2 direction = (mouseWorldPos - playerPos).normalized;

        Vector2 spawnPos = playerPos + direction * bowDistance;
        GameObject newArrow = Instantiate(
            arrowPrefab,
            new Vector3(spawnPos.x, spawnPos.y, 0f),
            Quaternion.identity
        );

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        newArrow.transform.rotation =
            Quaternion.Euler(0f, 0f, angle - 90f);

        // Use Arrow script not Bullet
        Arrow arrowScript = newArrow.GetComponent<Arrow>();
        if (arrowScript != null)
        {
            arrowScript.speed = speed;
            arrowScript.lifetime = lifetime;
            arrowScript.damage = damage;
            arrowScript.Launch(direction);
        }

        Debug.Log($"Arrow Tier {tier} fired! Speed: {speed}, Damage: {damage}");
        
        // Play arrow shoot sound
        if (AudioManager.instance != null)
            AudioManager.instance.PlayArrowShoot();
        
        fireTimer = fireRate;
    }

    void OnDestroy()
    {
        if (aimDots != null)
            foreach (GameObject dot in aimDots)
                if (dot != null) Destroy(dot);
    }

    // Charging is now handled in Update() - hold mouse button to charge, release to fire
    // Each tier (1, 2, 3) is triggered based on hold duration
}