using UnityEngine;
using System.Collections;

public class DisappearPlatformOnTouch : MonoBehaviour
{

    [SerializeField] float delayBeforeDisappear = 3f;
    [SerializeField] float hiddenDuration = 3f;

    SpriteRenderer sprite;
    Collider2D col;
    bool isTriggered = false;

    void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player") && !isTriggered)
        {
            StartCoroutine(DisappearAndReappear());
        }
    }

    IEnumerator DisappearAndReappear()
    {
        isTriggered = true;

        yield return new WaitForSeconds(delayBeforeDisappear);

        sprite.enabled = false;
        col.enabled = false;

        yield return new WaitForSeconds(hiddenDuration);

        sprite.enabled = true;
        col.enabled = true;

        isTriggered = false;
    }

}
