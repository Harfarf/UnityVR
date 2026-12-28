using UnityEngine;

public class InputsShowcase : MonoBehaviour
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
            InputManager.Instance.TrigerVibration(InputCommand.PrimaryButtonLeft);
        }
        else if (InputManager.Instance.IsPressed(InputCommand.PrimaryButtonRight))
        {
            primaryButtonGameobject.GetComponent<MeshRenderer>().material.color = Color.green;
            InputManager.Instance.TrigerVibration(InputCommand.PrimaryButtonRight);
        }
        else primaryButtonGameobject.GetComponent<MeshRenderer>().material.color = Color.white;


        if (InputManager.Instance.IsPressed(InputCommand.JoystickClickLeft))
        {
            joystickClickGameobject.GetComponent<MeshRenderer>().material.color = Color.green;
            InputManager.Instance.TrigerVibration(InputCommand.JoystickClickLeft);
        }
        else if (InputManager.Instance.IsPressed(InputCommand.JoystickClickRight))
        {
            joystickClickGameobject.GetComponent<MeshRenderer>().material.color = Color.green;
            InputManager.Instance.TrigerVibration(InputCommand.JoystickClickRight);
        }
        else joystickClickGameobject.GetComponent<MeshRenderer>().material.color = Color.white;


        gripGameobject.transform.localScale = new Vector3(1, InputManager.Instance.GetFloat(InputCommand.GripRight), 1);
        triggerGameobject.transform.localScale = new Vector3(1, InputManager.Instance.GetFloat(InputCommand.TriggerRight), 1);

        joystickGameobject.transform.localPosition = new Vector3(InputManager.Instance.GetVector2(InputCommand.JoystickLeft).x, 0, InputManager.Instance.GetVector2(InputCommand.JoystickLeft).y);

    }
}
