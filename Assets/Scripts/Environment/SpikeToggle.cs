using System.Collections;
using UnityEngine;

public class SpikeToggle : MonoBehaviour
{
    [SerializeField] float visibleDuration = 3f;
    [SerializeField] float hiddenDuration = 3f;

    private SpriteRenderer[] sprites;
    private Collider2D[] colliders;
    private bool isVisible = true;

    void Start()
    {
        sprites = GetComponentsInChildren<SpriteRenderer>(includeInactive: true);
        colliders = GetComponentsInChildren<Collider2D>(includeInactive: true);

        StartCoroutine(ToggleSpikes());

    }

    IEnumerator ToggleSpikes()
    {
        while (true)
        {
            SetActiveState(isVisible);
            yield return new WaitForSeconds(isVisible ? visibleDuration : hiddenDuration);
            isVisible = !isVisible;
        }
    }

    private void SetActiveState(bool active)
    {
        foreach (var s in sprites)
            s.enabled = active;

        foreach (var c in colliders)
            c.enabled = active;
    }

}
