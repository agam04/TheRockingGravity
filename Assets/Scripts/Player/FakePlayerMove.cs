using UnityEngine;

public class FakePlayerMove : MonoBehaviour
{
    public float speed = 3f;

    void Update()
    {
        // Move right continuously
        transform.Translate(Vector3.right * speed * Time.deltaTime);
    }
}
