using System;
using UnityEngine;

public class BigPossessableCharacter : PossessableBase
{
    private void OnAuxiliarAction()
    {
        ReleaseToMainCharacter();
    }
}
