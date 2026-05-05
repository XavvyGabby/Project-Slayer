using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    public Transform player;

    [Header("Follow Settings")]
    public float smoothSpeed = 5f;        // Higher = snappier, Lower = floatier
    public Vector3 offset = new Vector3(0f, 0f, -10f); // Z must stay at -10 for 2D!

    void LateUpdate()
    {
        if (player == null) return;

        // Target position = player position + offset
        Vector3 targetPosition = new Vector3(
            player.position.x,
            player.position.y,
            -10f  // Always keep camera at -10 on Z axis in 2D
        );

        // Smoothly move camera toward the player
        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            smoothSpeed * Time.deltaTime
        );
    }
}