using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Haptics;

public class InputStation : MonoBehaviour
{
    [Header("Table Items")]
    [SerializeField] GameObject triggerGameobject;
    [SerializeField] GameObject gripGameobject;
    [SerializeField] GameObject primaryButtonGameobject;
    [SerializeField] GameObject joystickGameobject;
    [SerializeField] GameObject joystickClickGameobject;


    private void Update()
    {
        if (InputManager.Instance.IsPressed(InputCommand.PrimaryButtonLeft))
        {
            primaryButtonGameobject.GetComponent<MeshRenderer>().material.color = Color.green;
            InputManager.Instance.TrigerVibration(InputCommand.PrimaryButtonLeft, VibrationType.Pulse);
        }
        else if (InputManager.Instance.IsPressed(InputCommand.PrimaryButtonRight))
        {
            primaryButtonGameobject.GetComponent<MeshRenderer>().material.color = Color.green;
            InputManager.Instance.TrigerVibration(InputCommand.PrimaryButtonRight, VibrationType.Pulse);
        }
        else primaryButtonGameobject.GetComponent<MeshRenderer>().material.color = Color.white;


        if(InputManager.Instance.IsPressed(InputCommand.JoystickClickLeft))
        {
            joystickClickGameobject.GetComponent<MeshRenderer>().material.color = Color.green;
            InputManager.Instance.TrigerVibration(InputCommand.JoystickClickLeft, VibrationType.Pulse);
        }
        else if (InputManager.Instance.IsPressed(InputCommand.JoystickClickRight))
        {
            joystickClickGameobject.GetComponent<MeshRenderer>().material.color = Color.green;
            InputManager.Instance.TrigerVibration(InputCommand.JoystickClickRight, VibrationType.Pulse);
        }
        else joystickClickGameobject.GetComponent<MeshRenderer>().material.color = Color.white;


        gripGameobject.transform.localScale = new Vector3(0, InputManager.Instance.GetFloat(InputCommand.GripRight), 0);
        triggerGameobject.transform.localScale = new Vector3(0, InputManager.Instance.GetFloat(InputCommand.TriggerRight), 0);

        joystickGameobject.transform.localPosition = new Vector3(InputManager.Instance.GetVector2(InputCommand.JoystickRight).x, 0, InputManager.Instance.GetVector2(InputCommand.JoystickRight).y);

    }

}
