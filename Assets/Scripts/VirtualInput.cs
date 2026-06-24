using UnityEngine;

public static class VirtualInput
{
    public static bool aiControlled = false;

    // Simulated states updated by the AI script
    public static Vector2 simulatedMouseDelta;
    public static bool wPressed;
    public static bool sPressed;
    public static bool aPressed;
    public static bool dPressed;
    public static bool spaceWasPressed;
    public static bool shiftPressed;

    // Emulated New Input System wrappers
    public static Vector2 GetMouseDelta() => aiControlled ? simulatedMouseDelta : UnityEngine.InputSystem.Mouse.current.delta.ReadValue();
    public static bool IsWPressed() => aiControlled ? wPressed : UnityEngine.InputSystem.Keyboard.current.wKey.isPressed;
    public static bool IsSPressed() => aiControlled ? sPressed : UnityEngine.InputSystem.Keyboard.current.sKey.isPressed;
    public static bool IsAPressed() => aiControlled ? aPressed : UnityEngine.InputSystem.Keyboard.current.aKey.isPressed;
    public static bool IsDPressed() => aiControlled ? dPressed : UnityEngine.InputSystem.Keyboard.current.dKey.isPressed;
    public static bool IsSpacePressedThisFrame() => aiControlled ? spaceWasPressed : UnityEngine.InputSystem.Keyboard.current.spaceKey.wasPressedThisFrame;
    public static bool IsShiftPressed() => aiControlled ? shiftPressed : UnityEngine.InputSystem.Keyboard.current.leftShiftKey.isPressed;
}