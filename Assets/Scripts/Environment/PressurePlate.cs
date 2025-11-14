using UnityEngine;

public class PressurePlate : MonoBehaviour
{
    public MovingWall wall;
    private bool isActivated = false;

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Rock"))
        {
            wall.ActivateWall();
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Rock"))
        {
            wall.DeactivateWall();
        }
    }

}
