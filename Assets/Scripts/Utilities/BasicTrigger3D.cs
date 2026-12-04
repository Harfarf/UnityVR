using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Collider))]
public class BasicTrigger3D : MonoBehaviour
{
    //Tags
    public string colliderTag;

    //Events
    public UnityEvent onTriggerEnter;
    public UnityEvent onTriggerExit;
    public UnityEvent onCollisionEnter;
    public UnityEvent onCollisionExit;

    #region TRIGGER
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(colliderTag))
        {
            onTriggerEnter.Invoke();
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(colliderTag))
        {
            onTriggerExit.Invoke();
        }
    }
    #endregion

    #region COLLIDER
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.CompareTag(colliderTag))
        {
            onCollisionEnter.Invoke();
        }
    }
    private void OnCollisionExit(Collision collision)
    {
        if (collision.transform.CompareTag(colliderTag))
        {
            onCollisionExit.Invoke();
        }
    }
    #endregion
}
