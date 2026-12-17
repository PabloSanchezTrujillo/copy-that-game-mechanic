using System.Collections.Generic;
using UnityEngine;

public class PlayerPossessableCharacter : PossessableBase
{
    public static PlayerPossessableCharacter Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogError($"There is more than one {nameof(PlayerPossessableCharacter)} in the scene. " +
                           $"Keeping '{Instance.name}' and ignoring '{name}'.", this);
            return;
        }

        Instance = this;
    }

    private void OnDestroy()
    {
        // Clear the static reference so it does not point to a destroyed object
        // (e.g. after changing scene or with Domain Reload disabled).
        if (Instance == this)
        {
            Instance = null;
        }
    }

    // En el personaje principal NO se cambian los materiales
    protected override void ChangeMaterials() { }

    public override void Release()
    {
        base.Release();
        
        gameObject.SetActive(false);
    }
}
