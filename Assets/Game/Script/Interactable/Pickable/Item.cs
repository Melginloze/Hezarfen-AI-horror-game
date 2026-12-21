using UnityEngine;
using UnityEngine.Events;

public class Item : MonoBehaviour, IInteractable, IPickable
{
    [SerializeField]
    private string _id;

    [SerializeField]
    private string _itemName;

    public UnityEvent OnItemPicked;

    public string ID => _id;
    public string ItemName => _itemName;

    public void Interact(PlayerCharacter character)
    {
        Pickup(character);
    }

    public virtual void Pickup(PlayerCharacter character)
    {
        character.Inventory.AddItem(this);
        OnItemPicked?.Invoke();
        gameObject.SetActive(false);
    }
}