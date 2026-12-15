using System;
using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

public class PossessionHatBehaviour : MonoBehaviour
{
    public PossessableBase currentPossessedObject;
    
    [SerializeField] private float throwingDistance = 5;
    [SerializeField] private float retrieveTime = 0.5f;
    [SerializeField] private CinemachineCamera followCamera;

    private void OnThrow()
    {
        transform.Translate(new Vector3(0, 0, throwingDistance));
        StartCoroutine(RetrieveHat());
    }

    private IEnumerator RetrieveHat()
    {
        yield return new WaitForSeconds(retrieveTime);
    
        transform.position = currentPossessedObject.HatRoot.position;
        transform.rotation = currentPossessedObject.HatRoot.rotation;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out PossessableBase newPossessableObject))
        {
            StopCoroutine(RetrieveHat());
            
            currentPossessedObject.OnRelease();
            newPossessableObject.OnPossess();
            followCamera.Target.TrackingTarget = newPossessableObject.CameraRoot;
            transform.position = newPossessableObject.HatRoot.position;
            transform.rotation = newPossessableObject.HatRoot.rotation;

            currentPossessedObject = newPossessableObject;
        }
    }
}
