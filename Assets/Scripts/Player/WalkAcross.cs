using UnityEngine;

public class WalkAcross : MonoBehaviour
{
    public float speed = 4f;

    public float jumpHeight = 2f;        // How high the character jumps
    public float jumpDuration = 0.5f;    // Duration of the jump animation
    public float jumpInterval = 2f;      // Jump every 3 seconds

    private bool isJumping = false;
    private float jumpTimer = 0f;
    private float intervalTimer = 0f;

    private float originalY;

    void Start()
    {
        // Store the starting Y position
        originalY = transform.position.y;
    }

    void Update()
    {
        // Move continuously to the right
        transform.Translate(Vector3.right * speed * Time.deltaTime);

        // Count time between jumps
        intervalTimer += Time.deltaTime;

        // Start jump when interval reaches jumpInterval
        if (!isJumping && intervalTimer >= jumpInterval)
        {
            isJumping = true;
            jumpTimer = 0f;
            intervalTimer = 0f;
        }

        // Jump motion (parabolic)
        if (isJumping)
        {
            jumpTimer += Time.deltaTime;
            float t = jumpTimer / jumpDuration;

            // Parabola: highest point at t = 0.5
            float height = jumpHeight * (1 - Mathf.Pow((t - 0.5f) * 2f, 2f));

            // Update Y position based on the jump curve
            Vector3 pos = transform.position;
            pos.y = originalY + height;
            transform.position = pos;

            // End jump after duration
            if (jumpTimer >= jumpDuration)
            {
                isJumping = false;

                // Reset to original ground height
                transform.position = new Vector3(transform.position.x, originalY, transform.position.z);
            }
        }
    }
}
