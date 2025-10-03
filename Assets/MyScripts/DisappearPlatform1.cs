using UnityEngine;
using System.Collections;

public class AlternatePlatforms : MonoBehaviour
{
    public GameObject platformA;
    public GameObject platformB;
    public float switchTime = 2f;        // How long each platform stays visible
    public float warningDuration = 0.8f; // How long it blinks before disappearing

    private SpriteRenderer srA, srB;
    private Collider2D colA, colB;

    void Start()
    {
        srA = platformA.GetComponent<SpriteRenderer>();
        srB = platformB.GetComponent<SpriteRenderer>();
        colA = platformA.GetComponent<Collider2D>();
        colB = platformB.GetComponent<Collider2D>();


        srA.enabled = true; colA.enabled = true;
        srB.enabled = false; colB.enabled = false;

        StartCoroutine(SwitchPlatforms());
    }

    IEnumerator SwitchPlatforms()
    {
        while (true)
        {
            yield return StartCoroutine(DoSwitch(srA, colA, srB, colB));
            yield return StartCoroutine(DoSwitch(srB, colB, srA, colA));
        }
    }

    IEnumerator DoSwitch(SpriteRenderer currentSR, Collider2D currentCol,
                         SpriteRenderer nextSR, Collider2D nextCol)
    {

        yield return new WaitForSeconds(switchTime - warningDuration);


        float timer = 0f;
        float blinkInterval = 0.2f; 

        while (timer < warningDuration)
        {
            currentSR.color = (currentSR.color == Color.red) ? Color.white : Color.red;
            timer += blinkInterval;
            yield return new WaitForSeconds(blinkInterval);
        }


        nextSR.enabled = true;
        nextCol.enabled = true;

        currentSR.color = Color.yellow;
        currentSR.enabled = false;
        currentCol.enabled = false;
    }
}
