using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Throwable : MonoBehaviour
{
    private string colliderTag = "Floor";

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.CompareTag(colliderTag))
        {
            InputManager.Instance.TriggerVibration();
            GetComponent<AudioSource>().Play();
        }
    }
}
