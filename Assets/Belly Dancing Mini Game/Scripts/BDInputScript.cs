using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class BDInputScript : MonoBehaviour
{
    BellyDancingInput bellyDancingInput;

    public static bool isShiftPressed;
    public static bool is1Pressed;
    public static bool controlChest;
    public static Vector2 mousePos;

    void OnEnable()
    {
        bellyDancingInput.InputActionMap.Enable();
    }
    void OnDisable()
    {
        bellyDancingInput.InputActionMap.Disable();
    }
    void Awake()
    {
        bellyDancingInput = new BellyDancingInput();

        bellyDancingInput.InputActionMap.Shift.started += onShift;
        bellyDancingInput.InputActionMap.Shift.canceled += onShift;

        bellyDancingInput.InputActionMap.One.started += on1;
        bellyDancingInput.InputActionMap.One.canceled += on1;

        bellyDancingInput.InputActionMap.C.started += onC;

        bellyDancingInput.InputActionMap.MousePosition.started += onMouseInput;
        bellyDancingInput.InputActionMap.MousePosition.canceled += onMouseInput;
        bellyDancingInput.InputActionMap.MousePosition.performed += onMouseInput;
    }
    void onShift(InputAction.CallbackContext context)
    {
        isShiftPressed = context.ReadValueAsButton();
    }

    void on1(InputAction.CallbackContext context)
    {
        is1Pressed = context.ReadValueAsButton();
    }

    void onC(InputAction.CallbackContext context)
    {
        controlChest = !controlChest; // Toggle controlChest state on and off
    }

    void onMouseInput(InputAction.CallbackContext context)
    {
        mousePos = context.ReadValue<Vector2>();
    }
}
