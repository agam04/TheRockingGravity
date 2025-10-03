using UnityEngine;

public class GroundCheck : MonoBehaviour
{
    [SerializeField] private PlayerMoveController playerController;
    [SerializeField] private LayerMask groundMask;

    private int groundContactCount = 0;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if ((groundMask.value & (1 << other.gameObject.layer)) <= 0) return;
        groundContactCount++;
        if (playerController)
        {
            playerController.SetGrounded(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if ((groundMask.value & (1 << other.gameObject.layer)) <= 0) return;
        groundContactCount = Mathf.Max(0, groundContactCount - 1);
        if (groundContactCount == 0 && playerController)
        {
            playerController.SetGrounded(false);
        }
    }
}