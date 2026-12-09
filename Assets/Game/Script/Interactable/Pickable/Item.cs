using UnityEngine;

public class Item : MonoBehaviour, IInteractable, IPickable
{
    [SerializeField]
    private string _id;

    [SerializeField]
    private string _itemName;

    public string ID => _id;
    public string ItemName => _itemName;

    public void Interact(PlayerCharacter character)
    {
        Pickup(character);
    }

    public virtual void Pickup(PlayerCharacter character)
    {
        character.Inventory.AddItem(this);
        gameObject.SetActive(false);
    }
}