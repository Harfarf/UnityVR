using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Haptics;

public class InputStation : MonoBehaviour
{
    [Header("Table Items")]
    [SerializeField] GameObject trigger;
    [SerializeField] GameObject grip;
    [SerializeField] GameObject primaryButton;
    [SerializeField] GameObject joystick;
    [SerializeField] GameObject joystickClick;


    private void Update()
    {
        if (InputManager.Instance.IsPressed(InputCommand.PrimaryButtonLeft))
        {
            primaryButton.GetComponent<MeshRenderer>().material.color = Color.green;
            InputManager.Instance.TrigerVibration(InputCommand.PrimaryButtonLeft, VibrationType.Pulse);
        }
        else if (InputManager.Instance.IsPressed(InputCommand.PrimaryButtonRight))
        {
            primaryButton.GetComponent<MeshRenderer>().material.color = Color.green;
            InputManager.Instance.TrigerVibration(InputCommand.PrimaryButtonRight, VibrationType.Pulse);
        }
        else primaryButton.GetComponent<MeshRenderer>().material.color = Color.white;


        if(InputManager.Instance.IsPressed(InputCommand.JoystickClickLeft))
        {
            joystickClick.GetComponent<MeshRenderer>().material.color = Color.green;
            InputManager.Instance.TrigerVibration(InputCommand.JoystickClickLeft, VibrationType.Pulse);
        }
        else if (InputManager.Instance.IsPressed(InputCommand.JoystickClickRight))
        {
            joystickClick.GetComponent<MeshRenderer>().material.color = Color.green;
            InputManager.Instance.TrigerVibration(InputCommand.JoystickClickRight, VibrationType.Pulse);
        }
        else joystickClick.GetComponent<MeshRenderer>().material.color = Color.white;


        grip.transform.localScale = new Vector3(0, InputManager.Instance.GetFloat(InputCommand.GripRight), 0);
        trigger.transform.localScale = new Vector3(0, InputManager.Instance.GetFloat(InputCommand.TriggerRight), 0);

        joystick.transform.localPosition = new Vector3(InputManager.Instance.GetVector2(InputCommand.JoystickRight).x, 0, InputManager.Instance.GetVector2(InputCommand.JoystickRight).y);

    }

}
