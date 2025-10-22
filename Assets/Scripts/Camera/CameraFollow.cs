using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Follow Settings")]
    public Transform player;
    public float followSpeed = 10f; // 더 빠르게 설정
    public Vector3 offset = new Vector3(0, 0, -10);
    
    [Header("Boundaries")]
    public bool useBoundaries = false; // 경계 사용 여부
    public float minX = -50f; // 넓게 설정
    public float maxX = 50f;
    public float minY = -20f;
    public float maxY = 20f;
    
    [Header("Debug")]
    public bool showDebugInfo = true;
    
    void LateUpdate()
    {
        if (player == null)
        {
            Debug.LogWarning("CameraFollow: Player is not assigned!");
            return;
        }
        
        // Calculate desired position
        Vector3 desiredPosition = player.position + offset;
        
        // Debug info
        if (showDebugInfo)
        {
            //Debug.Log($"Player pos: {player.position}, Desired pos: {desiredPosition}");
        }
        
        // Optional boundaries
        if (useBoundaries)
        {
            desiredPosition.x = Mathf.Clamp(desiredPosition.x, minX, maxX);
            desiredPosition.y = Mathf.Clamp(desiredPosition.y, minY, maxY);
        }
        
        desiredPosition.z = -10; // Keep camera Z position
        
        // Smoothly move camera (or instantly for testing)
        if (followSpeed <= 0)
        {
            // Instant follow
            transform.position = desiredPosition;
        }
        else
        {
            // Smooth follow
            transform.position = Vector3.Lerp(transform.position, desiredPosition, followSpeed * Time.deltaTime);
        }
        
        // Debug current positions
        if (showDebugInfo)
        {
            //Debug.Log($"Camera pos: {transform.position}");
        }
    }
    
    void OnDrawGizmosSelected()
    {
        if (!useBoundaries) return;
        
        // Draw boundary box
        Gizmos.color = Color.yellow;
        Vector3 center = new Vector3((minX + maxX) / 2f, (minY + maxY) / 2f, 0);
        Vector3 size = new Vector3(maxX - minX, maxY - minY, 1);
        Gizmos.DrawWireCube(center, size);
    }
}