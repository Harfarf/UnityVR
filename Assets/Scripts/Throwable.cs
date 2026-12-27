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
    private Transform initialTransform;
    private bool canCollide = true;
    private bool hasBeenGrabbed;

    [SerializeField] private bool hasVibration = true;
    [SerializeField] private bool hasSound = true;
    public CollisionEvent[] collisionEvents;



    private void Start()
    {
        initialTransform = transform;
        XRGrabInteractable grab = GetComponent<XRGrabInteractable>();
        if (grab != null)
        {
            grab.selectEntered.AddListener(_ => hasBeenGrabbed = true);
        }
    }

    public Transform GetInitialTransform()
    {
        return initialTransform;
    }
    public void ResetCollision()
    {
        canCollide = true;
        hasBeenGrabbed = false;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.CompareTag(floorTag) && hasBeenGrabbed)
        {
            if(hasVibration) InputManager.Instance.TriggerVibration();
            if(hasSound) GetComponent<AudioSource>().Play();
        }

        foreach (CollisionEvent cEvent in collisionEvents)
        {
            if (canCollide && (collision.gameObject.name == cEvent.collisionName))
            {
                canCollide = false;
                cEvent.collisionEvent?.Invoke();
            }
        }
    }
}
