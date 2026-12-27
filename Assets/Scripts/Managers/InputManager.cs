using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Haptics;
using static UnityEngine.XR.Interaction.Toolkit.Inputs.Haptics.HapticsUtility;

[System.Serializable]
public enum InputCommand
{
    TriggerRight = 0,
    GripRight = 1,
    PrimaryButtonRight = 2,
    JoystickRight = 3,
    JoystickClickRight = 4,
    TriggerLeft = 5,
    GripLeft = 6,
    PrimaryButtonLeft = 7,
    JoystickLeft = 8,
    JoystickClickLeft = 9,
    OpenMenu = 10,
    SecondaryButtonRight = 11,
    SecondaryButtonLeft = 12,
}

public enum XRController
{
    Left,
    Right
}
public enum  VibrationType
{
    Pulse,
    Heartbeat,
    Ramp
}

public class InputManager : Singleton<InputManager>
{
    [SerializeField] private PlayerInput playerInput;
    internal bool inputEnabled = true;


    private InputAction triggerRightInputAction;
    private InputAction gripRightInputAction;
    private InputAction primaryButtonRightInputAction;
    private InputAction joystickRightInputAction;
    private InputAction joystickClickRightInputAction;
    private InputAction triggerLeftInputAction;
    private InputAction gripLeftInputAction;
    private InputAction primaryButtonLeftInputAction;
    private InputAction joystickLeftInputAction;
    private InputAction joystickClickLeftInputAction;
    private InputAction openMenuInputAction;
    private InputAction secondaryButtonRightInputAction;
    private InputAction secondaryButtonLeftInputAction;



    [Header("XR controllers")]
    [SerializeField] private GameObject rightController;
    [SerializeField] private GameObject leftController;



    private void OnEnable()
    {
        InitInputActions();
    }

    private void InitInputActions()
    {
        triggerRightInputAction = playerInput.actions["TriggerRight"];
        gripRightInputAction = playerInput.actions["GripRight"];
        primaryButtonRightInputAction = playerInput.actions["PrimaryButtonRight"];
        joystickRightInputAction = playerInput.actions["JoystickRight"];
        joystickClickRightInputAction = playerInput.actions["JoystickClickRight"];
        triggerLeftInputAction = playerInput.actions["TriggerLeft"];
        gripLeftInputAction = playerInput.actions["GripLeft"];
        primaryButtonLeftInputAction = playerInput.actions["PrimaryButtonLeft"];
        joystickLeftInputAction = playerInput.actions["JoystickLeft"];
        joystickClickLeftInputAction = playerInput.actions["JoystickClickLeft"];
        openMenuInputAction = playerInput.actions["OpenMenu"];
        secondaryButtonRightInputAction = playerInput.actions["SecondaryButtonRight"];
        secondaryButtonLeftInputAction = playerInput.actions["SecondaryButtonLeft"];
    }

    public bool GetInput(InputCommand inputCommand)
    {
        if (!inputEnabled) return false;

        switch (inputCommand)
        {
            case InputCommand.TriggerRight:
                return triggerRightInputAction.triggered;
            case InputCommand.GripRight:
                return gripRightInputAction.triggered;
            case InputCommand.PrimaryButtonRight:
                return primaryButtonRightInputAction.triggered;
            case InputCommand.JoystickRight:
                return joystickRightInputAction.triggered;
            case InputCommand.JoystickClickRight:
                return joystickClickRightInputAction.triggered;
            case InputCommand.TriggerLeft:
                return triggerLeftInputAction.triggered;
            case InputCommand.GripLeft:
                return gripLeftInputAction.triggered;
            case InputCommand.PrimaryButtonLeft:
                return primaryButtonLeftInputAction.triggered;
            case InputCommand.JoystickLeft:
                return joystickLeftInputAction.triggered;
            case InputCommand.JoystickClickLeft:
                return joystickClickLeftInputAction.triggered;
            case InputCommand.OpenMenu:
                return openMenuInputAction.triggered;
            case InputCommand.SecondaryButtonRight:
                return secondaryButtonRightInputAction.triggered;
            case InputCommand.SecondaryButtonLeft:
                return secondaryButtonLeftInputAction.triggered;
            default:
                return false;

        }
    }

    public float GetFloat(InputCommand inputCommand)
    {
        if (!inputEnabled) return 0;

        switch (inputCommand)
        {
            case InputCommand.TriggerRight:
                return triggerRightInputAction.ReadValue<float>();
            case InputCommand.GripRight:
                return gripRightInputAction.ReadValue<float>();
            case InputCommand.TriggerLeft:
                return triggerLeftInputAction.ReadValue<float>();
            case InputCommand.GripLeft:
                return gripLeftInputAction.ReadValue<float>();
            default:
                return 0;
        }
    }

    public Vector2 GetVector2(InputCommand inputCommand)
    {
        if (!inputEnabled) return Vector2.zero;

        switch (inputCommand)
        {
            case InputCommand.JoystickRight:
                return joystickRightInputAction.ReadValue<Vector2>();
            case InputCommand.JoystickLeft:
                return joystickLeftInputAction.ReadValue<Vector2>();
            default:
                return Vector2.zero;
        }
    }

    public bool IsPressed(InputCommand inputCommand)
    {
        if (!inputEnabled) return false;

        switch (inputCommand)
        {
            case InputCommand.PrimaryButtonRight:
                return primaryButtonRightInputAction.IsPressed();
            case InputCommand.JoystickClickRight:
                return joystickClickRightInputAction.IsPressed();
            case InputCommand.PrimaryButtonLeft:
                return primaryButtonLeftInputAction.IsPressed();
            case InputCommand.JoystickClickLeft:
                return joystickClickLeftInputAction.IsPressed();
            case InputCommand.SecondaryButtonRight:
                return secondaryButtonRightInputAction.IsPressed();
            case InputCommand.SecondaryButtonLeft:
                return secondaryButtonLeftInputAction.IsPressed();
            default:
                return false;
        }
    }







    public void TriggerVibration(float amplitude)
    {
        amplitude = Mathf.Clamp01(amplitude);
        rightController.GetComponent<HapticImpulsePlayer>().SendHapticImpulse(amplitude, 0.1f);
        leftController.GetComponent<HapticImpulsePlayer>().SendHapticImpulse(amplitude, 0.1f);
    }

    public void LongVibration()
    {
        rightController.GetComponent<HapticImpulsePlayer>().SendHapticImpulse(0.8f, 0.6f);
        leftController.GetComponent<HapticImpulsePlayer>().SendHapticImpulse(0.8f, 0.6f);
    }
    public void TrigerVibration(InputCommand command, VibrationType vibrationType)
    {
        XRController controller = GetControllerByInput(command);
        switch (vibrationType)
        {
            case VibrationType.Pulse:
                if (controller == XRController.Right) rightController.GetComponent<HapticImpulsePlayer>().SendHapticImpulse(0.5f, 0.1f);
                else leftController.GetComponent<HapticImpulsePlayer>().SendHapticImpulse(0.5f, 0.1f);
            break;
            case VibrationType.Heartbeat:
                
            break;
            case VibrationType.Ramp:
                
            break;
        }

        //try
        //{
        //    await ExecuteVibration();
        //}
        //catch (OperationCanceledException) {}
    }








    XRController GetControllerByInput(InputCommand command)
    {
        if (command == InputCommand.TriggerRight || command == InputCommand.GripRight || command == InputCommand.PrimaryButtonRight || command == InputCommand.SecondaryButtonRight || command == InputCommand.JoystickRight || command == InputCommand.JoystickClickRight)
        {
            return XRController.Right;
        }
        else if (command == InputCommand.TriggerLeft || command == InputCommand.GripLeft || command == InputCommand.PrimaryButtonLeft || command == InputCommand.SecondaryButtonLeft || command == InputCommand.JoystickLeft || command == InputCommand.JoystickClickLeft)
        {
            return XRController.Left;
        }

        return XRController.Right;
    }

    public string GetDevice()
    {
        string model = SystemInfo.deviceModel;
        var controller = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
        string controllerName = controller.isValid ? controller.name : "Unknown";

        var displays = new List<XRDisplaySubsystem>();
        SubsystemManager.GetSubsystems(displays);
        float hz = 0;

        if (displays.Count > 0) displays[0].TryGetDisplayRefreshRate(out hz);
        string deviceInfo = $"Modelo: {model} · Mando: {controllerName} · {hz} Hz";
        return deviceInfo;
    }


}
