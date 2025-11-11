using UnityEngine;

public class MovingWall : MonoBehaviour
{
    public Vector3 moveOffset = new Vector3(0, 3f, 0); // move up by 3 units
    public float moveSpeed = 2f;

    private Vector3 startPos;
    private Vector3 targetPos;
    private bool isMovingUp = false;

    private void Start()
    {
        startPos = transform.position;
        targetPos = startPos;
    }

    public void ActivateWall()
    {
        targetPos = startPos + moveOffset;
        isMovingUp = true;
    }

    public void DeactivateWall()
    {
        targetPos = startPos;
        isMovingUp = false;
    }

    private void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);
    }
}
