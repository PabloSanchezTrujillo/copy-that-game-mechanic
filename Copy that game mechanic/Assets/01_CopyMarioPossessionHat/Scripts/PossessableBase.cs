using System.Collections.Generic;
using UnityEngine;

public abstract class PossessableBase : MonoBehaviour
{
    [field: SerializeField]
    public bool IsPossessed { get; set; }

    [field: SerializeField] 
    public List<MonoBehaviour> CharacterControllersComponents { get; private set; } = new();
    
    [field: SerializeField]
    public Transform HatRoot { get; private set; }
    
    [field: SerializeField]
    public Transform CameraRoot { get; private set; }

    public virtual void OnPossess()
    {
        IsPossessed = true;
        
        foreach (MonoBehaviour component in CharacterControllersComponents)
        {
            component.enabled = true;
        }
    }

    public virtual void OnRelease()
    {
        IsPossessed = false;

        foreach (MonoBehaviour component in CharacterControllersComponents)
        {
            component.enabled = false;
        }
    }

    protected void ExecuteAction()
    {
        Debug.Log("Execute Action BASE");
    }
}
