using UnityEngine;
using UnityEngine.InputSystem;

// The single place where Touch Plus controller buttons are bound.
public static class ControllerInput
{
    const string L = "<XRController>{LeftHand}/", R = "<XRController>{RightHand}/";

    public static readonly InputAction Move = Value(L + "thumbstick");
    public static readonly InputAction Turn = Value(R + "thumbstick");
    public static readonly InputAction Menu = Button(L + "{MenuButton}");        // left menu button
    public static readonly InputAction ToggleMove = Button(L + "primaryButton");  // X
    public static readonly InputAction CycleSpeed = Button(L + "secondaryButton");// Y
    public static readonly InputAction Confirm = Button(R + "primaryButton");     // A
    public static readonly InputAction Back = Button(R + "secondaryButton");      // B
    public static readonly InputAction Trigger = Button(R + "triggerPressed");

    static InputAction Value(string path) => Enabled(new InputAction(type: InputActionType.Value, binding: path));
    static InputAction Button(string path) => Enabled(new InputAction(type: InputActionType.Button, binding: path));

    static InputAction Enabled(InputAction action)
    {
        action.Enable();
        return action;
    }
}
