using UnityEngine;

public class MovingPlatform2 : MonoBehaviour
{

    public float speed = 1.5f;         
    public float distance = 3f;        

    private Vector3 startPos;
    private int direction = -1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.right * speed * direction * Time.deltaTime);

        if (Vector3.Distance(startPos, transform.position) >= distance)
        {
            direction *= -1;  

        }
    }
}
