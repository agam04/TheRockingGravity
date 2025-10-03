using UnityEngine;

public class ElevatorPlatform : MonoBehaviour
{
    public float speed = 2f;        // How fast the platform moves
    public float distance = 8f;     // How far the platform travels from its start position

    private Vector3 startPos;       // The starting position of the platform
    private int direction = 1;      // Current moving direction (1 = up, -1 = down)

    void Start()
    {
        // Store the starting position when the game begins
        startPos = transform.position;
    }

    void Update()
    {
        // Move the platform up or down every frame
        transform.Translate(Vector3.up * speed * direction * Time.deltaTime);

        // If the platform has reached the max distance, reverse direction
        if (Vector3.Distance(startPos, transform.position) >= distance)
        {
            direction *= -1; // Switch between going up and down

        }
    }
}
