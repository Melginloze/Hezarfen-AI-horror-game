using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    // Rak penyimpanan item milik player
    private List<Item> _items = new List<Item>();

    public void AddItem(Item item)
    {
        if (item != null && !_items.Contains(item))
        {
            _items.Add(item);
            Debug.Log($"Item masuk tas: {item.ItemName}");
        }
    }

    public void RemoveItem(string itemId)
    {
        Item targetItem = _items.Find(item => item.ID == itemId);
        if (targetItem != null)
        {
            _items.Remove(targetItem);
        }
    }

    public bool CheckItem(string itemId)
    {
        return _items.Exists(item => item.ID == itemId);
    }
}