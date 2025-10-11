using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(SpriteRenderer))]
public class PaperLabelSetup : MonoBehaviour
{
    [Header("Label text")]
    [SerializeField] string text = "JOB APPLICATION";
    [SerializeField] float canvasScale = 0.12f;     // overall size of the label
    [SerializeField] Vector3 localOffset = new(0f, 0f, -0.01f); // a hair in front

    void Awake()
    {
        var paperSR = GetComponent<SpriteRenderer>();
        if (!paperSR) { Debug.LogWarning("PaperLabelSetup: No SpriteRenderer"); return; }

        // reuse if already created
        var existing = transform.Find("LabelCanvas");
        Canvas canvas;
        if (existing == null)
        {
            var go = new GameObject("LabelCanvas");
            go.transform.SetParent(transform, false);
            go.transform.localPosition = localOffset;
            go.transform.localRotation = Quaternion.identity;
            go.transform.localScale = Vector3.one * canvasScale;

            canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.sortingLayerID = paperSR.sortingLayerID;
            canvas.sortingOrder = paperSR.sortingOrder + 1;

            go.AddComponent<CanvasScaler>();
            go.AddComponent<GraphicRaycaster>();

            // TMP UI text
            var textGO = new GameObject("LabelText");
            textGO.transform.SetParent(go.transform, false);
            var rect = textGO.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(500, 200); // generous; we scale canvas anyway

            var tmp = textGO.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.enableWordWrapping = false;
            tmp.fontSize = 64; // big, then scaled down by canvasScale
            tmp.color = Color.black;
        }
        else
        {
            // ensure sorting stays above the paper if you changed orders at runtime
            canvas = existing.GetComponent<Canvas>();
            canvas.sortingLayerID = paperSR.sortingLayerID;
            canvas.sortingOrder = paperSR.sortingOrder + 1;
            existing.localPosition = localOffset;
        }
    }
}
