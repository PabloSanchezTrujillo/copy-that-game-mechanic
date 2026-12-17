using UnityEngine;

public class JumpyPossessableCharacter : PossessableBase
{
    private void OnAuxiliarAction()
    {
        ReleaseToMainCharacter();
    }
}
