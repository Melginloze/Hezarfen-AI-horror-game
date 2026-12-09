using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using static GameInputAction;

public class InputManager : MonoBehaviour, IPlayerActions
{
    // Membuat sinyal event untuk dikirim ke script lain
    public UnityEvent<Vector2> OnMoveInput;
    public UnityEvent<bool> OnSprintInput;
    public UnityEvent OnInteractInput;
    public UnityEvent OnFlashlightInput;

    private GameInputAction _inputAction;

    private void Awake()
    {
        _inputAction = new GameInputAction();
        _inputAction.Player.SetCallbacks(this);
    }

    private void OnEnable()
    {
        _inputAction.Enable();
        _inputAction.Player.Enable();
    }

    private void OnDisable()
    {
        _inputAction.Player.Disable();
        _inputAction.Disable();
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        // Mengirim sinyal saat tombol E ditekan
        if (context.performed)
        {
            OnInteractInput?.Invoke();
        }
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        OnMoveInput?.Invoke(context.ReadValue<Vector2>());
    }

    public void OnSprint(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            OnSprintInput?.Invoke(true);
        }

        if (context.canceled)
        {
            OnSprintInput?.Invoke(false);
        }
    }

    public void OnFlashlight(InputAction.CallbackContext context)
    {
        // Mengirim sinyal saat tombol F ditekan
        if (context.performed)
        {
            OnFlashlightInput?.Invoke();
        }
    }
}