using UnityEngine;

public class MovingWall : MonoBehaviour
{
    public Vector3 moveOffset = new Vector3(0, 3f, 0); // move up by 3 units
    public float moveSpeed = 2f;

    public float fallDelay = 2f;

    private Vector3 startPos;
    private Vector3 targetPos;
    private bool isActive = false;
    private bool isReturning = false;

    private void Start()
    {
        startPos = transform.position;
        targetPos = startPos;
    }

    public void ActivateWall()
    {
        StopAllCoroutines();
        targetPos = startPos + moveOffset;
        isActive = true;
        isReturning = false;

    }

    public void DeactivateWall()
    {
        if (isActive)
        {
            StartCoroutine(DelayBeforeReturn());
        }
    }

    private System.Collections.IEnumerator DelayBeforeReturn()
    {
        isReturning = true;
        yield return new WaitForSeconds(fallDelay);
        targetPos = startPos;
        isActive = false;
    }

    private void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);
    }

}
