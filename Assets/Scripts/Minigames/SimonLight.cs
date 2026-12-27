using UnityEngine;

public class SimonLight : MonoBehaviour
{
    [SerializeField] private Color emissionColor = Color.white;

    private Material panelMaterial;
    private AudioSource audioSource;
    private GameObject lightObject;

    private void Awake()
    {
        panelMaterial = GetComponent<MeshRenderer>().material;
        audioSource = GetComponentInChildren<AudioSource>(true);
        Light pointLight = GetComponentInChildren<Light>(true);
        if (pointLight != null) lightObject = pointLight.gameObject;
        TurnOff();
    }

    public async Awaitable TurnOn(float duration)
    {
        panelMaterial.EnableKeyword("_EMISSION");
        panelMaterial.SetColor("_EmissionColor", emissionColor * 2f);
        if (lightObject != null) lightObject.SetActive(true);
        if (audioSource != null) audioSource.Play();

        await Awaitable.WaitForSecondsAsync(duration);

        TurnOff();
    }

    public void TurnOff()
    {
        panelMaterial.SetColor("_EmissionColor", Color.black);
        if (lightObject != null) lightObject.SetActive(false);
    }
}
