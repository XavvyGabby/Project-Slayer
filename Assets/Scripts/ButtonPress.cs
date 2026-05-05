using UnityEngine;

public class ButtonPress : MonoBehaviour
{
    public string zoneName = "Zone";

    // Fires when the player enters the zone
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Entered: " + zoneName);
        }
    }

    // Fires when the player leaves the zone
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Exited: " + zoneName);
        }
    }
}
