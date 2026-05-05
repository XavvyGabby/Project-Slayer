using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponManager : MonoBehaviour
{
    [Header("Weapons")]
    public GameObject spear;
    public GameObject sword;
    public GameObject bow;

    private int currentWeapon = 0;
    // 0 = Spear, 1 = Sword, 2 = Bow

    private InputSystem_Actions inputActions;

     // Cache script references
    private Spear spearScript;
    private SwordSwing swordScript;
    private BowAttack bowScript;

    void Awake()
    {
        inputActions = new InputSystem_Actions();

        spearScript = spear.GetComponent<Spear>();
        swordScript = sword.GetComponent<SwordSwing>();
        bowScript = bow.GetComponent<BowAttack>();

        // Confirm scripts were found
        if (spearScript == null) Debug.LogError("WeaponManager: Spear script not found!");
        if (swordScript == null) Debug.LogError("WeaponManager: Sword script not found!");
        if (bowScript == null) Debug.LogError("WeaponManager: Bow script not found!");

        if (spearScript != null) spearScript.enabled = false;
        if (swordScript != null) swordScript.enabled = false;
        if (bowScript != null) bowScript.enabled = false;
    }

    void OnEnable() { inputActions.Player.Enable(); }
    void OnDisable() { inputActions.Player.Disable(); }

    void Start()
    {
        // Start with spear equipped
        EquipWeapon(0);
    }

    void Update()
    {
        float scroll = Mouse.current.scroll.ReadValue().y;
        if (scroll > 0f) SwitchWeapon(1);
        else if (scroll < 0f) SwitchWeapon(-1);

        if (Keyboard.current.digit1Key.wasPressedThisFrame) EquipWeapon(0);
        if (Keyboard.current.digit2Key.wasPressedThisFrame) EquipWeapon(1);
        if (Keyboard.current.digit3Key.wasPressedThisFrame) EquipWeapon(2);
    }

    void SwitchWeapon(int direction)
    {
        currentWeapon += direction;

        // Wrap around
        if (currentWeapon > 2) currentWeapon = 0;
        if (currentWeapon < 0) currentWeapon = 2;

        EquipWeapon(currentWeapon);
    }

    void EquipWeapon(int index)
    {
        currentWeapon = index;

        // Disable all using cached references
        if (spearScript != null) spearScript.enabled = false;
        if (swordScript != null) swordScript.enabled = false;
        if (bowScript != null) bowScript.enabled = false;

        // Hide all sprites
        if (spear != null) spear.GetComponent<SpriteRenderer>().enabled = false;
        if (sword != null) sword.GetComponent<SpriteRenderer>().enabled = false;
        if (bow != null) bow.GetComponent<SpriteRenderer>().enabled = false;

        // Enable only selected
        switch (currentWeapon)
        {
            case 0:
                if (spearScript != null) spearScript.enabled = true;
                if (spear != null) spear.GetComponent<SpriteRenderer>().enabled = true;
                Debug.Log("Equipped: Spear");
                break;
            case 1:
                if (swordScript != null) swordScript.enabled = true;
                if (sword != null) sword.GetComponent<SpriteRenderer>().enabled = true;
                Debug.Log("Equipped: Sword");
                break;
            case 2:
                if (bowScript != null) bowScript.enabled = true;
                //Bow sprite is handled by BowAttack script, so we only enable it if the script is present
                if (bow != null) bow.GetComponent<SpriteRenderer>().enabled = true;
                Debug.Log("Equipped: Bow");
                break;
        }
    }
}