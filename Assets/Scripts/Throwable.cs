using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit.Interactables;


[System.Serializable]
public struct CollisionEvent
{
    public string collisionName;
    public UnityEvent collisionEvent;
}


[RequireComponent(typeof(Collider))]
public class Throwable : MonoBehaviour
{
    private string floorTag = "Floor";
    private Vector3 initialPosition;
    private Quaternion initialRotation;
    private bool canCollide = true;
    private bool hasBeenGrabbed;
    private bool hasBeenReleased;
    private bool hitTarget;
    public bool IsThrowFinished { get; private set; }
    private AudioSource audioSource;

    [SerializeField] private bool hasVibration = true;
    public CollisionEvent[] collisionEvents;



    private void Awake()
    {
        initialPosition = transform.position;
        initialRotation = transform.rotation;
        audioSource = GetComponent<AudioSource>();
        if (audioSource != null && audioSource.clip != null) audioSource.clip.LoadAudioData();
        XRGrabInteractable grab = GetComponent<XRGrabInteractable>();
        if (grab != null)
        {
            grab.selectEntered.AddListener(_ => hasBeenGrabbed = true);
            grab.selectExited.AddListener(_ =>
            {
                if (hasBeenGrabbed) hasBeenReleased = true;
                if (hasBeenReleased && hitTarget) IsThrowFinished = true;
            });
        }
    }

    public void ResetThrow()
    {
        XRGrabInteractable grab = GetComponent<XRGrabInteractable>();
        if (grab != null && grab.isSelected)
        {
            grab.interactionManager.CancelInteractableSelection((IXRSelectInteractable)grab);
        }

        transform.SetPositionAndRotation(initialPosition, initialRotation);
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        canCollide = true;
        hasBeenGrabbed = false;
        hasBeenReleased = false;
        hitTarget = false;
        IsThrowFinished = false;

        Collider col = GetComponent<Collider>();
        if (col != null) col.enabled = true;
        foreach (MeshRenderer meshRenderer in GetComponentsInChildren<MeshRenderer>())
        {
            meshRenderer.enabled = true;
        }
    }

    public void Pop()
    {
        if (audioSource != null) audioSource.Play();

        foreach (MeshRenderer meshRenderer in GetComponentsInChildren<MeshRenderer>())
        {
            meshRenderer.enabled = false;
        }

        Collider col = GetComponent<Collider>();
        if (col != null) col.enabled = false;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.CompareTag(floorTag) && hasBeenGrabbed)
        {
            float speed = collision.relativeVelocity.magnitude;
            if (speed >= 0.4f)
            {
                float strength = Mathf.Clamp01(speed / 8f);
                if (hasVibration) InputManager.Instance.TriggerVibration(strength);
            }
        }

        if (hasBeenGrabbed)
        {
            float speed = collision.relativeVelocity.magnitude;
            if (speed >= 0.4f && audioSource != null)
            {
                audioSource.volume = Mathf.Clamp01(speed / 8f);
                audioSource.Play();
            }
        }

        foreach (CollisionEvent cEvent in collisionEvents)
        {
            if (canCollide && (collision.gameObject.name == cEvent.collisionName))
            {
                canCollide = false;
                hitTarget = true;
                cEvent.collisionEvent?.Invoke();
            }
        }

        if (hasBeenReleased && (hitTarget || collision.transform.CompareTag(floorTag)))
        {
            IsThrowFinished = true;
        }
    }
}
