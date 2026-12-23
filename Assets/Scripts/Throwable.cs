using System;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Throwable : MonoBehaviour
{
    private string colliderTag = "Floor";
    private Transform initialTransform;
    [SerializeField] private bool hasVibration = true;
    [SerializeField] private bool hasSound = true;



    private void Start()
    {
        initialTransform = transform;
    }

    public Transform GetInitialTransform()
    {
        return initialTransform;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.CompareTag(colliderTag))
        {
            if(hasVibration) InputManager.Instance.TriggerVibration();
            if(hasSound) GetComponent<AudioSource>().Play();
        }
    }
}
