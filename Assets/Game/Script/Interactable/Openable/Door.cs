using UnityEngine;
using UnityEngine.Events;

public abstract class Door : MonoBehaviour, IInteractable, IOpenable
{
    [SerializeField]
    private string _name = "Door";

    [SerializeField]
    protected Transform _doorTransform;

    [SerializeField]
    protected float _duration = 0.5f;

    [SerializeField]
    private bool _isLocked;

    [SerializeField]
    private string _keyId;

    public UnityEvent OnDoorOpen;

    private bool _isOpen;

    public bool IsAnimating { get; protected set; }

    public void Interact(PlayerCharacter character)
    {
        if (IsAnimating) return;

        if (_isLocked)
        {
            if (!string.IsNullOrEmpty(_keyId) && character.Inventory.CheckItem(_keyId))
            {
                _isLocked = false;
                character.Inventory.RemoveItem(_keyId);
                Debug.Log($"{_name} terbuka dengan kunci!");
            }
            else
            {
                Debug.Log($"{_name} terkunci!");
                return;
            }
        }

        if (_isOpen)
        {
            Close();
        }
        else
        {
            Open();
            OnDoorOpen?.Invoke();
        }
    }

    public abstract void Open();
    public abstract void Close();

    protected void SetIsOpen(bool isOpen)
    {
        _isOpen = isOpen;
    }
}