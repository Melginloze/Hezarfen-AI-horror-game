using UnityEngine;

public class PlayerCharacterMovement : MonoBehaviour
{
    [SerializeField]
    private CharacterController _characterController;

    // Angka kecepatan disesuaikan agar terasa realistis saat berjalan di dalam rumah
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

    // Membuat property IsSprint agar bisa dibaca oleh script stamina
    public bool IsSprint => _isSprint;

    private void Start()
    {
        // Mengunci kursor mouse di tengah layar saat bermain
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void SetMoveDirection(Vector2 inputDirection)
    {
        // Mengubah input 2D (X, Y) menjadi arah gerak 3D (X, 0, Z)
        _movementDirection = new Vector3(inputDirection.x, 0, inputDirection.y);
    }

    public void SetSprint(bool isSprint)
    {
        _isSprint = isSprint;
    }

    private void CalculateVelocityXZ()
    {
        // Mendapatkan transform camera untuk menyesuaikan arah gerak dengan pandangan
        Transform cameraTransform = Camera.main.transform;
        Vector3 xDirection = _movementDirection.x * cameraTransform.right;
        Vector3 zDirection = _movementDirection.z * cameraTransform.forward;
        Vector3 direction = xDirection + zDirection;
        direction.y = 0;

        // Mengecek apakah ada tombol gerak yang ditekan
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
        // Membuat bola pendeteksi di kaki karakter untuk mengecek layer Ground
        LayerMask groundLayer = LayerMask.GetMask("Ground");
        _isGrounded = Physics.CheckSphere(transform.position, 0.5f, groundLayer);
    }

    private void ResetVelocityY()
    {
        // Menjaga karakter tetap menempel di tanah dan memberi efek gravitasi saat melayang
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
        // Menghitung perubahan kecepatan antara berjalan dan berlari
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

            // Membatasi kecepatan agar tetap di antara walk speed dan sprint speed
            _currentSpeed = Mathf.Clamp(_currentSpeed, _walkSpeed, _sprintSpeed);
        }
        else
        {
            _currentSpeed = 0f;
        }
    }

    public void Move()
    {
        CalculateVelocityXZ();
        Vector3 finalVelocity = new Vector3(_velocityXZ.x, _velocityY * Time.deltaTime, _velocityXZ.z);
        _characterController.Move(finalVelocity);
    }

    private void Update()
    {
        CheckIsGrounded();
        CalculateAcceleration();
        ResetVelocityY();
        Move();
    }
}