using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement2D : MonoBehaviour
{
    public float moveSpeed = 5f;
    private Rigidbody2D rb;
    private Vector2 movement;
    private InputSystem_Actions inputActions;

    private AudioManager audioManager; // Reference to AudioManager for playing movement sounds

    // Public flag so Spear can pause movement during dash
    [HideInInspector] public bool isDashing = false;

    // Movement sound effect tracking
    private float movementSoundCooldown = 0.3f;
    private float movementSoundTimer = 0f;
    private bool isMoving = false;
    private Animator playerAnimator; // Reference to the player's Animator for movement animations

    void Awake()
    {
        inputActions = new InputSystem_Actions();
        
    }

    void OnEnable()
    {
        if (inputActions != null)
            inputActions.Player.Enable();
    }

    void OnDisable()
    {
        if (inputActions != null)
            inputActions.Player.Disable();
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        playerAnimator = GetComponent<Animator>();

        if (playerAnimator == null)
        {
            Debug.LogWarning("PlayerMovement2D: No Animator found!");
        }

        if (rb == null)
        {
            Debug.LogWarning("PlayerMovement2D: Rigidbody2D component is missing on the player object. Movement will fall back to Transform.", this);
        }

        audioManager = AudioManager.GetInstance();

        if (audioManager == null)
        {
            Debug.LogWarning("PlayerMovement2D: AudioManager not found. Movement footsteps will not play.");
        }
    }

    void Update()
    {
        // Stop reading input during dash
        if (isDashing) return;

        if (inputActions == null)
        {
            return;
        }

        movement = inputActions.Player.Move.ReadValue<Vector2>();

        // Track if player is moving for sound effects
        isMoving = movement.magnitude > 0.1f;

        // Add this block for animation
        if (playerAnimator != null)
        {
            playerAnimator.SetBool("isMoving", isMoving);
        }

        // Play movement sound at intervals
        if (isMoving)
        {
            movementSoundTimer -= Time.deltaTime;
            if (movementSoundTimer <= 0f)
            {
                audioManager?.PlayerWalk();
                movementSoundTimer = movementSoundCooldown;
            }
        }
        else
        {
            movementSoundTimer = 0f;
        }
    }

    void FixedUpdate()
    {
        // Stop overriding velocity during dash
        if (isDashing) return;

        Vector2 delta = movement * moveSpeed * Time.fixedDeltaTime;

        if (rb != null)
        {
            rb.MovePosition(rb.position + delta);
        }
        else
        {
            transform.position += (Vector3)delta;
        }
    }

    void OnDestroy()
    {
        if (inputActions != null)
        {
            inputActions.Player.Disable();
            inputActions.Dispose();
        }
    }
}