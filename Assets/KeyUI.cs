using System;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class KeyUI
{
    [Tooltip("For your reference only (not used in code).")]
    public string label = "Left";

    [Tooltip("Graphic (Image/Text/TMP's Graphic) to highlight when keys are pressed.")]
    public Graphic graphic;

    [Tooltip("One or more keys that should highlight this UI element.")]
    public KeyCode[] keys = new KeyCode[] { KeyCode.A, KeyCode.LeftArrow };

    [Tooltip("Override highlight color (leave transparent to use default).")]
    public Color pressColor = new Color(0, 0, 0, 0); // transparent = use default

    [Tooltip("Override highlight scale (<= 0 to use default).")]
    public float pressScale = 0f;

    [HideInInspector] public Color originalColor;
    [HideInInspector] public Vector3 originalScale;
    [HideInInspector] public int activePresses; // how many mapped keys currently held
    [HideInInspector] public bool initialized;
}