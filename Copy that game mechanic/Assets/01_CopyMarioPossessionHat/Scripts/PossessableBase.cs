using System.Collections.Generic;
using UnityEngine;

public abstract class PossessableBase : MonoBehaviour
{
    [field: SerializeField]
    public bool IsPossessed { get; private set; }
    
    [field: SerializeField]
    public Material possessedMaterial { get; private set; }
    
    [field: SerializeField]
    public Material noPossessedMaterial { get; private set; }

    [field: SerializeField]
    public MeshRenderer meshRenderer { get; private set; }

    [field: SerializeField] 
    public List<MonoBehaviour> CharacterControllersComponents { get; private set; } = new();
    
    [field: SerializeField]
    public Transform HatRoot { get; private set; }
    
    [field: SerializeField]
    public Transform CameraRoot { get; private set; }
    
    public PossessionHatBehaviour PossessionHat { get; set; }

    public void Possess()
    {
        Debug.Log($"Possessed {gameObject.name}");
        IsPossessed = true;
        
        foreach (MonoBehaviour component in CharacterControllersComponents)
        {
            component.enabled = true;
        }
        
        ChangeMaterials();
    }

    public virtual void Release()
    {
        IsPossessed = false;

        foreach (MonoBehaviour component in CharacterControllersComponents)
        {
            component.enabled = false;
        }
        
        ChangeMaterials();
    }

    protected void ReleaseToMainCharacter()
    {
        Release();
        
        PlayerPossessableCharacter.Instance.transform.position = transform.position - transform.forward * 5f;
        PlayerPossessableCharacter.Instance.transform.LookAt(gameObject.transform);
        PlayerPossessableCharacter.Instance.gameObject.SetActive(true);
        PlayerPossessableCharacter.Instance.Possess();
        
        PossessionHat.ChangeTrackingAndParent(PlayerPossessableCharacter.Instance);
    }

    protected void OnSecondaryAction()
    {
        Debug.Log("Execute Action BASE");
    }

    protected virtual void ChangeMaterials()
    {
        meshRenderer.material = (IsPossessed) ? possessedMaterial : noPossessedMaterial;
    }
}
