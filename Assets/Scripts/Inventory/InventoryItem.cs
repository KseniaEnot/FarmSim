using UnityEngine;

// class for inventory slot, holds the item and its count and strength
public class InventoryItem
{
    private int _numberInStack;
    private int _strength;
    private SO_Item _item;
    public int NumberInStack => _numberInStack;
    public int Strength => _strength;
    public SO_Item Item => _item;

    public InventoryItem()
    {
        _numberInStack = 0;
    }

    public bool AddItem(Obj_Item item)
    {
        if (_item == null) // slot is empty
        {
            _item = item.ItemSO;
            _numberInStack = 1;
            _strength = item.ItemSO.MaxStrength;
            return true;
        }
        else if (_item == item.ItemSO && _numberInStack < item.ItemSO.MaxInStack) // slot not empty, but same item and not full
        {
            _numberInStack++;
            return true;
        }
        return false; // cannot add item, either different item or stack is full
    }
    public void ReduceStrength()
    {
        if (_strength > 0)
        {
            _strength--;
            // future implementation for broken items
            /*if (_strength == 0)
            {
                // broken item,
            }*/
        }
    }

    public void ReduceCount()
    {
        if (_numberInStack <= 0)
            return;

        _numberInStack--;
        if (_numberInStack == 0) // slot is empty, reset item and strength
        {
            _item = null;
            _strength = -1;
        }
    }
}
