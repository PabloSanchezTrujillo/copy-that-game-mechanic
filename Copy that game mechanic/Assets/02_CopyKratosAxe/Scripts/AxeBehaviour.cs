using System;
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

    [SerializeField]
    private float recallDuration = 0.5f;

    private Rigidbody _rigidbody;
    private BoxCollider _boxCollider;
    private InputAction _mainAction;
    private InputAction _secondaryAction;
    private bool _isThrowed = false;
    private bool _isRecalling = false;
    private BezierSpline recallBezierSpline;
    private float _recallElapsedTime;

    private void Awake()
    {
        _mainAction = playerInput.actions["MainAction"];
        _secondaryAction = playerInput.actions["SecondaryAction"];
        _rigidbody = GetComponent<Rigidbody>();
        _boxCollider = GetComponent<BoxCollider>();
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

    private void Update()
    {
        if(!_isRecalling)
            return;
        
        // El final de la curva sigue a la mano, por si el personaje se mueve durante el regreso
        recallBezierSpline.ControlPoints[3] = axeRoot.position;

        // Avanza el tiempo y lo convierte en t (0 = inicio, 1 = final)
        _recallElapsedTime += Time.deltaTime;
        float t = Mathf.Clamp01(_recallElapsedTime / recallDuration);
        
        transform.position = recallBezierSpline.GetPoint(t);
        transform.rotation = axeRoot.rotation;

        // Axe gets to the end of the spline
        if (t >= 1f)
        {
            transform.parent = axeRoot;
            transform.localPosition = Vector3.zero;
            transform.localRotation = Quaternion.identity;
            _isThrowed = false;
            _isRecalling = false;
        }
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

        UnfreezeAxe();
        
        // Dirección final: hacia donde mira el personaje, con el ángulo vertical de la cámara.
        // Ya tiene longitud 1 porque cameraForward es unitario
        Vector3 throwingDirection = characterForward * cameraHorizontal + Vector3.up * cameraVertical;
        _rigidbody.AddForce(throwingDirection * axeThrowingForce, ForceMode.Impulse);
        
        transform.parent = null;
        _isThrowed = true;
    }

    private void RecallAxe(InputAction.CallbackContext context)
    {
        if (!_isThrowed || _isRecalling)
            return;

        recallBezierSpline = new BezierSpline(transform.position, axeRoot.position);
        _recallElapsedTime = 0f;
        FreezeAxe();
        
        _isRecalling = true;
    }

    private void FreezeAxe()
    {
        _boxCollider.isTrigger = true;
        _rigidbody.constraints = RigidbodyConstraints.FreezeAll;
        _rigidbody.useGravity = false;
    }

    private void UnfreezeAxe()
    {
        _boxCollider.isTrigger = false;
        _rigidbody.constraints = RigidbodyConstraints.None;
        _rigidbody.useGravity = true;
    }

    private void OnCollisionEnter(Collision collision)
    {
        throw new NotImplementedException();
    }
}
