using UnityEngine;
using UnityEngine.InputSystem;

public class AxeBehaviour : MonoBehaviour
{
    [SerializeField]
    private Transform axeRoot;

    [SerializeField]
    private PlayerInput playerInput;
    
    [SerializeField]
    private Transform cameraTransform;

    [SerializeField]
    private float axeThrowingForce;

    private Rigidbody _rigidbody;
    private InputAction _mainAction;
    private InputAction _secondaryAction;
    private bool _isThrowed = false;

    private void Awake()
    {
        _mainAction = playerInput.actions["MainAction"];
        _secondaryAction = playerInput.actions["SecondaryAction"];
        _rigidbody = GetComponent<Rigidbody>();
    }
    
    private void OnEnable()
    {
        _mainAction.performed += ThrowAxe;
        _secondaryAction.performed += RecallAxe;
    }

    private void OnDisable()
    {
        _mainAction.performed -= ThrowAxe;
        _secondaryAction.performed -= RecallAxe;
    }

    private void ThrowAxe(InputAction.CallbackContext context)
    {
        if(_isThrowed)
            return;
        
        // Orientación horizontal (yaw): la marca el personaje. Se aplana el forward del hacha
        // para ignorar la inclinación hacia abajo del axeRoot
        Vector3 characterForward = Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized;

        // Inclinación (pitch): la marca la cámara. Su forward se descompone en una parte vertical (y)
        // y una parte horizontal (longitud de xz); juntas forman el ángulo de lanzamiento
        Vector3 cameraForward = cameraTransform.forward;
        float cameraVertical = cameraForward.y;
        float cameraHorizontal = new Vector2(cameraForward.x, cameraForward.z).magnitude;

        // Dirección final: hacia donde mira el personaje, con el ángulo vertical de la cámara.
        // Ya tiene longitud 1 porque cameraForward es unitario
        Vector3 throwingDirection = characterForward * cameraHorizontal + Vector3.up * cameraVertical;
        _rigidbody.AddForce(throwingDirection * axeThrowingForce, ForceMode.Impulse);
        
        UnfreezeAxe();
        
        transform.parent = null;
        _isThrowed = true;
    }

    private void RecallAxe(InputAction.CallbackContext context)
    {
        FreezeAxe();
        
        transform.parent = axeRoot;
        transform.position = axeRoot.position;
        transform.rotation = axeRoot.rotation;
        
        _isThrowed = false;
    }

    private void FreezeAxe()
    {
        _rigidbody.constraints = RigidbodyConstraints.FreezeAll;
        _rigidbody.useGravity = false;
    }

    private void UnfreezeAxe()
    {
        _rigidbody.constraints = RigidbodyConstraints.None;
        _rigidbody.useGravity = true;
    }
}
