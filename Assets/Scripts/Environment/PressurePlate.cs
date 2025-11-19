using UnityEngine;

public class PressurePlate : MonoBehaviour
{
    [Header("Controlled Walls")]
    public MovingWall[] walls;

    private bool isActivated = false;

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Rock"))
        {
            isActivated = true;
            foreach (var wall in walls)
                wall.ActivateWall();
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Rock"))
        {
            isActivated = false;
            foreach (var wall in walls)
                wall.DeactivateWall();
        }
    }

}
