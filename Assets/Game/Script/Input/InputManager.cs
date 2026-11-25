using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using static GameInputAction;

public class InputManager : MonoBehaviour, IPlayerActions
{
    // Membuat event untuk mengirim data input ke script lain
    public UnityEvent<Vector2> OnMoveInput;
    public UnityEvent<bool> OnSprintInput;

    private GameInputAction _inputAction;

    private void Awake()
    {
        // Menyiapkan input action dan menghubungkan callback ke script ini
        _inputAction = new GameInputAction();
        _inputAction.Player.SetCallbacks(this);
    }

    private void OnEnable()
    {
        // Mengaktifkan input saat objek aktif
        _inputAction.Enable();
        _inputAction.Player.Enable();
    }

    private void OnDisable()
    {
        // Mematikan input saat objek tidak aktif
        _inputAction.Player.Disable();
        _inputAction.Disable();
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        // Mengecek apakah tombol E ditekan
        if (context.performed)
        {
            Debug.Log("Interact");
        }
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        // Mengirim nilai arah gerak WASD melalui event
        OnMoveInput?.Invoke(context.ReadValue<Vector2>());
    }

    public void OnSprint(InputAction.CallbackContext context)
    {
        // Mengecek apakah tombol Shift ditekan
        if (context.performed)
        {
            OnSprintInput?.Invoke(true);
        }

        // Mengecek apakah tombol Shift dilepas
        if (context.canceled)
        {
            OnSprintInput?.Invoke(false);
        }
    }
}