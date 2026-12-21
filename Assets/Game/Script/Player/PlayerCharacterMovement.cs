using UnityEngine;

public class PlayerCharacterMovement : MonoBehaviour
{
    [SerializeField]
    private CharacterController _characterController;

    [SerializeField]
    private float _walkSpeed = 2.2f;

    [SerializeField]
    private float _sprintSpeed = 4.5f;

    [SerializeField]
    private float _acceleration = 3f;

    [SerializeField]
    private float _gravityScale = 1f;

    private Vector3 _movementDirection;
    private Vector3 _velocityXZ;
    private float _currentSpeed;
    private float _velocityY;
    private bool _isGrounded;
    private bool _isSprint;

    public bool Enabled { get; private set; } = true;
    public bool IsSprint => _isSprint;

    public void SetEnabled(bool isEnabled)
    {
        Enabled = isEnabled;
    }

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void SetMoveDirection(Vector2 inputDirection)
    {
        _movementDirection = new Vector3(inputDirection.x, 0, inputDirection.y);
    }

    public void SetSprint(bool isSprint)
    {
        _isSprint = isSprint;

        if (isSprint == true && HUDManager.Instance != null && HUDManager.Instance.StaminaUI != null)
        {
            HUDManager.Instance.StaminaUI.SetVisible(true);
        }
    }

    private void CalculateVelocityXZ()
    {
        Transform cameraTransform = Camera.main.transform;
        Vector3 xDirection = _movementDirection.x * cameraTransform.right;
        Vector3 zDirection = _movementDirection.z * cameraTransform.forward;
        Vector3 direction = xDirection + zDirection;
        direction.y = 0;

        if (_movementDirection.magnitude > 0.01f)
        {
            _velocityXZ = direction.normalized * _currentSpeed * Time.deltaTime;
        }
        else
        {
            _velocityXZ = Vector3.zero;
        }
    }

    private void CheckIsGrounded()
    {
        LayerMask groundLayer = LayerMask.GetMask("Ground");
        _isGrounded = Physics.CheckSphere(transform.position, 0.5f, groundLayer);
    }

    private void ResetVelocityY()
    {
        if (_isGrounded == true && _velocityY < 0)
        {
            _velocityY = -2f;
        }
        else
        {
            _velocityY = _velocityY + Physics.gravity.y * _gravityScale * Time.deltaTime;
        }
    }

    private void CalculateAcceleration()
    {
        if (_movementDirection.magnitude > 0.01f)
        {
            if (_isSprint)
            {
                _currentSpeed = _currentSpeed + _acceleration * Time.deltaTime;
            }
            else
            {
                _currentSpeed = _currentSpeed - _acceleration * Time.deltaTime;
            }

            _currentSpeed = Mathf.Clamp(_currentSpeed, _walkSpeed, _sprintSpeed);
        }
        else
        {
            _currentSpeed = 0f;
        }
    }

    public void Move()
    {
        if (Enabled == true)
        {
            CalculateVelocityXZ();
            Vector3 finalVelocity = new Vector3(_velocityXZ.x, _velocityY * Time.deltaTime, _velocityXZ.z);
            _characterController.Move(finalVelocity);
        }
    }

    private void Update()
    {
        CheckIsGrounded();
        CalculateAcceleration();
        ResetVelocityY();
        Move();
    }
}