using UnityEngine;

public static class GameInput
{
    // ---- Movement axes ----
    public static float GetHorizontal()
    {
        float left = (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) ? -1f : 0f;
        float right = (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) ? 1f : 0f;
        return left + right;
    }

    public static float GetVertical()
    {
        float up = (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) ? 1f : 0f;
        float down = (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) ? -1f : 0f;
        return up + down;
    }

    // ---- Jump (Space / W / UpArrow) ----
    public static bool JumpPressed()
    {
        return Input.GetKeyDown(KeyCode.Space) ||
               Input.GetKeyDown(KeyCode.W) ||
               Input.GetKeyDown(KeyCode.UpArrow);
    }

    public static bool JumpReleased()
    {
        return Input.GetKeyUp(KeyCode.Space) ||
               Input.GetKeyUp(KeyCode.W) ||
               Input.GetKeyUp(KeyCode.UpArrow);
    }

    // ---- Gravity + Top-down keys (E / Q) ----
    public static bool GravityTogglePressed()
    {
        return Input.GetKeyDown(KeyCode.E);
    }

    public static bool TopDownTogglePressed()
    {
        return Input.GetKeyDown(KeyCode.Q);
    }

    // ---- Rock placement (R) ----
    public static bool RockPlacePressed()
    {
        return Input.GetKeyDown(KeyCode.R);
    }
}
