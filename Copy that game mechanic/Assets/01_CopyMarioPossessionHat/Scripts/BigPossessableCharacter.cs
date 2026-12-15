using System;
using UnityEngine;

public class BigPossessableCharacter : PossessableBase
{
    [SerializeField]
    private Material possessedMaterial;
    
    [SerializeField]
    private Material noPossessedMaterial;

    [SerializeField]
    private MeshRenderer meshRenderer;

    public override void OnPossess()
    {
        base.OnPossess();
        
        meshRenderer.material = possessedMaterial;
    }

    public override void OnRelease()
    {
        base.OnRelease();
        
        meshRenderer.material = noPossessedMaterial;
    }
}
