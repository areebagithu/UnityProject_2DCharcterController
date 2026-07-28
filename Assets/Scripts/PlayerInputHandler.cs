using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputHandler : MonoBehaviour
{
    private InputAction _moveAction;
    private InputAction _jumpAction;

    private CharacterController _characterController;

    private void Awake()
    {
        _characterController = GetComponent<CharacterController>();

        _moveAction = InputSystem.actions.FindAction("Move");
        _jumpAction = InputSystem.actions.FindAction("Jump");

        _jumpAction.performed += Jump;
    }

    private void Jump(InputAction.CallbackContext context)
    {
        _characterController.Jump();
    }

    private void Update()
    {
        Vector2 moveVector = _moveAction.ReadValue<Vector2>();
        _characterController.Move(moveVector);
    }
}