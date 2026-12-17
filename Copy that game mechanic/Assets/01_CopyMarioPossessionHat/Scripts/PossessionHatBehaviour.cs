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
    
    private bool _isThrowed = false;

    Coroutine _retrieveHat;
    
    private void OnMainAction()
    {
        if(_isThrowed)
            return;
        
        _isThrowed = true;
        
        transform.Translate(new Vector3(0, 0, throwingDistance));
        _retrieveHat = StartCoroutine(RetrieveHat());
    }

    private IEnumerator RetrieveHat()
    {
        yield return new WaitForSeconds(retrieveTime);
    
        transform.position = currentPossessedObject.HatRoot.position;
        transform.rotation = currentPossessedObject.HatRoot.rotation;
        _isThrowed = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        // Only a thrown hat can possess: walking into a character with the hat on does nothing
        if (!_isThrowed)
        {
            return;
        }

        if (_retrieveHat != null)
        {
            StopCoroutine(_retrieveHat);
            _isThrowed = false;
        }
        
        if (!other.TryGetComponent(out PossessableBase newPossessableObject))
        {
            return;
        }

        // Ignora al personaje que ya esta poseyendo el gorro
        if (newPossessableObject == currentPossessedObject)
        {
            return;
        }
        
        // Change Possessed object
        currentPossessedObject.Release();
        newPossessableObject.Possess();

        ChangeTrackingAndParent(newPossessableObject);
    }

    public void ChangeTrackingAndParent(PossessableBase newPossessableObject)
    {
        // Change camera tracking target
        followCamera.Target.TrackingTarget = newPossessableObject.CameraRoot;

        // Change possession hat parent
        transform.SetParent(newPossessableObject.HatRoot.transform);
        transform.position = newPossessableObject.HatRoot.position;
        transform.rotation = newPossessableObject.HatRoot.rotation;

        // Swap reference between possessed objects
        currentPossessedObject.PossessionHat = null;
        newPossessableObject.PossessionHat = this;
        
        // Update to new possessed object
        currentPossessedObject = newPossessableObject;
    }
}
