using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class FPScounter : MonoBehaviour
{
    [SerializeField] TextMeshPro fpsTextLabel;
    [SerializeField] TextMeshPro deviceInfoLabel;
    [SerializeField] InputActionReference inputToOpen; // Menu

    const int N = 30;
    readonly float[] times = new float[N];
    int i;


    void OnEnable()
    {
        inputToOpen.action.Enable();
        inputToOpen.action.performed += Toggle;
    }
    private void Start()
    {
        string deviceInfo = InputManager.Instance.GetDevice();
        deviceInfoLabel.text = deviceInfo;
    }


    void OnDisable() => inputToOpen.action.performed -= Toggle;


    void Toggle(InputAction.CallbackContext _) =>
    fpsTextLabel.enabled = !fpsTextLabel.enabled;


    void Update()
    {
        times[i++ % N] = Time.unscaledDeltaTime;
        float media = 0; foreach (var t in times) media += t;
        fpsTextLabel.text = $"{N / media:0} FPS";
    }
}
