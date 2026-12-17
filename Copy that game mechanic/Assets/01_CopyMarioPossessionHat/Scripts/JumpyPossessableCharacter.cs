using StarterAssets;
using UnityEngine;

// Runs before ThirdPersonController so the speed is already adjusted when it moves this frame
[DefaultExecutionOrder(-1)]
[RequireComponent(typeof(ThirdPersonController))]
public class JumpyPossessableCharacter : PossessableBase
{
    [Tooltip("If enabled, pressing a direction while grounded makes the character hop automatically.")]
    [SerializeField] private bool autoHopWhenMoving = true;

    private ThirdPersonController _controller;
    private StarterAssetsInputs _inputs;
    private float _moveSpeed;
    private float _sprintSpeed;

    private void Awake()
    {
        _controller = GetComponent<ThirdPersonController>();
        _inputs = GetComponent<StarterAssetsInputs>();

        // Remember the speeds set in the Inspector to restore them while airborne
        _moveSpeed = _controller.MoveSpeed;
        _sprintSpeed = _controller.SprintSpeed;
    }

    private void Update()
    {
        if (!IsPossessed)
        {
            return;
        }

        bool grounded = _controller.Grounded;

        // Only moves while in the air: on the ground the speed is 0 (it can still turn)
        _controller.MoveSpeed = grounded ? 0f : _moveSpeed;
        _controller.SprintSpeed = grounded ? 0f : _sprintSpeed;

        // Pressing a direction while grounded triggers a hop
        if (autoHopWhenMoving && grounded && _inputs != null && _inputs.move != Vector2.zero)
        {
            _inputs.jump = true;
        }
    }

    private void OnAuxiliarAction()
    {
        ReleaseToMainCharacter();
    }
}
